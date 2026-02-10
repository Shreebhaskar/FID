USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateInstitutionRegistrationRefNo]    Script Date: 27-01-2025 10:15:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
   create or ALTER   PROCEDURE [dbo].[APP_SP_GenerateInstitutionRegistrationRefNo]    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50)  
)    
AS    
BEGIN     
  
Declare @RefNo varchar(50),@prefix varchar(5);   

set @prefix = 'INS'

Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   
if @RefNo is NULL    
 BEGIN    
  Set @RefNo = CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1), 2), '00001')  
  
    
 END    
ELSE    
    
 BEGIN    

  
 if ((select SUBSTRING(@RefNo, 1, 2)) = (SELECT RIGHT(YEAR(GETDATE()), 2) )) 
   BEGIN    
  SET @RefNo = CONVERT(bigint, @RefNo) + 1;
   END    
  else     
   BEGIN    
    
    Set @RefNo = CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1), 2), '00001')    
  --  Select @RefNo;    
   END   

   set @RefNo =  @RefNo
   END

  Update data set data.META_DATA_VALUE = @RefNo     
  from ITG_CONFIG_META_DATA data  WITH(NOLOCK)    
  inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID    
  where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  
  
  set @RefNo = @prefix+@RefNo
  select @RefNo   
    
     
END    
    
