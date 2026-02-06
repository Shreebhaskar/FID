CREATE or alter FUNCTION dbo.CalculateAge
(
    @DateOfBirth VARCHAR(50) -- Accepting DOB as a string
)
RETURNS INT
AS
BEGIN
    DECLARE @DOB DATE;

	IF @DateOfBirth IS NULL
    BEGIN
        RETURN NULL;
    END

    -- Convert the string to a date, handling various formats
    -- Assuming formats like 'YYYY-MM-DD', 'MM/DD/YYYY', etc.
    SET @DOB = TRY_CONVERT(DATE, @DateOfBirth, 120); -- ISO format (YYYY-MM-DD)
    
    IF @DOB IS NULL
    BEGIN
        SET @DOB = TRY_CONVERT(DATE, @DateOfBirth, 101); -- US format (MM/DD/YYYY)
    END
    
    -- Add more formats if needed (e.g., European date format)
    IF @DOB IS NULL
    BEGIN
        SET @DOB = TRY_CONVERT(DATE, @DateOfBirth, 103); -- UK format (DD/MM/YYYY)
    END
    
    -- If conversion failed, return NULL or handle the error
    IF @DOB IS NULL
    BEGIN
        RETURN NULL;
    END

    -- Now calculate the age
    RETURN DATEDIFF(YEAR, @DOB, GETDATE()) -
           CASE WHEN MONTH(@DOB) > MONTH(GETDATE())
                     OR (MONTH(@DOB) = MONTH(GETDATE()) AND DAY(@DOB) > DAY(GETDATE()))
                THEN 1
                ELSE 0
           END;
END;
