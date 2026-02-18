IF NOT EXISTS(SELECT * FROM ITG_GROUP WHERE GROUP_NAME = 'Manual Payment Verification Finance Officer')  
BEGIN 
INSERT INTO [dbo].[ITG_GROUP]      
([GROUP_NAME],[BEGIN_DATE],[END_DATE],STATUS_ID,STATUS_VALUE,[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE]
,[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])     
VALUES             ('Manual Payment Verification Finance Officer',GETDATE(),null,1,'ACTIV','Admin',GETDATE(),'Admin',GETDATE(),'N',0,0)             end










