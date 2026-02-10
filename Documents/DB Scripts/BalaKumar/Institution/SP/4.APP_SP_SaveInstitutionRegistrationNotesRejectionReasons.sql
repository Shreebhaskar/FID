USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_SaveInstitutionRegistrationNotesRejectionReasons]    Script Date: 27-01-2025 11:04:11 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create or ALTER   PROCEDURE [dbo].[APP_SP_SaveInstitutionRegistrationNotesRejectionReasons]
(
	@INSTITUTION_REGISTRATION_NOTES_ID bigint,
	@REASON_IN_JSON nvarchar(max),
	@USER_LOGIN_ID varchar(50)
)
AS
BEGIN

-- Declaration --

	declare @count_of_reasons int = 0;
	declare @i_count int = 1;

-- Taking Institution Registration Document Rejection Reason from @REASON_IN_JSON--

	SELECT
	   ROW_NUMBER() OVER ( PARTITION BY (case when (INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID = 0) then 0 else 0 end) ORDER BY INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID) as SI_NO
      ,INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID as INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID
      ,INSTITUTION_REGISTRATION_NOTES_ID as INSTITUTION_REGISTRATION_NOTES_ID
      ,REASON_ID as REASON_ID
      ,REASON_VALUE as REASON_VALUE
      ,IS_CHECKED as IS_CHECKED
	  ,OTHER_REASON as OTHER_REASON
	  into #temp_institution_registration_notes_rejection_reason
    FROM OPENJSON(@REASON_IN_JSON)
    WITH (
		INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID bigint '$.idoBase.institution_registration_notes_rejection_reason_id',
		INSTITUTION_REGISTRATION_NOTES_ID bigint '$.idoBase.institution_registration_notes_id',
		REASON_ID int '$.idoBase.reason_id',
		REASON_VALUE varchar(5) '$.idoBase.reason_value',
		IS_CHECKED char(1) '$.idoBase.is_checked',
		OTHER_REASON nvarchar(MAX) '$.idoBase.other_reason'
    ) AS jsonValues;
-- Insert or update into APP_INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON
	set @count_of_reasons = (select count(*) from #temp_institution_registration_notes_rejection_reason);
	if (@count_of_reasons > 0)
	Begin
		while (@i_count <= @count_of_reasons)
		begin
			if exists(select * from #temp_institution_registration_notes_rejection_reason where SI_NO = @i_count and INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID > 0)
			begin
				update APP_INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON set IS_CHECKED = (select IS_CHECKED from #temp_institution_registration_notes_rejection_reason where SI_NO = @i_count),
				OTHER_REASON = (select OTHER_REASON from #temp_institution_registration_notes_rejection_reason where SI_NO = @i_count),
				MODIFIED_BY = @USER_LOGIN_ID,
				MODIFIED_DATE = GETDATE(),
				UPDATE_SEQ = UPDATE_SEQ + 1
				where INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID = (select INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON_ID from #temp_institution_registration_notes_rejection_reason where SI_NO = @i_count);
			end
			else
			begin
				insert into APP_INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON
				([INSTITUTION_REGISTRATION_NOTES_ID]
				  ,[REASON_ID]
				  ,[REASON_VALUE]
				  ,[IS_CHECKED]
				  ,[CREATED_BY]
				  ,[CREATED_DATE]
				  ,[MODIFIED_BY]
				  ,[MODIFIED_DATE]
				  ,[DELETED_FLAG]
				  ,[UPDATE_SEQ]
				  ,[OTHER_REASON])
				select @INSTITUTION_REGISTRATION_NOTES_ID as INSTITUTION_REGISTRATION_NOTES_ID
				  ,REASON_ID
				  ,REASON_VALUE
				  ,IS_CHECKED
				  ,@USER_LOGIN_ID as CREATED_BY
				  ,GETDATE() as CREATED_DATE
				  ,@USER_LOGIN_ID as MODIFIED_BY
				  ,GETDATE() as MODIFIED_DATE
				  ,'N' as DELETED_FLAG
				  ,0 as UPDATE_SEQ
				  ,OTHER_REASON
				from #temp_institution_registration_notes_rejection_reason where SI_NO = @i_count;
			end
			set @i_count = @i_count + 1;
		end
	end
	drop table if exists #temp_institution_registration_notes_rejection_reason;

	select * from APP_INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON WITH(NOLOCK) where INSTITUTION_REGISTRATION_NOTES_ID = @INSTITUTION_REGISTRATION_NOTES_ID;
END





