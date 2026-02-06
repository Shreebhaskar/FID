IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3533 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 3533, 'Please enter the Existing Permit Number for Investor Balanced Application.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3534 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 3534, 'You can apply for Investor Balanced Application before two months by the Investor New Application End Date.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=3535 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 3535, 'Please enter the valid Existing Permit Number for Investor Balanced Application.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END