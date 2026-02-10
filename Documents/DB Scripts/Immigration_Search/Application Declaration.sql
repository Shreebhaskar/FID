IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION 
WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='IMMSC' 
and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND 
DECLARATION='I/We solemnly declare(s) that the information requested would be solely used for the purpose applied for or as 
stated on my application. I/We also understand that using this information for any other purpose is a serious offence under Section
64 (1) (a), Part 9 of the Immigration Act 2003.'
and DECLARATION_BY_VALUE='PRIAP') 
BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID]
,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],
[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID],[IS_DOCUMENT_REQUIRED],[IS_APPLICATION_DECLARATION])
SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='IMMSC' and PERMIT_TYPE_ID=4012)
,'I/We solemnly declare(s) that the information requested would be solely used for the purpose applied for or as 
stated on my application. I/We also understand that using this information for any other purpose is a serious offence under Section
64 (1) (a), Part 9 of the Immigration Act 2003.','4022',
'NEWRG','N','4010','PRIAP','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0,'','';END;