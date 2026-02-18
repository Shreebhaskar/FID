GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
CREATE OR ALTER     PROCEDURE [dbo].[APP_SP_GenerateEmployerRegistrationStatusInfo]    
(@Registration_Ref_No varchar(50)  
)    
AS    
BEGIN     

declare @Status varchar(5) = null
  
     select @Status =  STATUS_VALUE from APP_EMPLOYER_REGISTRATION with(nolock) where REGISTRATION_REF_NO = @Registration_Ref_No
	 --select @Status
	 if(@Status is not null)
	 begin 

		select cv.CONFIG_CONST_DESCRIPTION Status,cmd.META_DATA_VALUE Information from itg_config_meta_data cmd with(nolock) 
		join  itg_config_value cv with(nolock) on cv.CONFIG_VALUE_SERIAL_ID = cmd.CONFIG_VALUE_SERIAL_ID
		where cv.CONFIG_ID = 2003 and cv.CONFIG_CONSTANT = @Status and cmd.META_DATA_NAME = 'StatusInformation'

	 end
	 else
	 begin 
		
		select top 1 '' Status,'There is no record for the given Reference No.' Information from APP_EMPLOYER_REGISTRATION with(nolock)

	 end
END 