USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateEmployerRegistrationRefNo]    Script Date: 05-06-2024 09:40:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
CREATE OR ALTER     PROCEDURE [dbo].[APP_SP_GenerateEmployerRegistrationRefNo]    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50)  
)    
AS    
BEGIN     
  
Declare @RefNo varchar(20),@prefix varchar(5);   

set @prefix = 'EMRG'

Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   

if @RefNo is NULL    
 BEGIN    
  Set @RefNo = CONCAT((SELECT CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1),2),RIGHT('0' + RTRIM(MONTH(GETDATE())), 2))), RIGHT('0' + RTRIM(day(GETDATE())), 2), '0001')   
    
  --Select @prefix+@RefNo    
    
 END    
ELSE    
    
 BEGIN    


  if ((Select SUBSTRING(@RefNo, 5, 6)) =
(SELECT CONCAT((SELECT CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1),2),RIGHT('0' + RTRIM(MONTH(GETDATE())), 2))),RIGHT('0' + RTRIM(day(GETDATE())), 2)) ) ) 
   BEGIN    
    Set @RefNo = CONCAT((SELECT CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1),2),RIGHT('0' + RTRIM(MONTH(GETDATE())), 2))), RIGHT('0' + RTRIM(day(GETDATE())), 2),
	(FORMAT((Select SUBSTRING(@RefNo, 11, 5) + 1), '000#')));    
    
   END    
  else     
   BEGIN    
    
    Set @RefNo = CONCAT((SELECT CONCAT(RIGHT(CONVERT(VARCHAR(8), GETDATE(), 1),2),RIGHT('0' + RTRIM(MONTH(GETDATE())), 2))), RIGHT('0' + RTRIM(day(GETDATE())), 2), '0001')    
    --Select @RefNo;    
   END   

   set @RefNo = @prefix + @RefNo
    
  Update data set data.META_DATA_VALUE = @RefNo     
  from ITG_CONFIG_META_DATA data  WITH(NOLOCK)    
  inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID    
  where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME    
    
  Select @RefNo    
    
 END    
END    
    