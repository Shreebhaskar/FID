USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateStudyPermitApplicationRefNo]    Script Date: 27-12-2024 14:46:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

   create          PROCEDURE [dbo].APP_SP_GenerateResidentPermitApplicationRefNo    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50)
)    
AS    
BEGIN     
  
Declare @RefNo varchar(20),@prefix varchar(5),@suffix varchar(5);   

if (@METADATANAME = 'PermitApplicationRefNo')
begin
	Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationPrefix'  

Select @suffix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'Applicationsuffix'  

Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  end
else
begin	Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationPrefix'    Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)     left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  endif @RefNo is NULL     BEGIN      Set @RefNo = CONCAT((SELECT (RIGHT('0' + RTRIM(year(GETDATE())), 2))), RIGHT('0' + RTRIM(MONTH(GETDATE())), 2), '0001')         END    ELSE         BEGIN       if ((select SUBSTRING(@RefNo, 3, 2)) = (select RIGHT('0' + RTRIM(MONTH(GETDATE())), 2)))    BEGIN      SET @RefNo = CONVERT(bigint, @RefNo) + 1;   END      else        BEGIN            Set @RefNo = CONCAT((SELECT (RIGHT('0' + RTRIM(year(GETDATE())), 2))), RIGHT('0' + RTRIM(MONTH(GETDATE())), 2), '0001')        --  Select @RefNo;       END      set @RefNo =  @RefNo   END  Update data set data.META_DATA_VALUE = @RefNo       from ITG_CONFIG_META_DATA data  WITH(NOLOCK)      inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME    if (@METADATANAME = 'PermitApplicationRefNo')
begin
set @RefNo = @prefix+@RefNo+@suffix
endelsebeginset @RefNo = @prefix+@RefNoend  select @RefNo  
    
END    
    
