
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
CREATE OR ALTER     PROCEDURE [dbo].[APP_SP_GetAllEmployerRegistrationApplicationChild]    
(@Employer_Registration_Id bigint 
)    
AS    
BEGIN   

  --- Table 0
  select * from APP_EMPLOYER_REGISTRATION_STATUS_HISTORY with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

  --- Table 1
  select * from APP_EMPLOYER_REGISTRATION_CONTACTS with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

  --- Table 2
  select * from APP_EMPLOYER_REGISTRATION_NOTES with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

   --- Table 3
  select * from APP_EMPLOYER_REGISTRATION_ASSIGNED_OFFICER_HISTORY with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

  --- Table 4
  select * from APP_EMPLOYER_REGISTRATION_DOCUMENT with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

  --- Table 5
  select * from APP_EMPLOYER_REGISTRATION_EMAIL_HISTORY with(nolock) where EMPLOYER_REGISTRATION_ID =@Employer_Registration_Id;

END    
    