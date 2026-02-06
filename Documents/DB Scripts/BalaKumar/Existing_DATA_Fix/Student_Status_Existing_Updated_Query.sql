USE [FIJI_IMMI_DB]
GO

INSERT INTO [dbo].[APP_STUDENT_PERMIT_STATUS]
           ([PERMIT_NO]
           ,[STATUS_ID]
           ,[STATUS_VALUE]
           ,[COMMENTS]
           ,[CREATED_BY]
           ,[CREATED_DATE]
           ,[MODIFIED_BY]
           ,[MODIFIED_DATE]
           ,[DELETED_FLAG]
           ,[UPDATE_SEQ]
           ,[REFERENCE_ID])
     select
           pa.PERMIT_NUMBER as PERMIT_NO,6515 as STATUS_ID,'ACTVE' as STATUS_VALUE,'' as COMMENTS,'ADMIN' as CREATED_BY ,
		   getdate() as [CREATED_DATE],'ADMIN' as [MODIFIED_BY],getdate() as [MODIFIED_DATE],'N' as [DELETED_FLAG],0 as [UPDATE_SEQ],0  as [REFERENCE_ID]
		   from APP_PERMIT_APPLICATION pa
		   where pa.PERMIT_CATEGORY_VALUE='STUPR'
and STATUS_VALUE='APPRV'
and PERMIT_NUMBER is not null
GO


