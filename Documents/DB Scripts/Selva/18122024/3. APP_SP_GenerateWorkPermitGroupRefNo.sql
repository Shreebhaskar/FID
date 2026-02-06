
CREATE OR ALTER   PROCEDURE [dbo].[APP_SP_GenerateWorkPermitGroupRefNo]

@CONFIG_ID int ,
@CONFIG_CONSTANT varchar(5) ,
@METADATANAME varchar(50)
AS
BEGIN
	  
Declare @RefNo varchar(20),@prefix varchar(20);   


Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   

Select @prefix = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = 'WorkPermitGroupRefNoPrefix'

if @RefNo is NULL    
 BEGIN    
  Set @RefNo  =CONCAT(RIGHT(CONVERT(varchar, GETDATE(), 112), 6),'01')
    
	SELECT  @RefNo

 END    
ELSE    
    
 BEGIN    


  if ((Select SUBSTRING(@RefNo, 0, 7)) = (SELECT RIGHT(CONVERT(varchar, GETDATE(), 112), 6)))
			BEGIN
	 Set @RefNo = CONCAT((Select RIGHT(CONVERT(varchar,GETDATE(),112),6)), (FORMAT((Select SUBSTRING(@RefNo, 7,9) + 1), '0#')));

			END
		else 
			BEGIN

				Set @RefNo =CONCAT((SELECT RIGHT(CONVERT(varchar, GETDATE(), 112), 6)), '01')
			END

		Update data set data.META_DATA_VALUE = @RefNo 
		from ITG_CONFIG_META_DATA data  WITH(NOLOCK)
		inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID
		where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME
	

         SELECT @RefNo = @prefix+@RefNo

		Select @RefNo

END

end