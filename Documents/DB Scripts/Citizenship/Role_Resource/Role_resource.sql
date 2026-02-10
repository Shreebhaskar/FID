IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 688,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,677)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 689,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,678)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 690,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,679)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 691,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,680)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 692,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,681)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 693,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,682)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 694,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,683)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 695,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,684)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 696,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,685)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 697,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,686)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 698,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,687)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 699,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,688)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 700,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,689)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 701,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,690)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 702,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,691)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 703,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,692)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 704,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,693)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 705,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,694)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 706,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,695)END


IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 707,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,696)END


IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 708,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,697)END


IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 709,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,698)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 710,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,699)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAP' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAP' and VIEW_NAME_VALUE='CITAP'),
 711,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,700)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAB' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAB' and VIEW_NAME_VALUE='CITAP'),
 712,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,701)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAC' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAC' and VIEW_NAME_VALUE='CITAP'),
 713,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,702)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAD' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAD' and VIEW_NAME_VALUE='CITAP'),
 714,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,703)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAE' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAE' and VIEW_NAME_VALUE='CITAP'),
 715,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,704)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAF' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAF' and VIEW_NAME_VALUE='CITAP'),
 716,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,705)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAG' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAG' and VIEW_NAME_VALUE='CITAP'),
 717,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,706)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAH' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAH' and VIEW_NAME_VALUE='CITAP'),
 718,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,707)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAI' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAI' and VIEW_NAME_VALUE='CITAP'),
 719,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,708)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAJ' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAJ' and VIEW_NAME_VALUE='CITAP'),
 720,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,709)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAK' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAK' and VIEW_NAME_VALUE='CITAP'),
 721,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,710)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAL' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAL' and VIEW_NAME_VALUE='CITAP'),
 722,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,711)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAM' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAM' and VIEW_NAME_VALUE='CITAP'),
 723,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,712)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAN' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAN' and VIEW_NAME_VALUE='CITAP'),
 724,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,713)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAO' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAO' and VIEW_NAME_VALUE='CITAP'),
 725,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,714)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAP' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAP' and VIEW_NAME_VALUE='CITAP'),
 726,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,715)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAQ' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAQ' and VIEW_NAME_VALUE='CITAP'),
 727,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,716)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Citizenship Application Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITAR' and VIEW_NAME_VALUE='CITAP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Citizenship Application Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITAR' and VIEW_NAME_VALUE='CITAP'),
 728,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,717)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 729,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,718)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 730,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,719)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 731,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,720)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 732,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,721)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 733,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,722)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 734,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,723)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 735,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,724)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 736,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,725)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 737,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,726)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 738,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,727)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 739,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,728)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 740,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,729)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 741,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,730)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 742,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,731)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 743,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,732)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 744,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,733)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 745,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,734)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 746,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,735)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 747,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,736)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 748,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,737)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 749,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,738)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 750,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,739)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 751,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,740)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'),
 752,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,741)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBB' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBB' and VIEW_NAME_VALUE='CITBP'),
 753,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,742)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBC' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBC' and VIEW_NAME_VALUE='CITBP'),
 754,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,743)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBD' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBD' and VIEW_NAME_VALUE='CITBP'),
 755,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,744)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBE' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBE' and VIEW_NAME_VALUE='CITBP'),
 756,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,745)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBF' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBF' and VIEW_NAME_VALUE='CITBP'),
 757,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,746)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBG' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBG' and VIEW_NAME_VALUE='CITBP'),
 758,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,747)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBH' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBH' and VIEW_NAME_VALUE='CITBP'),
 759,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,748)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBI' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBI' and VIEW_NAME_VALUE='CITBP'),
 760,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,749)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBJ' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBJ' and VIEW_NAME_VALUE='CITBP'),
 761,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,750)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBK' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBK' and VIEW_NAME_VALUE='CITBP'),
 762,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,751)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBL' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBL' and VIEW_NAME_VALUE='CITBP'),
 763,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,752)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBM' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBM' and VIEW_NAME_VALUE='CITBP'),
 764,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,753)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBN' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBN' and VIEW_NAME_VALUE='CITBP'),
 765,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,754)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBO' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBO' and VIEW_NAME_VALUE='CITBP'),
 766,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,755)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'),
 767,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,756)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBQ' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBQ' and VIEW_NAME_VALUE='CITBP'),
 768,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,757)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBR' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBR' and VIEW_NAME_VALUE='CITBP'),
 769,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,758)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 770,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,759)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 771,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,760)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 772,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,761)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 773,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,762)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 774,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,763)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 775,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,764)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 776,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,765)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 777,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,766)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 778,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,767)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 779,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,768)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 780,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,769)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 781,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,770)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 782,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,771)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 783,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,772)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 784,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,773)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 785,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,774)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 786,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,775)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 787,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,776)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 788,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,777)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 789,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,778)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 790,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,779)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 791,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,780)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 792,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,781)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'),
 793,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,782)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBB' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBB' and VIEW_NAME_VALUE='CITBP'),
 794,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,783)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBC' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBC' and VIEW_NAME_VALUE='CITBP'),
 795,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,784)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBD' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBD' and VIEW_NAME_VALUE='CITBP'),
 796,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,785)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBE' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBE' and VIEW_NAME_VALUE='CITBP'),
 797,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,786)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBF' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBF' and VIEW_NAME_VALUE='CITBP'),
 798,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,787)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBG' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBG' and VIEW_NAME_VALUE='CITBP'),
 799,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,788)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBH' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBH' and VIEW_NAME_VALUE='CITBP'),
 800,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,789)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBI' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBI' and VIEW_NAME_VALUE='CITBP'),
 801,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,790)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBJ' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBJ' and VIEW_NAME_VALUE='CITBP'),
 802,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,791)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBK' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBK' and VIEW_NAME_VALUE='CITBP'),
 803,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,792)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBL' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBL' and VIEW_NAME_VALUE='CITBP'),
 804,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,793)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBM' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBM' and VIEW_NAME_VALUE='CITBP'),
 805,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,794)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBN' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBN' and VIEW_NAME_VALUE='CITBP'),
 806,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,795)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBO' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBO' and VIEW_NAME_VALUE='CITBP'),
 807,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,796)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBP' and VIEW_NAME_VALUE='CITBP'),
 808,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,797)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBQ' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBQ' and VIEW_NAME_VALUE='CITBP'),
 809,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,798)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITBR' and VIEW_NAME_VALUE='CITBP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ReissueofFijiCitizenshipCertificate Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITBR' and VIEW_NAME_VALUE='CITBP'),
 810,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,799)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 811,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,800)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 812,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,801)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 813,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,802)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 814,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,803)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 815,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,804)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 816,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,805)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 817,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,806)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 818,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,807)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 819,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,808)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 820,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,809)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 821,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,810)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 822,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,811)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 823,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,812)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 824,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,813)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 825,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,814)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 826,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,815)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 827,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,816)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 828,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,817)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 829,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,818)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 830,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,819)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 831,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,820)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 832,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,821)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 833,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,822)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'),
 834,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,823)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCB' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCB' and VIEW_NAME_VALUE='CITCP'),
 835,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,824)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCC' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCC' and VIEW_NAME_VALUE='CITCP'),
 836,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,825)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCD' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCD' and VIEW_NAME_VALUE='CITCP'),
 837,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,826)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCE' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCE' and VIEW_NAME_VALUE='CITCP'),
 838,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,827)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCF' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCF' and VIEW_NAME_VALUE='CITCP'),
 839,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,828)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCG' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCG' and VIEW_NAME_VALUE='CITCP'),
 840,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,829)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCH' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCH' and VIEW_NAME_VALUE='CITCP'),
 841,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,830)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCI' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCI' and VIEW_NAME_VALUE='CITCP'),
 842,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,831)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCJ' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCJ' and VIEW_NAME_VALUE='CITCP'),
 843,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,832)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCK' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCK' and VIEW_NAME_VALUE='CITCP'),
 844,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,833)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCL' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCL' and VIEW_NAME_VALUE='CITCP'),
 845,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,834)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCM' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCM' and VIEW_NAME_VALUE='CITCP'),
 846,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,835)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCN' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCN' and VIEW_NAME_VALUE='CITCP'),
 847,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,836)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCO' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCO' and VIEW_NAME_VALUE='CITCP'),
 848,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,837)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'),
 849,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,838)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCQ' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCQ' and VIEW_NAME_VALUE='CITCP'),
 850,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,839)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCR' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCR' and VIEW_NAME_VALUE='CITCP'),
 851,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,840)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 852,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,841)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 853,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,842)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 854,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,843)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 855,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,844)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 856,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,845)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 857,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,846)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 858,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,847)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 859,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,848)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 860,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,849)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 861,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,850)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 862,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,851)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 863,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,852)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 864,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,853)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 865,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,854)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 866,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,855)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 867,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,856)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 868,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,857)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 869,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,858)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 870,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,859)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 871,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,860)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 872,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,861)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 873,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,862)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 874,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,863)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'),
 875,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,864)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCB' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCB' and VIEW_NAME_VALUE='CITCP'),
 876,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,865)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCC' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCC' and VIEW_NAME_VALUE='CITCP'),
 877,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,866)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCD' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCD' and VIEW_NAME_VALUE='CITCP'),
 878,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,867)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCE' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCE' and VIEW_NAME_VALUE='CITCP'),
 879,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,868)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCF' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCF' and VIEW_NAME_VALUE='CITCP'),
 880,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,869)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCG' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCG' and VIEW_NAME_VALUE='CITCP'),
 881,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,870)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCH' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCH' and VIEW_NAME_VALUE='CITCP'),
 882,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,871)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCI' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCI' and VIEW_NAME_VALUE='CITCP'),
 883,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,872)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCJ' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCJ' and VIEW_NAME_VALUE='CITCP'),
 884,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,873)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCK' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCK' and VIEW_NAME_VALUE='CITCP'),
 885,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,874)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCL' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCL' and VIEW_NAME_VALUE='CITCP'),
 886,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,875)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCM' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCM' and VIEW_NAME_VALUE='CITCP'),
 887,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,876)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCN' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCN' and VIEW_NAME_VALUE='CITCP'),
 888,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,877)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCO' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCO' and VIEW_NAME_VALUE='CITCP'),
 889,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,878)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCP' and VIEW_NAME_VALUE='CITCP'),
 890,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,879)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCQ' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCQ' and VIEW_NAME_VALUE='CITCP'),
 891,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,880)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CITCR' and VIEW_NAME_VALUE='CITCP'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='RenunciationofCitizenshipofFiji  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CITCR' and VIEW_NAME_VALUE='CITCP'),
 892,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,881)END
