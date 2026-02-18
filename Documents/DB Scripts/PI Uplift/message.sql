IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3583 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE]
,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],
[REFERENCE_ID]) 
VALUES 
( 3583, 'Selected location does not match official records. Please check and update',3,'ERROR',
'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3584 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE]
,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],
[REFERENCE_ID]) 
VALUES 
( 3584, 'The logged-in user is not authorized to update this change.',3,'ERROR',
'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end