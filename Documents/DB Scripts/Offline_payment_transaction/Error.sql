SELECT * FROM itg_message WHERE MESSAGE_NO >5001

IF NOT Exists (select * from  [dbo].[ITG_MESSAGE] where MESSAGE_NO=5001 )  
BEGIN     INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY]
,[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])      
VALUES ( 5001, 'User is not configured in Group for Verification.',6,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)   
END

update itg_message set MESSAGE='Logged in User is not having the access rights
of Finance Group to approve the Payment. Please contact the Administrator.' where MESSAGE_NO=5001