
/****** Object:  StoredProcedure [dbo].[SP_GETUSERRIGHTS]    Script Date: 11-07-2021 21:15:09 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[ITGSP_GETGROUPRIGHTS]
	-- Add the parameters for the stored procedure here
@GROUPIDLIST VARCHAR(5000) = '',
@VIEWNAME VARCHAR(20)  = ''
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	 declare @item nvarchar(100), @Pos int;
	 declare @ParsedList table( GROUP_ID int);

	if(@GROUPIDLIST != '')	
	BEGIN
	SET @GROUPIDLIST = LTRIM(RTRIM(@GROUPIDLIST))+ ',';
    SET @Pos = CHARINDEX(',', @GROUPIDLIST, 1);

    WHILE @Pos > 0
    BEGIN
        SET @item = LTRIM(RTRIM(LEFT(@GROUPIDLIST, @Pos - 1)))
        IF @item <> ''
        BEGIN
            INSERT INTO @ParsedList (GROUP_ID) 
            VALUES (CAST(@item AS int))
        END
        SET @GROUPIDLIST = RIGHT(@GROUPIDLIST, LEN(@GROUPIDLIST) - @Pos)
        SET @Pos = CHARINDEX(',', @GROUPIDLIST, 1)
    END

	SELECT RG.ROLE_ID INTO #ROLEGROUP FROM ITG_ROLE_GROUP RG WITH(NOLOCK) 
	JOIN ITG_ROLE RO WITH(NOLOCK) ON RO.ROLE_ID = RG.ROLE_ID 
	WHERE RG.GROUP_ID IN (SELECT GROUP_ID FROM @ParsedList) AND RG.STATUS_VALUE = 'ACTIV' AND RO.STATUS_VALUE = 'ACTIV';

	SELECT RE.VIEW_NAME_VALUE,RE.RESOURCE_NAME,RR.PERMISSION_VALUE INTO #ROLERESOURCE FROM ITG_ROLE_RESOURCE RR WITH(NOLOCK)
	JOIN ITG_RESOURCE RE WITH(NOLOCK) ON RR.RESOURCE_ID = RE.RESOURCE_ID
	WHERE RR.ROLE_ID IN (SELECT ROLE_ID FROM #ROLEGROUP)

	IF(@VIEWNAME = NULL OR @VIEWNAME = '')
	SELECT * FROM #ROLERESOURCE
	ELSE
	SELECT * FROM #ROLERESOURCE WHERE VIEW_NAME_VALUE = @VIEWNAME

	DROP TABLE #ROLEGROUP
	DROP TABLE #ROLERESOURCE
	END

END
GO


