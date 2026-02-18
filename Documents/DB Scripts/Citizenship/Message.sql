--SELECT* FROM itg_message WHERE MESSAGE_NO =3524

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5551 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE]
,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],
[REFERENCE_ID]) 
VALUES 
( 5551, 'Another Citizenship application is in progress for this passport number.',3,'ERROR',
'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3580 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE]
,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],
[REFERENCE_ID]) 
VALUES 
( 3580, 'You’re over 18 years old. Please select the correct Citizenship - above 18 category.',3,'ERROR',
'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3581 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE]
,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],
[REFERENCE_ID]) 
VALUES 
( 3581, 'You’re below 18 years old. Please select the correct Citizenship - below 18 category.',3,'ERROR',
'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end