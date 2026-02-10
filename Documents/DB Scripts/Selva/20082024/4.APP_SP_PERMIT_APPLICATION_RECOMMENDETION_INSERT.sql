USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_PERMIT_APPLICATION_RECOMMENDETION_INSERT]    Script Date: 20-08-2024 12:58:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER       PROCEDURE [dbo].[APP_SP_PERMIT_APPLICATION_RECOMMENDETION_INSERT](
@json_format_recommendation nvarchar(max),
@json_format_recommendation_check_list nvarchar(max),
@json_format_recommendation_reject_reason nvarchar(max),
@json_format_recommendation_onhold nvarchar(max),
@is_check_list char(1),
@is_reject_reason char(1),
@is_document char(1),
@is_on_hold char(1),
@user_login_id varchar(50))
AS
BEGIN

-- declaration --

	declare @inserted_recommendation_id bigint = 0;
	declare @inserted_document_file_id bigint = 0;

-- Taking Records from @json_format_recommendation and Inserting it into #temp_recommendation --

	SELECT 
       PERMIT_APPLICATION_RECOMMENDATION_ID as PERMIT_APPLICATION_RECOMMENDATION_ID
      ,PERMIT_APPLICATION_ID as PERMIT_APPLICATION_ID
      ,COMMENTS as COMMENTS
      ,STAGE_ID as STAGE_ID
      ,STAGE_VALUE as STAGE_VALUE
      ,STATUS_ID as STATUS_ID
      ,STATUS_VALUE as STATUS_VALUE
      ,CURRENT_ACTION_ID as CURRENT_ACTION_ID
      ,CURRENT_ACTION_VALUE as CURRENT_ACTION_VALUE
      ,CURRENT_OFFICER as CURRENT_OFFICER
      ,RECOMMENDATION_ID as RECOMMENDATION_ID
      ,RECOMMENDATION_VALUE as RECOMMENDATION_VALUE
      ,NEXT_ACTION_ID as NEXT_ACTION_ID
      ,NEXT_ACTION_VALUE as NEXT_ACTION_VALUE
      ,NEXT_OFFICER as NEXT_OFFICER
      ,ENTERED_BY as ENTERED_BY
	  ,CAST(REPLACE(ENTERED_DATE, 'Z', '+00:00')as datetimeoffset) as ENTERED_DATE
      ,REFERENCE_ID as REFERENCE_ID
      ,RECOMMENDED_FOR_ID as RECOMMENDED_FOR_ID
      ,RECOMMENDED_FOR_VALUE as RECOMMENDED_FOR_VALUE
	  ,case when (START_DATE != 'null' AND START_DATE != null AND START_DATE != '') then CAST(REPLACE(START_DATE, 'Z', '+00:00')as datetimeoffset) else null end as START_DATE
	  ,case when (END_DATE != 'null' AND END_DATE != null AND END_DATE != '') then CAST(REPLACE(END_DATE, 'Z', '+00:00')as datetimeoffset) else null end as END_DATE
	  ,case when (TILL_DATE != 'null' AND TILL_DATE != null AND TILL_DATE != '') then CAST(REPLACE(TILL_DATE, 'Z', '+00:00')as datetimeoffset) else null end as TILL_DATE
	  ,NUMBER_OF_YEARS as NUMBER_OF_YEARS
	  ,NUMBER_OF_MONTHS as NUMBER_OF_MONTHS
	  ,NUMBER_OF_DAYS as NUMBER_OF_DAYS
      ,PARENT_RECOMMENDATION_ID as PARENT_RECOMMENDATION_ID
      ,PARENT_RECOMMENDATION_VALUE as PARENT_RECOMMENDATION_VALUE
	  into #temp_recommendation
    FROM OPENJSON(@json_format_recommendation)
    WITH (
        PERMIT_APPLICATION_RECOMMENDATION_ID bigint '$.idoBase.permit_application_recommendation_id',
		PERMIT_APPLICATION_ID bigint '$.idoBase.permit_application_id',
		COMMENTS nvarchar(MAX) '$.idoBase.comments',
		STAGE_ID int '$.idoBase.stage_id',
		STAGE_VALUE varchar(5) '$.idoBase.stage_value',
		STATUS_ID int '$.idoBase.status_id',
		STATUS_VALUE varchar(5) '$.idoBase.status_value',
		CURRENT_ACTION_ID int '$.idoBase.current_action_id',
		CURRENT_ACTION_VALUE varchar(5) '$.idoBase.current_action_value',
		CURRENT_OFFICER varchar(250) '$.idoBase.current_officer',
		RECOMMENDATION_ID int '$.idoBase.recommendation_id',
		RECOMMENDATION_VALUE varchar(5) '$.idoBase.recommendation_value',
		NEXT_ACTION_ID int '$.idoBase.next_action_id',
		NEXT_ACTION_VALUE varchar(5) '$.idoBase.next_action_value',
		NEXT_OFFICER varchar(250) '$.idoBase.next_officer',
		ENTERED_BY varchar(50) '$.idoBase.entered_by',
		ENTERED_DATE varchar(50) '$.idoBase.entered_date',
		REFERENCE_ID bigint '$.idoBase.reference_id',
		RECOMMENDED_FOR_ID int '$.idoBase.recommended_for_id',
		RECOMMENDED_FOR_VALUE varchar(5) '$.idoBase.recommended_for_value',
		START_DATE varchar(50) '$.idoBase.start_date',
		END_DATE varchar(50) '$.idoBase.end_date',
		TILL_DATE varchar(50) '$.idoBase.till_date',
		NUMBER_OF_YEARS int '$.idoBase.number_of_years',
		NUMBER_OF_MONTHS int '$.idoBase.number_of_months',
		NUMBER_OF_DAYS int '$.idoBase.number_of_days',
		PARENT_RECOMMENDATION_ID int '$.idoBase.parent_recommendation_id',
		PARENT_RECOMMENDATION_VALUE varchar(5) '$.idoBase.parent_recommendation_value'
    ) AS jsonValues;

	select * from #temp_recommendation
	select *, 'Admin' as CREATED_BY, GETDATE() as CREATED_DATE,
	'Admin' as MODIFIED_BY, GETDATE() as MODIFIED_DATE, 'N' as DELETE_FLAG,
	0 as UPDATE_SEQ
	from #temp_recommendation

-- Insert into APP_PERMIT_APPLICATION_RECOMMENDATION


	insert into APP_PERMIT_APPLICATION_RECOMMENDATION 
	([PERMIT_APPLICATION_ID]
      ,[COMMENTS]
      ,[STAGE_ID]
      ,[STAGE_VALUE]
      ,[STATUS_ID]
      ,[STATUS_VALUE]
      ,[CURRENT_ACTION_ID]
      ,[CURRENT_ACTION_VALUE]
      ,[CURRENT_OFFICER]
      ,[RECOMMENDATION_ID]
      ,[RECOMMENDATION_VALUE]
      ,[NEXT_ACTION_ID]
      ,[NEXT_ACTION_VALUE]
      ,[NEXT_OFFICER]
      ,[ENTERED_BY]
      ,[ENTERED_DATE]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ]
      ,[REFERENCE_ID]
      ,[RECOMMENDED_FOR_ID]
      ,[RECOMMENDED_FOR_VALUE]
      ,[START_DATE]
      ,[END_DATE]
	  ,[TILL_DATE]
	  ,[NUMBER_OF_YEARS]
	  ,[NUMBER_OF_MONTHS]
	  ,[NUMBER_OF_DAYS]
      ,[PARENT_RECOMMENDATION_ID]
      ,[PARENT_RECOMMENDATION_VALUE])
	(select PERMIT_APPLICATION_ID
      ,COMMENTS
      ,STAGE_ID
      ,STAGE_VALUE
      ,STATUS_ID
      ,STATUS_VALUE
      ,CURRENT_ACTION_ID
      ,CURRENT_ACTION_VALUE
      ,CURRENT_OFFICER
      ,RECOMMENDATION_ID
      ,RECOMMENDATION_VALUE
      ,NEXT_ACTION_ID
      ,NEXT_ACTION_VALUE
      ,NEXT_OFFICER
      ,ENTERED_BY
      ,ENTERED_DATE
      ,'Admin' as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,'Admin' as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
      ,REFERENCE_ID
      ,RECOMMENDED_FOR_ID
      ,RECOMMENDED_FOR_VALUE
      ,START_DATE
      ,END_DATE
	  ,TILL_DATE
	  ,NUMBER_OF_YEARS
	  ,NUMBER_OF_MONTHS
	  ,NUMBER_OF_DAYS
      ,PARENT_RECOMMENDATION_ID
      ,PARENT_RECOMMENDATION_VALUE
	from #temp_recommendation);
	drop table if exists #temp_recommendation;
	set @inserted_recommendation_id = (SELECT SCOPE_IDENTITY());

if (@is_check_list = 'Y')
BEGIN

-- Taking data from @json_format_recommendation_check_list and inserting it into the #temp_recommendation_checklist --

	SELECT
       --PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST_ID
     -- ,PERMIT_APPLICATION_RECOMMENDATION_ID
      CHECK_LIST_ID as CHECK_LIST_ID
      ,CHECK_LIST_VALUE as CHECK_LIST_VALUE
      ,IS_CHECKED as IS_CHECKED
      ,REFERENCE_ID as REFERENCE_ID into #temp_recommendation_checklist
    FROM OPENJSON(@json_format_recommendation_check_list)
    WITH (
        -- PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST_ID bigint '$.idoBase.permit_application_recommendation_check_list_id',
		--PERMIT_APPLICATION_RECOMMENDATION_ID bigint '$.idoBase.permit_application_recommendation_id',
		CHECK_LIST_ID int '$.idoBase.check_list_id',
		CHECK_LIST_VALUE varchar(5) '$.idoBase.check_list_value',
		IS_CHECKED char(1) '$.idoBase.is_checked',
		REFERENCE_ID bigint '$.idoBase.reference_id'
    ) AS jsonValues;

-- Insert into APP_PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST

	insert into APP_PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST 
	([PERMIT_APPLICATION_RECOMMENDATION_ID]
      ,[CHECK_LIST_ID]
      ,[CHECK_LIST_VALUE]
      ,[IS_CHECKED]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ]
      ,[REFERENCE_ID])
	select @inserted_recommendation_id as PERMIT_APPLICATION_RECOMMENDATION_ID
      ,CHECK_LIST_ID
      ,CHECK_LIST_VALUE
      ,IS_CHECKED
      ,@user_login_id as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,@user_login_id as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
      ,REFERENCE_ID
	from #temp_recommendation_checklist;
	drop table if exists #temp_recommendation_checklist;

END

if (@is_reject_reason = 'Y')
begin

-- Taking data from @json_format_recommendation_reject_reason and inserting it into the #temp_recommendation_reject_reason --

	SELECT
       --PERMIT_APPLICATION_RECOMMENDATION_IREJECTD_REASON_ID
      --,PERMIT_APPLICATION_RECOMMENDATION_ID
      REASON_ID as REASON_ID
      ,REASON_VALUE as REASON_VALUE
      ,IS_CHECKED as IS_CHECKED
	  ,OTHER_REASON as OTHER_REASON
	  ,SECTION_SUFFIX_1 as SECTION_SUFFIX_1
	  ,SECTION_SUFFIX_2 as SECTION_SUFFIX_2
      ,REFERENCE_ID as REFERENCE_ID into #temp_recommendation_reject_reason
    FROM OPENJSON(@json_format_recommendation_reject_reason)
    WITH (
        --PERMIT_APPLICATION_RECOMMENDATION_IREJECTD_REASON_ID bigint '$.idoBase.permit_application_recommendation_irejectd_reason_id',
		--PERMIT_APPLICATION_RECOMMENDATION_ID bigint '$.idoBase.permit_application_recommendation_id',
		REASON_ID int '$.idoBase.reason_id',
		REASON_VALUE varchar(5) '$.idoBase.reason_value',
		IS_CHECKED char(1) '$.idoBase.is_checked',
		OTHER_REASON nvarchar(max) '$.idoBase.other_reason',
		SECTION_SUFFIX_1 varchar(5) '$.idoBase.section_suffix_1',
		SECTION_SUFFIX_2 char(1) '$.idoBase.section_suffix_2',
		REFERENCE_ID bigint '$.idoBase.reference_id'
    ) AS jsonValues;

-- Insert into APP_PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST

	insert into APP_PERMIT_APPLICATION_RECOMMENDATION_REJECT_REASON
	([PERMIT_APPLICATION_RECOMMENDATION_ID]
      ,[REASON_ID]
      ,[REASON_VALUE]
      ,[IS_CHECKED]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ]
      ,[REFERENCE_ID]
      ,[OLD_VALUE]
      ,[OTHER_REASON]
	  ,[SECTION_SUFFIX_1]
	  ,[SECTION_SUFFIX_2])
	select @inserted_recommendation_id as PERMIT_APPLICATION_RECOMMENDATION_ID
      ,REASON_ID
      ,REASON_VALUE
      ,IS_CHECKED
      ,@user_login_id as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,@user_login_id as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
      ,REFERENCE_ID
      ,'' as OLD_VALUE
      ,OTHER_REASON
	  ,SECTION_SUFFIX_1
	  ,SECTION_SUFFIX_2
	from #temp_recommendation_reject_reason;
	drop table if exists #temp_recommendation_reject_reason;

end

if (@is_document = 'Y')
begin

-- Taking Data from @json_format_recommendation and inserting it into the #temp_recommendation_document_file

	SELECT 
	   --DOCUMENT_FILE_ID
      REFERENCE_TYPE_ID as REFERENCE_TYPE_ID
      ,REFERENCE_TYPE_VALUE as REFERENCE_TYPE_VALUE
      ,RELATIVE_PATH as RELATIVE_PATH
      ,FILE_CONTENT as FILE_CONTENT
      ,DOCUMENT_SIZE as DOCUMENT_SIZE
      ,DOCUMENT_TYPE as DOCUMENT_TYPE
      ,DOCUMENT_FILE_NAME as DOCUMENT_FILE_NAME into #temp_recommendation_document_file
    FROM OPENJSON(@json_format_recommendation)
    WITH (
        --DOCUMENT_FILE_ID bigint '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileId',
		REFERENCE_TYPE_ID int '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.ReferenceTypeId',
		REFERENCE_TYPE_VALUE varchar(5) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.ReferenceTypeValue',
		RELATIVE_PATH nvarchar(MAX) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.RelativePath',
		FILE_CONTENT nvarchar(MAX) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.FileContent',
		DOCUMENT_SIZE nvarchar(1000) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentSize',
		DOCUMENT_TYPE nvarchar(1000) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentType',
		DOCUMENT_FILE_NAME nvarchar(1000) '$.ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileName'
    ) AS jsonValues;

-- Insert into APP_DOCUMENT_FILE

	insert into APP_DOCUMENT_FILE 
	([REFERENCE_TYPE_ID]
      ,[REFERENCE_TYPE_VALUE]
      ,[RELATIVE_PATH]
      ,[FILE_CONTENT]
      ,[DOCUMENT_SIZE]
      ,[DOCUMENT_TYPE]
      ,[DOCUMENT_FILE_NAME]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ])
	select REFERENCE_TYPE_ID
      ,REFERENCE_TYPE_VALUE
      ,RELATIVE_PATH
      ,FILE_CONTENT
      ,DOCUMENT_SIZE
      ,DOCUMENT_TYPE
      ,DOCUMENT_FILE_NAME
      ,@user_login_id as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,@user_login_id as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
	from #temp_recommendation_document_file;

	SET @inserted_document_file_id = (SELECT SCOPE_IDENTITY());

	drop table if exists #temp_recommendation_document_file;

-- Taking Data from @json_format_recommendation and inserting it into the #temp_recommendation_document

	SELECT
       --PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT_ID
      --,PERMIT_APPLICATION_RECOMMENDATION_ID
      --,DOCUMENT_FILE_ID
      DMS_REF_NO as DMS_REF_NO
      ,REFERENCE_ID as REFERENCE_ID into #temp_recommendation_document
    FROM OPENJSON(@json_format_recommendation)
    WITH (
        --PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT_ID bigint '$.ibusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_document_id',
		--PERMIT_APPLICATION_RECOMMENDATION_ID bigint '$.ibusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_id',
		--DOCUMENT_FILE_ID bigint '$.ibusPermitApplicationRecommendationDocument.idoBase.document_file_id',
		DMS_REF_NO nvarchar(max) '$.ibusPermitApplicationRecommendationDocument.idoBase.dms_ref_no',
		REFERENCE_ID bigint '$.ibusPermitApplicationRecommendationDocument.idoBase.reference_id'
    ) AS jsonValues;

-- Insert into APP_PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT

	insert into APP_PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT 
	([PERMIT_APPLICATION_RECOMMENDATION_ID]
      ,[DOCUMENT_FILE_ID]
      ,[DMS_REF_NO]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ]
      ,[REFERENCE_ID])
	select @inserted_recommendation_id as PERMIT_APPLICATION_RECOMMENDATION_ID
      ,@inserted_document_file_id as DOCUMENT_FILE_ID
      ,DMS_REF_NO
      ,@user_login_id as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,@user_login_id as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
      ,REFERENCE_ID
	from #temp_recommendation_document;
	drop table if exists #temp_recommendation_document;
end

if (@is_on_hold = 'Y')
begin

-- Taking data from @json_format_recommendation_onhold and inserting it into the #temp_recommendation_onhold --

	SELECT
	   --PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_ID
      --,PERMIT_APPLICATION_RECOMMENDATION_ID
      REASON_FOR_ONHOLD as REASON_FOR_ONHOLD,
	  IS_RESPONDED as IS_RESPONDED
	  ,case when (ONHOLD_RESPONSE_TILL_DATE != 'null' AND ONHOLD_RESPONSE_TILL_DATE != null AND ONHOLD_RESPONSE_TILL_DATE != '') then CAST(REPLACE(ONHOLD_RESPONSE_TILL_DATE, 'Z', '+00:00')as datetimeoffset) else null end as ONHOLD_RESPONSE_TILL_DATE
      ,REFERENCE_ID as REFERENCE_ID into #temp_recommendation_onhold
    FROM OPENJSON(@json_format_recommendation_onhold)
    WITH (
        --PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_ID bigint '$.idoBase.permit_application_recommendation_irejectd_reason_id',
		--PERMIT_APPLICATION_RECOMMENDATION_ID bigint '$.idoBase.permit_application_recommendation_id',
		REASON_FOR_ONHOLD nvarchar(max) '$.idoBase.reason_for_onhold',
		IS_RESPONDED char(1) '$.idoBase.is_responded',
		ONHOLD_RESPONSE_TILL_DATE varchar(50) '$.idoBase.onhold_response_till_date',
		REFERENCE_ID bigint '$.idoBase.reference_id'
    ) AS jsonValues;

-- Insert into APP_PERMIT_APPLICATION_RECOMMENDATION_ONHOLD

	insert into APP_PERMIT_APPLICATION_RECOMMENDATION_ONHOLD 
	([PERMIT_APPLICATION_RECOMMENDATION_ID]
      ,[REASON_FOR_ONHOLD]
	  ,[IS_RESPONDED]
      ,[CREATED_BY]
      ,[CREATED_DATE]
      ,[MODIFIED_BY]
      ,[MODIFIED_DATE]
      ,[DELETED_FLAG]
      ,[UPDATE_SEQ]
      ,[REFERENCE_ID],
	  [ONHOLD_DATE],
	  [ONHOLD_RESPONSE_TILL_DATE])
	select @inserted_recommendation_id  as PERMIT_APPLICATION_RECOMMENDATION_ID
      ,REASON_FOR_ONHOLD
	  ,IS_RESPONDED
      ,@user_login_id as CREATED_BY
      ,GETDATE() as CREATED_DATE
      ,@user_login_id as MODIFIED_BY
      ,GETDATE() as MODIFIED_DATE
      ,'N' as DELETED_FLAG
      ,0 as UPDATE_SEQ
      ,0 as REFERENCE_ID
	  ,GETDATE() as ONHOLD_DATE
	  ,ONHOLD_RESPONSE_TILL_DATE as ONHOLD_RESPONSE_TILL_DATE
	from #temp_recommendation_onhold;
	drop table if exists #temp_recommendation_onhold;

end

end