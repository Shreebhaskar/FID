create procedure APP_SP_LoadResidentPermitApplicationPrimaryApplicantDetails
@PERMIT_APPLICATION_ID bigint
as 
begin

-- 0 - ResidentPermitApplication
select * from APP_RESIDENT_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID;

-- 1 - ResidentPrmitPrimaryApplicant 
select * from APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL with(nolock) where RESIDENT_PERMIT_APPLICATION_ID = (
select RESIDENT_PERMIT_APPLICATION_ID from APP_RESIDENT_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)


end