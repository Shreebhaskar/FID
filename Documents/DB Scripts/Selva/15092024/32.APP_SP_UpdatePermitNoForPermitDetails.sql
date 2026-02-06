USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_SaveAgentRegistrationDocumentRejectionReason]    Script Date: 18-09-2024 10:01:03 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER   PROCEDURE [dbo].[APP_SP_UpdatePermitNoForPermitDetails]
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
declare @PERMI_TYPE_ID int;
declare @PERMIT_TYPE_VALUE varchar(5);

-- update the Permit no in Permit table for both the Primary Applicant and Dependent --

update APP_PERMIT set PERMIT_NUMBER = (select top 1 PERMIT_NUMBER from APP_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID)
where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE = 'PRIAP';

select *,ROW_NUMBER() over(PARTITION By 0 order by PERMIT_ID) as SI_NO into #temp_permit from APP_PERMIT with(nolock) where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID and APPLICANT_TYPE_VALUE = 'DEPEN'

set @DEPENDENT_COUNT = (select count(*) from #temp_permit);
if (@DEPENDENT_COUNT > 0)
Begin
	while(@i_count <= @DEPENDENT_COUNT)
	begin
		insert into @DEPENDENT_REF_NO (DEPENDENT_REF_NO)
		EXECUTE  dbo.APP_SP_GenerateDependentPermitRefNo @PERMI_TYPE_ID,@PERMIT_TYPE_VALUE,'DependentPermitRefNo';
		update APP_PERMIT set PERMIT_NUMBER = (select top 1 DEPENDENT_REF_NO from @DEPENDENT_REF_NO)
		where PERMIT_ID = (select top 1 PERMIT_ID from #temp_permit where SI_NO = @i_count)
		set @i_count = @i_count + 1;
	end
end
END





