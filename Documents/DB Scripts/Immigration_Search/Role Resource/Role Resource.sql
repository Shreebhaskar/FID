IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 937,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,926)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 938,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,927)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 939,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,928)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 940,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,929)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 941,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,930)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 942,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,931)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 943,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,932)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 944,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,933)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 945,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,934)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 946,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,935)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 947,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,936)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 948,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,937)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 949,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,938)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 950,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,939)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 951,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,940)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 952,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,941)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 953,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,942)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 954,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,943)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 955,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,944)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 956,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,945)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 957,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,946)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 958,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,947)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 959,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,948)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 960,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,949)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 961,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,950)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 962,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,951)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 963,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,952)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 964,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,953)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 965,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,954)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 966,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,955)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPT' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPT' and VIEW_NAME_VALUE='IMMPT'),
 967,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,956)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPA' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPA' and VIEW_NAME_VALUE='IMMPT'),
 968,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,957)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPB' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPB' and VIEW_NAME_VALUE='IMMPT'),
 969,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,958)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPC' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPC' and VIEW_NAME_VALUE='IMMPT'),
 970,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,959)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPD' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPD' and VIEW_NAME_VALUE='IMMPT'),
 971,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,960)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPE' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPE' and VIEW_NAME_VALUE='IMMPT'),
 972,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,961)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPF' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPF' and VIEW_NAME_VALUE='IMMPT'),
 973,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,962)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPG' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPG' and VIEW_NAME_VALUE='IMMPT'),
 974,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,963)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPH' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPH' and VIEW_NAME_VALUE='IMMPT'),
 975,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,964)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPI' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPI' and VIEW_NAME_VALUE='IMMPT'),
 976,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,965)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPJ' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPJ' and VIEW_NAME_VALUE='IMMPT'),
 977,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,966)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPK' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPK' and VIEW_NAME_VALUE='IMMPT'),
 978,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,967)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPL' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPL' and VIEW_NAME_VALUE='IMMPT'),
 979,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,968)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPN' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPN' and VIEW_NAME_VALUE='IMMPT'),
 980,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,969)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPM' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPM' and VIEW_NAME_VALUE='IMMPT'),
 981,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,970)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPO' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPO' and VIEW_NAME_VALUE='IMMPT'),
 982,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,971)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPP' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPP' and VIEW_NAME_VALUE='IMMPT'),
 983,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,972)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPQ' and VIEW_NAME_VALUE='IMMPT'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Personal&Travel History Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPQ' and VIEW_NAME_VALUE='IMMPT'),
 984,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,973)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 985,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,974)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 986,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,975)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 987,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,976)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 988,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,977)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 989,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,978)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 990,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,979)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 991,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,980)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 992,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,981)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 993,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,982)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 994,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,983)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 995,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,984)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 996,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,985)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 997,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,986)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 998,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,987)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 999,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,988)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1000,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,989)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1001,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,990)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1002,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,991)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1003,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,992)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1004,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,993)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1005,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,994)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1006,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,995)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1007,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,996)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1008,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,997)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1009,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,998)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1010,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,999)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1011,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1000)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1012,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1001)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1013,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1002)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1014,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1003)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTB' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTB' and VIEW_NAME_VALUE='IMMTB'),
 1015,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1004)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTC' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTC' and VIEW_NAME_VALUE='IMMTB'),
 1016,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1005)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTD' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTD' and VIEW_NAME_VALUE='IMMTB'),
 1017,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1006)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTE' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTE' and VIEW_NAME_VALUE='IMMTB'),
 1018,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1007)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTF' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTF' and VIEW_NAME_VALUE='IMMTB'),
 1019,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1008)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTG' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTG' and VIEW_NAME_VALUE='IMMTB'),
 1020,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1009)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTH' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTH' and VIEW_NAME_VALUE='IMMTB'),
 1021,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1010)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTI' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTI' and VIEW_NAME_VALUE='IMMTB'),
 1022,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1011)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTJ' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTJ' and VIEW_NAME_VALUE='IMMTB'),
 1023,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1012)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTK' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTK' and VIEW_NAME_VALUE='IMMTB'),
 1024,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1013)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTL' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTL' and VIEW_NAME_VALUE='IMMTB'),
 1025,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1014)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTM' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTM' and VIEW_NAME_VALUE='IMMTB'),
 1026,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1015)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTN' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTN' and VIEW_NAME_VALUE='IMMTB'),
 1027,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1016)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTO' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTO' and VIEW_NAME_VALUE='IMMTB'),
 1028,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1017)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTP' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTP' and VIEW_NAME_VALUE='IMMTB'),
 1029,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1018)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTQ' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTQ' and VIEW_NAME_VALUE='IMMTB'),
 1030,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1019)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTR' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTR' and VIEW_NAME_VALUE='IMMTB'),
 1031,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1020)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMTS' and VIEW_NAME_VALUE='IMMTB'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Travel Ban Inquiries  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMTS' and VIEW_NAME_VALUE='IMMTB'),
 1032,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1021)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 1033,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1022)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1034,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1023)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1035,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1024)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1036,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1025)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1037,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1026)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1038,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1027)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1039,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1028)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1040,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1029)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1041,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1030)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1042,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1031)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1043,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1032)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1044,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1033)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1045,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1034)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1046,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1035)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1047,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1036)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1048,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1037)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1049,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1038)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1050,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1039)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1051,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1040)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1052,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1041)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1053,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1042)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1054,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1043)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1055,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1044)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1056,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1045)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1057,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1046)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1058,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1047)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1059,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1048)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1060,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1049)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1061,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1050)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1062,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1051)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPH' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPH' and VIEW_NAME_VALUE='IMMPH'),
 1063,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1052)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSA' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSA' and VIEW_NAME_VALUE='IMMPH'),
 1064,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1053)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSB' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSB' and VIEW_NAME_VALUE='IMMPH'),
 1065,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1054)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSC' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSC' and VIEW_NAME_VALUE='IMMPH'),
 1066,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1055)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSD' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSD' and VIEW_NAME_VALUE='IMMPH'),
 1067,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1056)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSE' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSE' and VIEW_NAME_VALUE='IMMPH'),
 1068,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1057)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSF' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSF' and VIEW_NAME_VALUE='IMMPH'),
 1069,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1058)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSG' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSG' and VIEW_NAME_VALUE='IMMPH'),
 1070,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1059)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSH' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSH' and VIEW_NAME_VALUE='IMMPH'),
 1071,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1060)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSI' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSI' and VIEW_NAME_VALUE='IMMPH'),
 1072,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1061)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSJ' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSJ' and VIEW_NAME_VALUE='IMMPH'),
 1073,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1062)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSK' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSK' and VIEW_NAME_VALUE='IMMPH'),
 1074,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1063)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSL' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSL' and VIEW_NAME_VALUE='IMMPH'),
 1075,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1064)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSN' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSN' and VIEW_NAME_VALUE='IMMPH'),
 1076,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1065)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSM' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSM' and VIEW_NAME_VALUE='IMMPH'),
 1077,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1066)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSO' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSO' and VIEW_NAME_VALUE='IMMPH'),
 1078,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1067)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSP' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSP' and VIEW_NAME_VALUE='IMMPH'),
 1079,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1068)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit History  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMSQ' and VIEW_NAME_VALUE='IMMPH'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit History  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMSQ' and VIEW_NAME_VALUE='IMMPH'),
 1080,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1069)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 1081,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1070)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1082,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1071)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1083,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1072)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1084,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1073)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1085,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1074)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1086,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1075)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1087,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1076)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1088,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1077)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1089,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1078)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1090,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1079)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1091,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1080)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1092,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1081)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1093,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1082)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1094,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1083)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1095,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1084)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1096,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1085)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1097,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1086)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1098,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1087)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1099,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1088)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1100,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1089)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1101,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1090)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1102,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1091)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1103,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1092)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1104,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1093)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1105,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1094)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1106,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1095)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1107,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1096)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1108,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1097)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1109,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1098)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1110,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1099)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPL' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPL' and VIEW_NAME_VALUE='IMMPL'),
 1111,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1100)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQA' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQA' and VIEW_NAME_VALUE='IMMPL'),
 1112,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1101)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQB' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQB' and VIEW_NAME_VALUE='IMMPL'),
 1113,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1102)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQC' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQC' and VIEW_NAME_VALUE='IMMPL'),
 1114,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1103)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQD' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQD' and VIEW_NAME_VALUE='IMMPL'),
 1115,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1104)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQE' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQE' and VIEW_NAME_VALUE='IMMPL'),
 1116,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1105)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQF' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQF' and VIEW_NAME_VALUE='IMMPL'),
 1117,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1106)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQG' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQG' and VIEW_NAME_VALUE='IMMPL'),
 1118,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1107)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQH' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQH' and VIEW_NAME_VALUE='IMMPL'),
 1119,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1108)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQI' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQI' and VIEW_NAME_VALUE='IMMPL'),
 1120,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1109)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQJ' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQJ' and VIEW_NAME_VALUE='IMMPL'),
 1121,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1110)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQK' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQK' and VIEW_NAME_VALUE='IMMPL'),
 1122,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1111)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQL' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQL' and VIEW_NAME_VALUE='IMMPL'),
 1123,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1112)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQN' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQN' and VIEW_NAME_VALUE='IMMPL'),
 1124,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1113)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQM' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQM' and VIEW_NAME_VALUE='IMMPL'),
 1125,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1114)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQO' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQO' and VIEW_NAME_VALUE='IMMPL'),
 1126,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1115)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQP' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQP' and VIEW_NAME_VALUE='IMMPL'),
 1127,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1116)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMQQ' and VIEW_NAME_VALUE='IMMPL'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Permit Letter Amendment  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMQQ' and VIEW_NAME_VALUE='IMMPL'),
 1128,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1117)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 1129,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1118)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1130,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1119)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1131,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1120)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1132,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1121)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1133,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1122)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1134,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1123)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1135,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1124)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1136,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1125)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1137,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1126)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1138,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1127)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1139,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1128)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1140,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1129)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1141,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1130)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1142,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1131)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1143,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1132)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1144,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1133)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1145,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1134)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1146,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1135)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1147,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1136)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1148,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1137)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1149,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1138)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1150,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1139)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1151,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1140)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1152,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1141)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1153,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1142)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1154,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1143)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1155,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1144)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1156,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1145)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1157,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1146)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1158,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1147)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMIO' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMIO' and VIEW_NAME_VALUE='IMMIO'),
 1159,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1148)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRA' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRA' and VIEW_NAME_VALUE='IMMIO'),
 1160,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1149)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRB' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRB' and VIEW_NAME_VALUE='IMMIO'),
 1161,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1150)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRC' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRC' and VIEW_NAME_VALUE='IMMIO'),
 1162,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1151)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRD' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRD' and VIEW_NAME_VALUE='IMMIO'),
 1163,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1152)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRE' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRE' and VIEW_NAME_VALUE='IMMIO'),
 1164,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1153)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRF' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRF' and VIEW_NAME_VALUE='IMMIO'),
 1165,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1154)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRG' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRG' and VIEW_NAME_VALUE='IMMIO'),
 1166,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1155)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRH' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRH' and VIEW_NAME_VALUE='IMMIO'),
 1167,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1156)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRI' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRI' and VIEW_NAME_VALUE='IMMIO'),
 1168,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1157)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRJ' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRJ' and VIEW_NAME_VALUE='IMMIO'),
 1169,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1158)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRK' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRK' and VIEW_NAME_VALUE='IMMIO'),
 1170,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1159)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRL' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRL' and VIEW_NAME_VALUE='IMMIO'),
 1171,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1160)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRN' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRN' and VIEW_NAME_VALUE='IMMIO'),
 1172,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1161)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRM' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRM' and VIEW_NAME_VALUE='IMMIO'),
 1173,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1162)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRO' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRO' and VIEW_NAME_VALUE='IMMIO'),
 1174,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1163)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRP' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRP' and VIEW_NAME_VALUE='IMMIO'),
 1175,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1164)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMRR' and VIEW_NAME_VALUE='IMMIO'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Immigration Search Other  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMRR' and VIEW_NAME_VALUE='IMMIO'),
 1176,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1165)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PRTDV' and VIEW_NAME_VALUE='PRTDV'),
 1177,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1166)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1178,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1167)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1179,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1168)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1180,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1169)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1181,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1170)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1182,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1171)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1183,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1172)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1184,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1173)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1185,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1174)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1186,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1175)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1187,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1176)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1188,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1177)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1189,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1178)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1190,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1179)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1191,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1180)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1192,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1181)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1193,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1182)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1194,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1183)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1195,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1184)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1196,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1185)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1197,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1186)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1198,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1187)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1199,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1188)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1200,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1189)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1201,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1190)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1202,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1191)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1203,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1192)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1204,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1193)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1205,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1206,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1195)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMPD' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMPD' and VIEW_NAME_VALUE='IMMPD'),
 1207,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1196)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYA' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYA' and VIEW_NAME_VALUE='IMMPD'),
 1208,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1197)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYB' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYB' and VIEW_NAME_VALUE='IMMPD'),
 1209,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1198)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYC' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYC' and VIEW_NAME_VALUE='IMMPD'),
 1210,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1199)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYD' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYD' and VIEW_NAME_VALUE='IMMPD'),
 1211,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1200)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYE' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYE' and VIEW_NAME_VALUE='IMMPD'),
 1212,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1201)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYF' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYF' and VIEW_NAME_VALUE='IMMPD'),
 1213,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1202)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYG' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYG' and VIEW_NAME_VALUE='IMMPD'),
 1214,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1203)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYH' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYH' and VIEW_NAME_VALUE='IMMPD'),
 1215,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1204)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYI' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYI' and VIEW_NAME_VALUE='IMMPD'),
 1216,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1205)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYJ' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYJ' and VIEW_NAME_VALUE='IMMPD'),
 1217,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1206)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYK' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYK' and VIEW_NAME_VALUE='IMMPD'),
 1218,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1207)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYL' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYL' and VIEW_NAME_VALUE='IMMPD'),
 1219,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1208)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYN' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYN' and VIEW_NAME_VALUE='IMMPD'),
 1220,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1209)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYM' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYM' and VIEW_NAME_VALUE='IMMPD'),
 1221,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1210)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYO' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYO' and VIEW_NAME_VALUE='IMMPD'),
 1222,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1211)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYP' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYP' and VIEW_NAME_VALUE='IMMPD'),
 1223,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1212)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Passport Details  Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IMMYY' and VIEW_NAME_VALUE='IMMPD'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Passport Details  Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IMMYY' and VIEW_NAME_VALUE='IMMPD'),
 1224,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1213)END
