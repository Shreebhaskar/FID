
/****** Object:  StoredProcedure [dbo].[APP_SP_UpdatePermitNoForPermitDetails]    Script Date: 27/01/2025 7:45:18 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create or ALTER     PROCEDURE [dbo].[APP_SP_UpdatePermitNoForPermitDetailsForResidentPermit]
(
	@PERMIT_APPLICATION_ID bigint
)
AS
BEGIN
 SET NOCOUNT ON;
-- Declaration --

declare @DEPENDENT_REF_NO table (
    DEPENDENT_REF_NO varchar(50))
declare @DEPENDENT_COUNT int;
declare @i_count int = 1;
declare @PERMIT_TYPE_ID int;
declare @PERMIT_TYPE_VALUE varchar(5);
declare @DEPENDENT_DATE_OF_BIRTH datetime;
declare @DEPENDENT_PERMIT_START_DATE datetime;
declare @DEPENDENT_18_YEARS_END_DATE datetime;
declare @DEPENDENT_PERMIT_GIVEN_END_DATE datetime;

declare @IS_REGIONAL_COUNTRY varchar(5) = ''


-- update the Permit no in Permit table for both the Primary Applicant and Dependent --

update PER
set PER.PERMIT_NUMBER = PA.PERMIT_NUMBER,
PER.IS_REMARK_TO_BE_IN_LETTER = PA.IS_REMARK_TO_BE_IN_LETTER,
PER.LETTER_REMARKS = PA.LETTER_REMARKS
from APP_PERMIT PER with(nolock) 
join APP_PERMIT_APPLICATION PA on PA.PERMIT_APPLICATION_ID = PER.PERMIT_APPLICATION_ID
where PER.PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID and PER.APPLICANT_TYPE_VALUE = 'PRIAP';

select *,ROW_NUMBER() over(PARTITION By 0 order by PERMIT_ID) as SI_NO
into #temp_permit from APP_PERMIT with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID
and APPLICANT_TYPE_VALUE = 'DEPEN'

set @IS_REGIONAL_COUNTRY = isnull((select top 1 IS_REGIONAL_COUNTRY from APP_RESIDENT_PERMIT_APPLICATION STP with(nolock) where STP.PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID ),'')

set @DEPENDENT_COUNT = (select count(*) from #temp_permit);
if (@DEPENDENT_COUNT > 0)
Begin
	while(@i_count <= @DEPENDENT_COUNT)
	begin
	
	set @PERMIT_TYPE_ID=(select top 1 PERMIT_TYPE_ID from #temp_permit where SI_NO = @i_count);
	set @PERMIT_TYPE_VALUE=(select top 1 PERMIT_TYPE_VALUE from #temp_permit where SI_NO = @i_count);
		insert into @DEPENDENT_REF_NO (DEPENDENT_REF_NO)
		EXECUTE  dbo.APP_SP_GenerateResidentPermitApplicationRefNo @PERMIT_TYPE_ID,@PERMIT_TYPE_VALUE,'DependentPermitRefNo',@IS_REGIONAL_COUNTRY;
		set @DEPENDENT_PERMIT_START_DATE = (select top 1 VALID_FROM_DATE from #temp_permit where SI_NO = @i_count);
		set @DEPENDENT_DATE_OF_BIRTH = (select top 1 DATE_OF_BIRTH from #temp_permit where SI_NO = @i_count);

-- Get today's date
DECLARE @TODAY DATE = GETDATE();

-- Calculate the dependent's age, accounting for whether the birthday has occurred yet this year
DECLARE @AGE INT = DATEDIFF(YEAR, @DEPENDENT_DATE_OF_BIRTH, @TODAY);

-- Calculate the date when the dependent turns 18
SET @DEPENDENT_18_YEARS_END_DATE = DATEADD(YEAR, 18, @DEPENDENT_DATE_OF_BIRTH);

-- Get the dependent's permit end date from the temp table
SET @DEPENDENT_PERMIT_GIVEN_END_DATE = (SELECT TOP 1 VALID_TO_DATE FROM #temp_permit WHERE SI_NO = @i_count);

-- Update the APP_PERMIT table
UPDATE APP_PERMIT
SET 
    PERMIT_NUMBER = (SELECT TOP 1 DEPENDENT_REF_NO FROM @DEPENDENT_REF_NO),
    VALID_TO_DATE = CASE 
        -- If the dependent is 18 or older, use the permit's end date
        WHEN @AGE >= 18 THEN @DEPENDENT_PERMIT_GIVEN_END_DATE
        
        -- If the dependent is younger than 18, use the 18-year-old end date
        WHEN @DEPENDENT_PERMIT_GIVEN_END_DATE > @DEPENDENT_18_YEARS_END_DATE THEN @DEPENDENT_18_YEARS_END_DATE
        
        -- Default case: use the original permit end date
        ELSE @DEPENDENT_PERMIT_GIVEN_END_DATE 
    END
WHERE 
    PERMIT_ID = (SELECT TOP 1 PERMIT_ID FROM #temp_permit WHERE SI_NO = @i_count);

-- Increment the counter for the next iteration
SET @i_count = @i_count + 1;

-- Delete records from @DEPENDENT_REF_NO table variable
DELETE FROM @DEPENDENT_REF_NO;

	end
end
END





