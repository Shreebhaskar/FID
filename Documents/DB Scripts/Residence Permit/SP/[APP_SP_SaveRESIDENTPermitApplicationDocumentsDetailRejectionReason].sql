USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_SaveRESIDENTPermitApplicationDocumentsDetailRejectionReason]    Script Date: 17-01-2025 19:47:39 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create     PROCEDURE [dbo].[APP_SP_SaveRESIDENTPermitApplicationDocumentsDetailRejectionReason]
(
	@RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID bigint,
	@REASON_AS_JSON nvarchar(max),
	@USER_LOGIN_ID varchar(50)
)
AS
BEGIN

-- Declaration --

	declare @count_of_reasons int = 0;
	declare @i_count int = 1;

-- Taking Agent Registration Document Rejection Reason from @REASON_AS_JSON--

	SELECT
	   ROW_NUMBER() OVER ( PARTITION BY (case when (RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID = 0) then 0 else 0 end) 
	   ORDER BY RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID) as SI_NO
      ,RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID as RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID
      ,RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID as RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID
      ,REASON_ID as REASON_ID
      ,REASON_VALUE as REASON_VALUE
      ,IS_CHECKED as IS_CHECKED
	  ,OTHER_REASON as OTHER_REASON
	  into #temp_RESIDENT_permit_application_document_detail_rejection_reason
    FROM OPENJSON(@REASON_AS_JSON)
    WITH (
		RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID bigint '$.idoBase.RESIDENT_permit_application_document_detail_rejection_reason_id',
		RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID bigint '$.idoBase.RESIDENT_permit_application_document_detail_id',
		REASON_ID int '$.idoBase.reason_id',
		REASON_VALUE varchar(5) '$.idoBase.reason_value',
		IS_CHECKED char(1) '$.idoBase.is_checked',
		OTHER_REASON nvarchar(MAX) '$.idoBase.other_reason'
    ) AS jsonValues;
-- Insert or update into APP_AGENT_REGISTRATION_DOCUMENT_REJECTION_REASON
	set @count_of_reasons = (select count(*) from #temp_RESIDENT_permit_application_document_detail_rejection_reason);
	if (@count_of_reasons > 0)
	Begin
		while (@i_count <= @count_of_reasons)
		begin
			if exists(select * from #temp_RESIDENT_permit_application_document_detail_rejection_reason where SI_NO = @i_count and RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID > 0)
			begin
				update APP_RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON set IS_CHECKED = (select IS_CHECKED from #temp_RESIDENT_permit_application_document_detail_rejection_reason where SI_NO = @i_count),
				OTHER_REASON = (select OTHER_REASON from #temp_RESIDENT_permit_application_document_detail_rejection_reason where SI_NO = @i_count),
				MODIFIED_BY = @USER_LOGIN_ID,
				MODIFIED_DATE = GETDATE(),
				UPDATE_SEQ = UPDATE_SEQ + 1
				where RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID = (select RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON_ID from #temp_RESIDENT_permit_application_document_detail_rejection_reason where SI_NO = @i_count);
			end
			else
			begin
				insert into APP_RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_REJECTION_REASON
				([RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID]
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
				select RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID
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
				from #temp_RESIDENT_permit_application_document_detail_rejection_reason where SI_NO = @i_count;
			end
			set @i_count = @i_count + 1;
		end
	end
	drop table if exists #temp_visitors_visa_application_document_detail_rejection_reason;
END





