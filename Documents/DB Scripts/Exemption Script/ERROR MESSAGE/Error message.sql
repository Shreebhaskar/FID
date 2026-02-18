IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5501)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5501,'You’re over 18 years old. Please select the correct exemption category from the list.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5502)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5502,'Selection of Fiji as the country of citizenship is not allowed if you are applying for exemption. Please choose a different country.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end



IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5503)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5503,'This category is only for unmarried children under 18. Please apply under a different category.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end




IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5504)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5504,'The country of your passport must match the country of citizenship.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end



IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5505)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5505,'Please add the {1} Document for Guardian - {0}.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5506)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5506,'Please add the Document for Guardian- {0}.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end

IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5507)BEGIN 
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES (5507,'Applicant currently holds a valid permit {0} and is active.Please Cancel that valid permit then approve the Exemption Status.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end



IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5508)BEGIN 
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES (5508,'Applicant currently holds a valid permit {0} and is active, Exemption will be inactive on approval.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5509)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5509,'Son or Daughter Age is above 18.So Please apply the Family Member of an Exempted Person category.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5510)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5510,'The Exemption Application was Already assigned to the selected user.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end


IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=5511)
BEGIN INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],
[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) 
VALUES (5511,'Applicant currently holds a valid permit {0} and is active.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0) end




