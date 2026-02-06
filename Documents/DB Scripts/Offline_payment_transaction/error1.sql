IF NOT Exists (select * from  [dbo].[ITG_MESSAGE] where MESSAGE_NO=5002 )  
BEGIN     INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY]
,[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])      
VALUES ( 5002, 'The logged-in user does not have the access rights of a Manual Payment Verification Finance Officer to approve the payment.
Please contact the administrator.',6,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)   
END