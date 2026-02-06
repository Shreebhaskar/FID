USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GetAllInstitutionRegistrationApplicationChild]    Script Date: 30-01-2025 10:54:01 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
  create or    ALTER   PROCEDURE [dbo].[APP_SP_GetAllInstitutionRegistrationApplicationChild]    
(@Institution_Registration_Id bigint 
)    
AS    
BEGIN   

  --- Table 0
  select * from APP_INSTITUTION_REGISTRATION_STATUS_HISTORY with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

  --- Table 1
  select * from APP_INSTITUTION_REGISTRATION_CONTACTS with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

  --- Table 2
  select * from APP_INSTITUTION_REGISTRATION_NOTES with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

   --- Table 3
  select * from APP_INSTITUTION_REGISTRATION_ASSIGNED_OFFICER_HISTORY with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

  --- Table 4
  select * from APP_INSTITUTION_REGISTRATION_DOCUMENT with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

  --- Table 5
  select * from APP_INSTITUTION_REGISTRATION_EMAIL_HISTORY with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id;

  --- Table 6
  select * from APP_INSTITUTION_REGISTRATION_DOCUMENT_REJECTION_REASON with(nolock) where INSTITUTION_REGISTRATION_DOCUMENT_ID in (
  select INSTITUTION_REGISTRATION_DOCUMENT_ID from APP_INSTITUTION_REGISTRATION_DOCUMENT with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id);

  --- Table 7
  select * from APP_INSTITUTION_REGISTRATION_NOTES_REJECTION_REASON with(nolock) where INSTITUTION_REGISTRATION_NOTES_ID 
  in (select INSTITUTION_REGISTRATION_NOTES_ID from APP_INSTITUTION_REGISTRATION_NOTES with(nolock) where INSTITUTION_REGISTRATION_ID =@Institution_Registration_Id);

END    
    
