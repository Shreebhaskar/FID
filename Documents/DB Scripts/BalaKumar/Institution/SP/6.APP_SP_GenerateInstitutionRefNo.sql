USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateInstitutionRefNo]    Script Date: 27-01-2025 11:28:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
  create or      ALTER   PROCEDURE [dbo].[APP_SP_GenerateInstitutionRefNo]    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50)  
)    
AS    
BEGIN     
  
Declare @RefNo varchar(20),@prefix varchar(5),@sufix varchar(10)  

set @prefix = 'IN'
--set @sufix='PCN'

Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   
--SET @RefNo=NULL
if @RefNo is NULL    
 BEGIN    
  Set @RefNo ='000000001'   
 END    
ELSE    
    begin
DECLARE @length INT;
DECLARE @incrementedInt INT;
DECLARE @incrementedString NVARCHAR(10);

-- Get the length of the original string
SET @length = LEN(@RefNo);

-- Convert the string to an integer and increment it
SET @incrementedInt = CAST(@RefNo AS INT) + 1;

-- Convert the incremented integer back to a string with leading zeros
SET @incrementedString = RIGHT(REPLICATE('0', @length) + CAST(@incrementedInt AS NVARCHAR(10)), @length);
SET @RefNo =  @incrementedString;  
	end 

  Update data set data.META_DATA_VALUE = @RefNo     
  from ITG_CONFIG_META_DATA data  WITH(NOLOCK)    
  inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID    
  where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  
  
  set @RefNo = @prefix+@RefNo
  --+@sufix

  select @RefNo

END   
 

 IF NOT Exists (select * from ITG_MESSAGE with(nolock) where MESSAGE_NO=2019 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 2019, 'Your are not an active user. Please contact your administrator.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END
 
 IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL' 
    AND COLUMN_NAME = 'IS_DOCUMENT_UPLOADED'
)
BEGIN
    ALTER TABLE APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL
    ADD IS_DOCUMENT_UPLOADED CHAR(1);
END;
