IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VESCN' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VESCN' and VIEW_NAME_VALUE='VESCN'),
 647,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,636)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBA' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBA' and VIEW_NAME_VALUE='VESCN'),
 648,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,637)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBB' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBB' and VIEW_NAME_VALUE='VESCN'),
 649,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,638)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBC' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBC' and VIEW_NAME_VALUE='VESCN'),
 650,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,639)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBD' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBD' and VIEW_NAME_VALUE='VESCN'),
 651,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,640)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBE' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBE' and VIEW_NAME_VALUE='VESCN'),
 652,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,641)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBF' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBF' and VIEW_NAME_VALUE='VESCN'),
 653,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,642)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBG' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBG' and VIEW_NAME_VALUE='VESCN'),
 654,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,643)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBH' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBH' and VIEW_NAME_VALUE='VESCN'),
 655,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,644)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBI' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBI' and VIEW_NAME_VALUE='VESCN'),
 656,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,645)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBJ' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBJ' and VIEW_NAME_VALUE='VESCN'),
 657,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,646)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewExemptionSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewExemptionSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 658,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,647)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 659,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,648)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 660,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,649)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 661,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,650)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 662,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,651)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 663,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,652)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 664,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,653)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 665,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,654)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 666,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,655)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 667,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,656)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 668,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,657)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 669,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,658)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 670,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,659)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 671,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,660)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 672,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,661)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 673,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,662)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 674,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,663)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 675,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,664)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 676,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,665)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 677,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,666)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 678,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,667)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VESCN' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VESCN' and VIEW_NAME_VALUE='VESCN'),
 679,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,668)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBA' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBA' and VIEW_NAME_VALUE='VESCN'),
 680,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,669)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBB' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBB' and VIEW_NAME_VALUE='VESCN'),
 681,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,670)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBC' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBC' and VIEW_NAME_VALUE='VESCN'),
 682,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,671)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBD' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBD' and VIEW_NAME_VALUE='VESCN'),
 683,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,672)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBE' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBE' and VIEW_NAME_VALUE='VESCN'),
 684,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,673)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBF' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBF' and VIEW_NAME_VALUE='VESCN'),
 685,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,674)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBG' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBG' and VIEW_NAME_VALUE='VESCN'),
 686,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,675)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBH' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBH' and VIEW_NAME_VALUE='VESCN'),
 687,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,676)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBI' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBI' and VIEW_NAME_VALUE='VESCN'),
 688,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,677)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEFBJ' and VIEW_NAME_VALUE='VESCN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEFBJ' and VIEW_NAME_VALUE='VESCN'),
 689,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,678)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewExemptionSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewExemptionSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 690,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,679)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 691,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,680)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 692,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,681)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 693,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,682)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 694,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,683)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 695,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,684)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 696,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,685)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 697,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,686)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 698,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,687)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 699,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,688)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 700,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,689)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 701,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,690)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 702,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,691)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 703,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,692)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 704,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,693)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 705,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,694)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 706,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,695)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 707,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,696)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 708,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,697)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 709,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,698)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption View Exemption View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption View Exemption View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 710,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,699)END


 IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 568,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,557)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 569,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,558)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 570,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,559)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 571,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,560)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 572,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,561)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 573,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,562)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 574,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,563)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 575,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,564)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 576,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,565)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 577,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,566)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 578,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,567)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 579,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,568)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 580,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,569)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 581,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,570)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 582,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,571)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 583,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,572)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 584,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,573)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 585,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,574)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 586,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,575)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 587,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,576)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EASSN' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EASSN' and VIEW_NAME_VALUE='EASSN'),
 589,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,578)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EPETE' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EPETE' and VIEW_NAME_VALUE='EASSN'),
 590,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,579)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EFBTN' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EFBTN' and VIEW_NAME_VALUE='EASSN'),
 591,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,580)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAOBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAOBT' and VIEW_NAME_VALUE='EASSN'),
 592,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,581)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADSC' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADSC' and VIEW_NAME_VALUE='EASSN'),
 593,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,582)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAATB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAATB' and VIEW_NAME_VALUE='EASSN'),
 594,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,583)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAPSB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAPSB' and VIEW_NAME_VALUE='EASSN'),
 595,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,584)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EDSBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EDSBT' and VIEW_NAME_VALUE='EASSN'),
 596,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,585)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADVB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADVB' and VIEW_NAME_VALUE='EASSN'),
 597,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,586)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADPB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADPB' and VIEW_NAME_VALUE='EASSN'),
 598,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,587)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADRB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADRB' and VIEW_NAME_VALUE='EASSN'),
 599,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,588)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAHTB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAHTB' and VIEW_NAME_VALUE='EASSN'),
 600,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,589)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAAOT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAAOT' and VIEW_NAME_VALUE='EASSN'),
 601,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,590)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EASAB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EASAB' and VIEW_NAME_VALUE='EASSN'),
 602,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,591)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EARCT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EARCT' and VIEW_NAME_VALUE='EASSN'),
 603,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,592)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EACSB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EACSB' and VIEW_NAME_VALUE='EASSN'),
 604,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,593)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EABIT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EABIT' and VIEW_NAME_VALUE='EASSN'),
 605,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,594)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAPBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAPBT' and VIEW_NAME_VALUE='EASSN'),
 606,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,595)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 607,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,596)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 608,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,597)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 609,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,598)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 610,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,599)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 611,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,600)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 612,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,601)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 613,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,602)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 614,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,603)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 615,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,604)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 616,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,605)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 617,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,606)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 618,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,607)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 619,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,608)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 620,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,609)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 621,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,610)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 622,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,611)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 623,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,612)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 624,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,613)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 625,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,614)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 626,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,615)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 627,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,616)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 628,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,617)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EASSN' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EASSN' and VIEW_NAME_VALUE='EASSN'),
 629,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,618)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EPETE' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EPETE' and VIEW_NAME_VALUE='EASSN'),
 630,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,619)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EFBTN' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EFBTN' and VIEW_NAME_VALUE='EASSN'),
 631,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,620)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAOBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAOBT' and VIEW_NAME_VALUE='EASSN'),
 632,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,621)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADSC' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADSC' and VIEW_NAME_VALUE='EASSN'),
 633,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,622)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAATB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAATB' and VIEW_NAME_VALUE='EASSN'),
 634,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,623)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAPSB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAPSB' and VIEW_NAME_VALUE='EASSN'),
 635,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,624)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EDSBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EDSBT' and VIEW_NAME_VALUE='EASSN'),
 636,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,625)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADVB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADVB' and VIEW_NAME_VALUE='EASSN'),
 637,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,626)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADPB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADPB' and VIEW_NAME_VALUE='EASSN'),
 638,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,627)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EADRB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EADRB' and VIEW_NAME_VALUE='EASSN'),
 639,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,628)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAHTB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAHTB' and VIEW_NAME_VALUE='EASSN'),
 640,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,629)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAAOT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAAOT' and VIEW_NAME_VALUE='EASSN'),
 641,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,630)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EASAB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EASAB' and VIEW_NAME_VALUE='EASSN'),
 642,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,631)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EARCT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EARCT' and VIEW_NAME_VALUE='EASSN'),
 643,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,632)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EACSB' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EACSB' and VIEW_NAME_VALUE='EASSN'),
 644,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,633)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EABIT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EABIT' and VIEW_NAME_VALUE='EASSN'),
 645,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,634)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Exemption Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='EAPBT' and VIEW_NAME_VALUE='EASSN'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Exemption Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='EAPBT' and VIEW_NAME_VALUE='EASSN'),
 646,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,635)END
