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
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1178,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1167)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1179,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1168)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1180,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1169)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1181,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1170)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1182,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1171)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1183,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1172)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1184,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1173)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1185,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1174)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1186,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1175)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1187,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1176)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1188,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1177)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1189,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1178)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1190,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1179)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1191,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1180)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1192,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1181)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1193,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1182)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1194,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1183)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1195,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1184)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1196,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1185)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1197,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1186)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1198,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1187)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1199,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1188)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1200,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1189)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1201,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1190)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1202,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1191)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1203,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1192)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1204,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1193)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1205,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1206,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1195)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVPSC' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVPSC' and VIEW_NAME_VALUE='VVPSC'),
 1207,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1196)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVPEE' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVPEE' and VIEW_NAME_VALUE='VVPSC'),
 1208,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1197)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVPFB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVPFB' and VIEW_NAME_VALUE='VVPSC'),
 1209,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1198)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVOPB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVOPB' and VIEW_NAME_VALUE='VVPSC'),
 1210,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1199)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDSC' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDSC' and VIEW_NAME_VALUE='VVPSC'),
 1211,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1200)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDMB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDMB' and VIEW_NAME_VALUE='VVPSC'),
 1212,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1201)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDAT' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDAT' and VIEW_NAME_VALUE='VVPSC'),
 1213,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1202)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVPAS' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVPAS' and VIEW_NAME_VALUE='VVPSC'),
 1214,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1203)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDPS' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDPS' and VIEW_NAME_VALUE='VVPSC'),
 1215,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1204)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDVB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDVB' and VIEW_NAME_VALUE='VVPSC'),
 1216,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1205)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDPB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDPB' and VIEW_NAME_VALUE='VVPSC'),
 1217,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1206)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDRB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDRB' and VIEW_NAME_VALUE='VVPSC'),
 1218,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1207)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVHTT' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVHTT' and VIEW_NAME_VALUE='VVPSC'),
 1219,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1208)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVATO' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVATO' and VIEW_NAME_VALUE='VVPSC'),
 1220,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1209)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVSAB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVSAB' and VIEW_NAME_VALUE='VVPSC'),
 1221,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1210)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVDRT' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVDRT' and VIEW_NAME_VALUE='VVPSC'),
 1222,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1211)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVRSB' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVRSB' and VIEW_NAME_VALUE='VVPSC'),
 1223,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1212)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVBIT' and VIEW_NAME_VALUE='VVPSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVBIT' and VIEW_NAME_VALUE='VVPSC'),
 1224,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1213)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AdminDiv' and VIEW_NAME_VALUE='PRTDV'),
 1178,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1167)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 1179,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1168)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RegistrationRequestProfileDiv' and VIEW_NAME_VALUE='PRTDV'),
 1180,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1169)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WorkPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1181,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1170)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitApplicationListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1182,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1171)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='InvestorPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1183,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1172)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermit Div' and VIEW_NAME_VALUE='PRTDV'),
 1184,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1173)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1185,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1174)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='FinanceDiv' and VIEW_NAME_VALUE='PRTDV'),
 1186,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1175)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReportsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1187,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1176)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UserRequestSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1188,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1177)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 1189,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1178)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidencePermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1190,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1179)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenShipDiv' and VIEW_NAME_VALUE='PRTDV'),
 1191,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1180)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ExemptionDiv' and VIEW_NAME_VALUE='PRTDV'),
 1192,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1181)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='AsylumRefugeeApplicationsDiv' and VIEW_NAME_VALUE='PRTDV'),
 1193,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1182)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationStatusSearchDiv' and VIEW_NAME_VALUE='PRTDV'),
 1194,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1183)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='UPliftOfPIStatusDiv' and VIEW_NAME_VALUE='PRTDV'),
 1195,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1184)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ControversialListDiv' and VIEW_NAME_VALUE='PRTDV'),
 1196,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1185)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='CitizenshipApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1197,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1186)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ReissueofFijiCitizenshipCertificateSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1198,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1187)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RenunciationofCitizenshipofFijiSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1199,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1188)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PIUpliftApplicationSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1200,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1189)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='Personal&TravelHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1201,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1190)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='TravelBanInquiriesSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1202,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1191)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitHistorySearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1203,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1192)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PermitLetterAmendmentSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1204,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1193)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ImmigrationSearchOtherSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1205,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='PassportDetailsSearchSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1206,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1195)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VIVPS' and VIEW_NAME_VALUE='VIVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VIVPS' and VIEW_NAME_VALUE='VIVPS'),
 1207,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1196)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVEE' and VIEW_NAME_VALUE='VIVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVEE' and VIEW_NAME_VALUE='VIVPS'),
 1208,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1197)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVFB' and VIEW_NAME_VALUE='VIVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVFB' and VIEW_NAME_VALUE='VIVPS'),
 1209,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1198)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVOB' and VIEW_NAME_VALUE='VIVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVOB' and VIEW_NAME_VALUE='VIVPS'),
 1210,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1199)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVPB' and VIEW_NAME_VALUE='VIVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVPB' and VIEW_NAME_VALUE='VIVPS'),
 1211,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1200)END


 IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role') and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1205,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1206,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1195)END


 IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 1205,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 1206,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1195)END