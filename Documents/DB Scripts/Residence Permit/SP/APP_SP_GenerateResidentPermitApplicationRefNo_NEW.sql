


USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateResidentPermitApplicationRefNo]    Script Date: 08/01/2025 11:01:26 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR  ALTER  PROCEDURE [dbo].[APP_SP_GenerateResidentPermitApplicationRefNo]    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50),
@IS_REGIONAL_COUNTRY varchar(1)
)    
AS    
BEGIN     
  
Declare @RefNo varchar(20),@prefix varchar(5),@suffix varchar(5);   

if (@METADATANAME = 'PermitApplicationRefNo')
begin


if (@IS_REGIONAL_COUNTRY = 'Y' OR @IS_REGIONAL_COUNTRY IS NULL OR @IS_REGIONAL_COUNTRY ='')
begin

	Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationPrefix'  


 Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  ENDElsebegin	Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationInterPrefix'  

SET @METADATANAME='PermitInterApplicationRefNo'

 Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAMEend
  Select @suffix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'Applicationsuffix'  end
else
beginif (@METADATANAME = 'DependentPermitRefNo')begin
if (@IS_REGIONAL_COUNTRY = 'Y' OR @IS_REGIONAL_COUNTRY IS NULL OR @IS_REGIONAL_COUNTRY ='')
begin
Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'Dependentprefix'  	Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   ENDELSEBEGINSelect @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'DependentInterprefix'  SET @METADATANAME='DependentinterPermitRefNo'	Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   ENDendelsebeginif (@IS_REGIONAL_COUNTRY = 'Y' OR @IS_REGIONAL_COUNTRY IS NULL OR @IS_REGIONAL_COUNTRY ='')
beginSelect @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationPrefix'  	  Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)     left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME    END  ELSE  BEGIN  Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
	left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
	where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'ApplicationInterPrefix'  	SET @METADATANAME='PermitInterRefNo'   Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)     left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME    ENDendENDif @RefNo is NULL     BEGIN      Set @RefNo = CONCAT((SELECT (RIGHT('0' + RTRIM(year(GETDATE())), 2))), RIGHT('0' + RTRIM(MONTH(GETDATE())), 2), '0001')         END    ELSE         BEGIN       if ((select SUBSTRING(@RefNo, 3, 2)) = (select RIGHT('0' + RTRIM(MONTH(GETDATE())), 2)))    BEGIN      SET @RefNo = CONVERT(bigint, @RefNo) + 1;   END      else        BEGIN            Set @RefNo = CONCAT((SELECT (RIGHT('0' + RTRIM(year(GETDATE())), 2))), RIGHT('0' + RTRIM(MONTH(GETDATE())), 2), '0001')        --  Select @RefNo;       END      set @RefNo =  @RefNo   END  Update data set data.META_DATA_VALUE = @RefNo       from ITG_CONFIG_META_DATA data  WITH(NOLOCK)      inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME    if (@METADATANAME = 'PermitApplicationRefNo')
begin
set @RefNo = @prefix+@RefNo+@suffix
endelsebeginset @RefNo = @prefix+@RefNoend  select @RefNo  
    
END    
    
