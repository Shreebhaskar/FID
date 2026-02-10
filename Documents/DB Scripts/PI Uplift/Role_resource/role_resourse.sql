IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 895,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,884)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 896,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,885)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 897,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,886)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 898,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,887)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 899,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,888)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 900,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,889)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 901,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,890)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 902,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,891)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 903,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,892)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 904,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,893)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 905,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,894)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 906,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,895)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 907,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,896)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 908,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,897)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 909,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,898)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 910,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,899)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 911,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,900)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 912,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,901)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 913,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,902)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 914,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,903)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 915,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,904)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 916,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,905)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 917,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,906)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 918,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,907)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVR' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVR' and VIEW_NAME_VALUE='PISVR'),
 919,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,908)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVA' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVA' and VIEW_NAME_VALUE='PISVR'),
 920,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,909)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVB' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVB' and VIEW_NAME_VALUE='PISVR'),
 921,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,910)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVC' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVC' and VIEW_NAME_VALUE='PISVR'),
 922,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,911)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVD' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVD' and VIEW_NAME_VALUE='PISVR'),
 923,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,912)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVE' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVE' and VIEW_NAME_VALUE='PISVR'),
 924,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,913)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVF' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVF' and VIEW_NAME_VALUE='PISVR'),
 925,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,914)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVG' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVG' and VIEW_NAME_VALUE='PISVR'),
 926,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,915)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVH' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVH' and VIEW_NAME_VALUE='PISVR'),
 927,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,916)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVI' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVI' and VIEW_NAME_VALUE='PISVR'),
 928,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,917)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVJ' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVJ' and VIEW_NAME_VALUE='PISVR'),
 929,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,918)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVK' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVK' and VIEW_NAME_VALUE='PISVR'),
 930,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,919)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVL' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVL' and VIEW_NAME_VALUE='PISVR'),
 931,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,920)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVM' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVM' and VIEW_NAME_VALUE='PISVR'),
 932,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,921)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVN' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVN' and VIEW_NAME_VALUE='PISVR'),
 933,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,922)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVO' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVO' and VIEW_NAME_VALUE='PISVR'),
 934,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,923)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVP' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVP' and VIEW_NAME_VALUE='PISVR'),
 935,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,924)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='PI Uplift Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PISVQ' and VIEW_NAME_VALUE='PISVR'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='PI Uplift Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PISVQ' and VIEW_NAME_VALUE='PISVR'),
 936,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,925)END
