

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3529 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 3529, '{0} - has been added multiple times in the list. Please remove the duplicate records.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END

