
CREATE OR ALTER   PROCEDURE [dbo].[APP_SP_GetAllPermitApplicationMainChilds]
    @PERMIT_APPLICATION_ID INT
AS
BEGIN
SET NOCOUNT ON;
    
-- 0 - Permit Application AssignedOfficerHistory --
	select * from APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID;

-- 1 - Permit Application StatusHistory --
	select * from APP_PERMIT_APPLICATION_STATUS_HISTORY with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID;

-- 2 - Permit Applicaiton Email History --
	select * from APP_PERMIT_APPLICATION_EMAIL_HISTORY with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID;
    
-- 3 - WorkPermit Application Primary Applicant Detail --

    SELECT * FROM APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL with(nolock)
    WHERE WORK_PERMIT_APPLICATION_ID IN (SELECT WORK_PERMIT_APPLICATION_ID
	FROM APP_WORK_PERMIT_APPLICATION with(nolock)
    WHERE permit_application_id = @PERMIT_APPLICATION_ID);

END;