USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateInstitutionRegistrationStatusInfo]    Script Date: 30-01-2025 10:56:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
create or      ALTER   PROCEDURE [dbo].[APP_SP_GenerateInstitutionRegistrationStatusInfo]    
(@Registration_Ref_No varchar(50)  
)    
AS    
BEGIN
    declare @Status varchar(5) = null;

    -- Fetch STATUS_VALUE for the given Registration Reference Number
    select @Status = STATUS_VALUE 
    from APP_INSTITUTION_REGISTRATION with(nolock) 
    where REGISTRATION_REF_NO = @Registration_Ref_No;
	--select @Status;
    -- Check if @Status is not null
    if (@Status is not null)
    begin 
        if (@Status = 'PEAPP' or @Status = 'REFRE')
        begin
            -- Query for PEAPP or REFRE
          select 
    checkStatus.META_DATA_VALUE as Status,
    statusInfo.META_DATA_VALUE as Information
from itg_config_meta_data checkStatus with(nolock)
join itg_config_meta_data statusInfo with(nolock)
    on checkStatus.CONFIG_VALUE_SERIAL_ID = statusInfo.CONFIG_VALUE_SERIAL_ID
join itg_config_value cv with(nolock)
    on cv.CONFIG_VALUE_SERIAL_ID = checkStatus.CONFIG_VALUE_SERIAL_ID
where cv.CONFIG_ID = 2003
  and cv.CONFIG_CONSTANT = @Status
  and checkStatus.META_DATA_NAME = 'CheckStatus'
  and statusInfo.META_DATA_NAME = 'StatusInformation';

			   --select union status,Information
        end
        else
        begin
            -- Query for other statuses
            select 
                cv.CONFIG_CONST_DESCRIPTION as Status, 
                cmd.META_DATA_VALUE as Information
            from itg_config_meta_data cmd with(nolock)
            join itg_config_value cv with(nolock) 
                on cv.CONFIG_VALUE_SERIAL_ID = cmd.CONFIG_VALUE_SERIAL_ID
            where cv.CONFIG_ID = 2003 
              and cv.CONFIG_CONSTANT = @Status 
              and cmd.META_DATA_NAME = 'StatusInformation';
        end
    end
    else
    begin 
        -- No record found for the given Registration Reference Number
        select top 1 
            '' as Status, 
            'There is no record for the given Reference No.' as Information 
        from APP_INSTITUTION_REGISTRATION with(nolock);
    end
END;

