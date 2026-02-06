GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
CREATE OR ALTER     PROCEDURE [dbo].[APP_SP_GetAllEnabledDocumentfromConfig]    
(@Confid_Id bigint 
)    
AS    
BEGIN   

  select Cv.CONFIG_ID,cv.CONFIG_VALUE_SERIAL_ID,cv.CONFIG_CONSTANT,cv.CONFIG_CONST_DESCRIPTION into #Meta from itg_config_value cv with(nolock) 
  join itg_config_meta_data CMD with(nolock) on cmd.CONFIG_VALUE_SERIAL_ID  = cv.CONFIG_VALUE_SERIAL_ID
  where cv.CONFIG_ID = @Confid_Id and cmd.META_DATA_NAME = 'Enable_Document' and cmd.META_DATA_VALUE = 'Y'

  select me.CONFIG_ID,me.CONFIG_VALUE_SERIAL_ID,me.CONFIG_CONSTANT,me.CONFIG_CONST_DESCRIPTION,cmd.META_DATA_VALUE Is_Manadatory
  into #Mandatory from #Meta me 
 left join itg_config_meta_data CMD with(nolock) on cmd.CONFIG_VALUE_SERIAL_ID  = me.CONFIG_VALUE_SERIAL_ID
  where me.CONFIG_ID = @Confid_Id and cmd.META_DATA_NAME = 'Mandatory' 

   select me.CONFIG_ID,me.CONFIG_VALUE_SERIAL_ID,me.CONFIG_CONSTANT,me.CONFIG_CONST_DESCRIPTION,me.Is_Manadatory, isnull(cd.META_DATA_VALUE,'N') ForForeignShareHolder
   from #Mandatory me 
   outer apply (select * from itg_config_meta_data CMD with(nolock) where cmd.CONFIG_VALUE_SERIAL_ID  = me.CONFIG_VALUE_SERIAL_ID
   and cmd.META_DATA_NAME = 'ForForeignShareHolder' ) cd

END  