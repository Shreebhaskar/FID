IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 12,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,1)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 13,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,2)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 14,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,3)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 15,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,4)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPSSC' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPSSC' and VIEW_NAME_VALUE='SPSSC'),
 16,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,5)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPFBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPFBT' and VIEW_NAME_VALUE='SPSSC'),
 17,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,6)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPETE' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPETE' and VIEW_NAME_VALUE='SPSSC'),
 18,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,7)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPOBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPOBT' and VIEW_NAME_VALUE='SPSSC'),
 19,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,8)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPDSC' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPDSC' and VIEW_NAME_VALUE='SPSSC'),
 20,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,9)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPMBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPMBT' and VIEW_NAME_VALUE='SPSSC'),
 21,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,10)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'),
 22,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,11)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'),
 23,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,12)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'),
 24,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,13)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'),
 25,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,14)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'),
 26,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,15)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'),
 27,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,16)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'),
 28,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,17)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'),
 29,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,18)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'),
 30,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,19)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'),
 31,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,20)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'),
 32,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,21)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'),
 33,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,22)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRPBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRPBT' and VIEW_NAME_VALUE='SPSSC'),
 34,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,23)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 35,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,24)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 36,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,25)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 37,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,26)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 38,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,27)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPSSC' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPSSC' and VIEW_NAME_VALUE='SPSSC'),
 39,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,28)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPFBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPFBT' and VIEW_NAME_VALUE='SPSSC'),
 40,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,29)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPETE' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPETE' and VIEW_NAME_VALUE='SPSSC'),
 41,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,30)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPOBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPOBT' and VIEW_NAME_VALUE='SPSSC'),
 42,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,31)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPDSC' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPDSC' and VIEW_NAME_VALUE='SPSSC'),
 43,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,32)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPMBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPMBT' and VIEW_NAME_VALUE='SPSSC'),
 44,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,33)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'),
 45,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,34)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'),
 46,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,35)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'),
 47,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,36)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'),
 48,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,37)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'),
 49,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,38)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'),
 50,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,39)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'),
 51,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,40)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'),
 52,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,41)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'),
 53,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,42)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'),
 54,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,43)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'),
 55,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,44)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'),
 56,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,45)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRPBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRPBT' and VIEW_NAME_VALUE='SPSSC'),
 57,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,46)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 58,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,47)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 59,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,48)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 60,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,49)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 61,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,50)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVVPS' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVVPS' and VIEW_NAME_VALUE='SVVPS'),
 62,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,51)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVFBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVFBT' and VIEW_NAME_VALUE='SVVPS'),
 63,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,52)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVETE' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVETE' and VIEW_NAME_VALUE='SVVPS'),
 64,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,53)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVPBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVPBT' and VIEW_NAME_VALUE='SVVPS'),
 65,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,54)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVOBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVOBT' and VIEW_NAME_VALUE='SVVPS'),
 66,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,55)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVPDS' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVPDS' and VIEW_NAME_VALUE='SVVPS'),
 67,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,56)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVCPD' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVCPD' and VIEW_NAME_VALUE='SVVPS'),
 68,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,57)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVVTN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVVTN' and VIEW_NAME_VALUE='SVVPS'),
 69,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,58)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATN' and VIEW_NAME_VALUE='SVVPS'),
 70,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,59)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVBTN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVBTN' and VIEW_NAME_VALUE='SVVPS'),
 71,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,60)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVCBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVCBT' and VIEW_NAME_VALUE='SVVPS'),
 72,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,61)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 73,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,62)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 74,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,63)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 75,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,64)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 76,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,65)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVVPS' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVVPS' and VIEW_NAME_VALUE='SVVPS'),
 77,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,66)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVFBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVFBT' and VIEW_NAME_VALUE='SVVPS'),
 78,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,67)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVETE' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVETE' and VIEW_NAME_VALUE='SVVPS'),
 79,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,68)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVPBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVPBT' and VIEW_NAME_VALUE='SVVPS'),
 80,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,69)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVOBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVOBT' and VIEW_NAME_VALUE='SVVPS'),
 81,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,70)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVPDS' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVPDS' and VIEW_NAME_VALUE='SVVPS'),
 82,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,71)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVCPD' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVCPD' and VIEW_NAME_VALUE='SVVPS'),
 83,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,72)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVVTN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVVTN' and VIEW_NAME_VALUE='SVVPS'),
 84,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,73)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATN' and VIEW_NAME_VALUE='SVVPS'),
 85,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,74)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVBTN' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVBTN' and VIEW_NAME_VALUE='SVVPS'),
 86,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,75)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SVCBT' and VIEW_NAME_VALUE='SVVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SVCBT' and VIEW_NAME_VALUE='SVVPS'),
 87,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,76)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 88,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,77)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 89,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,78)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 90,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,79)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 91,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,80)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SASSC' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SASSC' and VIEW_NAME_VALUE='SASSC'),
 92,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,81)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAETE' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAETE' and VIEW_NAME_VALUE='SASSC'),
 93,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,82)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAFBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAFBT' and VIEW_NAME_VALUE='SASSC'),
 94,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,83)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAAOB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAAOB' and VIEW_NAME_VALUE='SASSC'),
 95,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,84)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAAPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAAPB' and VIEW_NAME_VALUE='SASSC'),
 96,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,85)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADSC' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADSC' and VIEW_NAME_VALUE='SASSC'),
 97,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,86)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAMPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAMPB' and VIEW_NAME_VALUE='SASSC'),
 98,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,87)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 99,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,88)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'),
 100,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,89)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'),
 101,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,90)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 102,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,91)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'),
 103,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,92)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'),
 104,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,93)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 105,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,94)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'),
 106,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,95)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 107,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,96)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 108,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,97)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'),
 109,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,98)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 110,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,99)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 111,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,100)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 112,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,101)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'),
 113,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,102)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 114,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,103)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPemritDiv' and VIEW_NAME_VALUE='PRTDV'),
 115,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,104)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 116,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,105)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 117,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,106)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='StudyPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 118,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,107)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SASSC' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SASSC' and VIEW_NAME_VALUE='SASSC'),
 119,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,108)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAETE' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAETE' and VIEW_NAME_VALUE='SASSC'),
 120,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,109)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAFBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAFBT' and VIEW_NAME_VALUE='SASSC'),
 121,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,110)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAAOB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAAOB' and VIEW_NAME_VALUE='SASSC'),
 122,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,111)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAAPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAAPB' and VIEW_NAME_VALUE='SASSC'),
 123,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,112)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADSC' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADSC' and VIEW_NAME_VALUE='SASSC'),
 124,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,113)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAMPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAMPB' and VIEW_NAME_VALUE='SASSC'),
 125,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,114)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 126,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,115)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'),
 127,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,116)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'),
 128,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,117)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 129,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,118)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'),
 130,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,119)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'),
 131,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,120)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 132,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,121)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'),
 133,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,122)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 134,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,123)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 135,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,124)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'),
 136,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,125)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 137,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,126)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 138,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,127)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 139,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,128)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'),
 140,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,129)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 141,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,130)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 142,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,131)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 143,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,132)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 144,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,133)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 145,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,134)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPSSC' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPSSC' and VIEW_NAME_VALUE='RPSSC'),
 146,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,135)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPFBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPFBT' and VIEW_NAME_VALUE='RPSSC'),
 147,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,136)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPETE' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPETE' and VIEW_NAME_VALUE='RPSSC'),
 148,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,137)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPOBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPOBT' and VIEW_NAME_VALUE='RPSSC'),
 149,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,138)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPDSC' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPDSC' and VIEW_NAME_VALUE='RPSSC'),
 150,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,139)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPMPB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPMPB' and VIEW_NAME_VALUE='RPSSC'),
 151,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,140)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'),
 152,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,141)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'),
 153,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,142)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'),
 154,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,143)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'),
 155,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,144)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'),
 156,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,145)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'),
 157,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,146)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'),
 158,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,147)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'),
 159,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,148)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'),
 160,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,149)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'),
 161,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,150)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'),
 162,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,151)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRPBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRPBT' and VIEW_NAME_VALUE='RPSSC'),
 163,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,152)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'),
 164,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,153)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 165,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,154)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 166,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,155)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 167,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,156)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 168,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,157)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPSSC' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPSSC' and VIEW_NAME_VALUE='RPSSC'),
 169,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,158)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPFBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPFBT' and VIEW_NAME_VALUE='RPSSC'),
 170,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,159)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPETE' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPETE' and VIEW_NAME_VALUE='RPSSC'),
 171,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,160)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPOBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPOBT' and VIEW_NAME_VALUE='RPSSC'),
 172,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,161)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPDSC' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPDSC' and VIEW_NAME_VALUE='RPSSC'),
 173,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,162)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPMPB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPMPB' and VIEW_NAME_VALUE='RPSSC'),
 174,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,163)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'),
 175,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,164)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'),
 176,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,165)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'),
 177,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,166)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'),
 178,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,167)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'),
 179,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,168)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'),
 180,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,169)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'),
 181,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,170)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'),
 182,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,171)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'),
 183,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,172)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'),
 184,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,173)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'),
 185,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,174)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRPBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRPBT' and VIEW_NAME_VALUE='RPSSC'),
 186,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,175)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'),
 187,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,176)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 188,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,177)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 189,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,178)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 190,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,179)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 191,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,180)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPSS' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPSS' and VIEW_NAME_VALUE='RVPSS'),
 192,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,181)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVFBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVFBT' and VIEW_NAME_VALUE='RVPSS'),
 193,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,182)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVETE' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVETE' and VIEW_NAME_VALUE='RVPSS'),
 194,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,183)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPBT' and VIEW_NAME_VALUE='RVPSS'),
 195,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,184)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVOBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVOBT' and VIEW_NAME_VALUE='RVPSS'),
 196,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,185)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPDB' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPDB' and VIEW_NAME_VALUE='RVPSS'),
 197,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,186)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVCPD' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVCPD' and VIEW_NAME_VALUE='RVPSS'),
 198,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,187)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVVBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVVBT' and VIEW_NAME_VALUE='RVPSS'),
 199,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,188)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVSBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVSBT' and VIEW_NAME_VALUE='RVPSS'),
 200,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,189)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVABT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVABT' and VIEW_NAME_VALUE='RVPSS'),
 201,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,190)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVCBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVCBT' and VIEW_NAME_VALUE='RVPSS'),
 202,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,191)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 203,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,192)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 204,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,193)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 205,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,194)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 206,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,195)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPSS' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPSS' and VIEW_NAME_VALUE='RVPSS'),
 207,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,196)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVFBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVFBT' and VIEW_NAME_VALUE='RVPSS'),
 208,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,197)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVETE' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVETE' and VIEW_NAME_VALUE='RVPSS'),
 209,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,198)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPBT' and VIEW_NAME_VALUE='RVPSS'),
 210,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,199)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVOBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVOBT' and VIEW_NAME_VALUE='RVPSS'),
 211,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,200)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVPDB' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVPDB' and VIEW_NAME_VALUE='RVPSS'),
 212,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,201)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVCPD' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVCPD' and VIEW_NAME_VALUE='RVPSS'),
 213,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,202)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVVBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVVBT' and VIEW_NAME_VALUE='RVPSS'),
 214,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,203)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVSBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVSBT' and VIEW_NAME_VALUE='RVPSS'),
 215,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,204)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVABT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVABT' and VIEW_NAME_VALUE='RVPSS'),
 216,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,205)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit View Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RVCBT' and VIEW_NAME_VALUE='RVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit View Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RVCBT' and VIEW_NAME_VALUE='RVPSS'),
 217,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,206)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 218,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,207)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 219,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,208)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 220,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,209)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 221,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,210)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RASSC' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RASSC' and VIEW_NAME_VALUE='RASSC'),
 222,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,211)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAETE' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAETE' and VIEW_NAME_VALUE='RASSC'),
 223,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,212)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAFBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAFBT' and VIEW_NAME_VALUE='RASSC'),
 224,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,213)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAAOB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAAOB' and VIEW_NAME_VALUE='RASSC'),
 225,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,214)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAAPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAAPB' and VIEW_NAME_VALUE='RASSC'),
 226,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,215)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADSC' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADSC' and VIEW_NAME_VALUE='RASSC'),
 227,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,216)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAMPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAMPB' and VIEW_NAME_VALUE='RASSC'),
 228,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,217)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'),
 229,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,218)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAPSB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAPSB' and VIEW_NAME_VALUE='RASSC'),
 230,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,219)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RASSC'),
 231,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,220)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'),
 232,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,221)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADPB' and VIEW_NAME_VALUE='RASSC'),
 233,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,222)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRB' and VIEW_NAME_VALUE='RASSC'),
 234,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,223)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'),
 235,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,224)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RASSC'),
 236,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,225)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'),
 237,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,226)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'),
 238,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,227)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRCSB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRCSB' and VIEW_NAME_VALUE='RASSC'),
 239,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,228)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'),
 240,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,229)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'),
 241,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,230)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 242,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,231)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 243,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,232)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'),
 244,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,233)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitDiv' and VIEW_NAME_VALUE='PRTDV'),
 245,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,234)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitSearchsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 246,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,235)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitViewsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 247,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,236)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ResidentPermitAppealsubDiv' and VIEW_NAME_VALUE='PRTDV'),
 248,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,237)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RASSC' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RASSC' and VIEW_NAME_VALUE='RASSC'),
 249,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,238)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAETE' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAETE' and VIEW_NAME_VALUE='RASSC'),
 250,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,239)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAFBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAFBT' and VIEW_NAME_VALUE='RASSC'),
 251,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,240)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAAOB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAAOB' and VIEW_NAME_VALUE='RASSC'),
 252,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,241)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAAPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAAPB' and VIEW_NAME_VALUE='RASSC'),
 253,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,242)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADSC' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADSC' and VIEW_NAME_VALUE='RASSC'),
 254,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,243)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAMPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAMPB' and VIEW_NAME_VALUE='RASSC'),
 255,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,244)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'),
 256,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,245)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAPSB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAPSB' and VIEW_NAME_VALUE='RASSC'),
 257,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,246)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RASSC'),
 258,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,247)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'),
 259,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,248)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADPB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADPB' and VIEW_NAME_VALUE='RASSC'),
 260,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,249)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRB' and VIEW_NAME_VALUE='RASSC'),
 261,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,250)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'),
 262,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,251)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RASSC'),
 263,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,252)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'),
 264,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,253)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'),
 265,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,254)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRCSB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRCSB' and VIEW_NAME_VALUE='RASSC'),
 266,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,255)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'),
 267,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,256)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'),
 268,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,257)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 269,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,258)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 270,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,259)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'),
 271,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,260)END

 IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WARIT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WARIT' and VIEW_NAME_VALUE='WPASA'),
 274,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,263)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAVBT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAVBT' and VIEW_NAME_VALUE='WPASA'),
 275,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,264)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'),
 276,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,265)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'),
 277,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,266)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WARIT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WARIT' and VIEW_NAME_VALUE='WPASA'),
 278,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,267)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAVBT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAVBT' and VIEW_NAME_VALUE='WPASA'),
 279,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,268)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'),
 280,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,269)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WAABT' and VIEW_NAME_VALUE='WPASA'),
 281,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,270)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVBWV' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVBWV' and VIEW_NAME_VALUE='WVPSS'),
 282,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,271)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVSBT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVSBT' and VIEW_NAME_VALUE='WVPSS'),
 283,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,272)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVABT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVABT' and VIEW_NAME_VALUE='WVPSS'),
 284,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,273)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVCBT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVCBT' and VIEW_NAME_VALUE='WVPSS'),
 285,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,274)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVBWV' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVBWV' and VIEW_NAME_VALUE='WVPSS'),
 286,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,275)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVSBT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVSBT' and VIEW_NAME_VALUE='WVPSS'),
 287,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,276)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVABT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVABT' and VIEW_NAME_VALUE='WVPSS'),
 288,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,277)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WVCBT' and VIEW_NAME_VALUE='WVPSS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit  View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WVCBT' and VIEW_NAME_VALUE='WVPSS'),
 289,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,278)END


 IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'),
 290,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,279)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPSBT' and VIEW_NAME_VALUE='SPSSC'),
 291,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,280)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SPSSC'),
 292,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,281)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'),
 293,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,282)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDABT' and VIEW_NAME_VALUE='SPSSC'),
 294,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,283)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPHTB' and VIEW_NAME_VALUE='SPSSC'),
 295,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,284)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'),
 296,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,285)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'),
 297,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,286)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'),
 298,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,287)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'),
 299,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,288)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'),
 300,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,289)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'),
 301,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,290)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'),
 302,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,291)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCOS' and VIEW_NAME_VALUE='SPSSC'),
 303,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,292)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'),
 304,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,293)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPATB' and VIEW_NAME_VALUE='SPSSC'),
 305,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,294)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDVBT' and VIEW_NAME_VALUE='SPSSC'),
 306,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,295)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SHTAB' and VIEW_NAME_VALUE='SPSSC'),
 307,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,296)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SPSSC'),
 308,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,297)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SSABT' and VIEW_NAME_VALUE='SPSSC'),
 309,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,298)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPRTB' and VIEW_NAME_VALUE='SPSSC'),
 310,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,299)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Search History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SPBIF' and VIEW_NAME_VALUE='SPSSC'),
 311,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,300)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'),
 312,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,301)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RASBT' and VIEW_NAME_VALUE='RPSSC'),
 313,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,302)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDSBT' and VIEW_NAME_VALUE='RPSSC'),
 314,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,303)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'),
 315,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,304)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDPBT' and VIEW_NAME_VALUE='RPSSC'),
 316,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,305)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDRBT' and VIEW_NAME_VALUE='RPSSC'),
 317,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,306)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'),
 318,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,307)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'),
 319,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,308)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'),
 320,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,309)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'),
 321,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,310)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'),
 322,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,311)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'),
 323,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,312)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'),
 324,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,313)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RCOSB' and VIEW_NAME_VALUE='RPSSC'),
 325,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,314)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'),
 326,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,315)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPATB' and VIEW_NAME_VALUE='RPSSC'),
 327,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,316)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RDVBT' and VIEW_NAME_VALUE='RPSSC'),
 328,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,317)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPHTB' and VIEW_NAME_VALUE='RPSSC'),
 329,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,318)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RATBT' and VIEW_NAME_VALUE='RPSSC'),
 330,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,319)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RSBTN' and VIEW_NAME_VALUE='RPSSC'),
 331,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,320)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RPRBT' and VIEW_NAME_VALUE='RPSSC'),
 332,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,321)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Search History tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RRBIN' and VIEW_NAME_VALUE='RPSSC'),
 333,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,322)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 334,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,323)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAPSB' and VIEW_NAME_VALUE='SASSC'),
 335,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,324)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SDSBT' and VIEW_NAME_VALUE='SASSC'),
 336,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,325)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 337,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,326)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADPB' and VIEW_NAME_VALUE='SASSC'),
 338,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,327)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRB' and VIEW_NAME_VALUE='SASSC'),
 339,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,328)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 340,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,329)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 341,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,330)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 342,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,331)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 343,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,332)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Application Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 344,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,333)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 345,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,334)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 346,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,335)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 347,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,336)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 348,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,337)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SRCSB' and VIEW_NAME_VALUE='SASSC'),
 349,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,338)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 350,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,339)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 351,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,340)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Recommendation Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 352,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,341)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 353,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,342)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 354,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,343)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 355,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,344)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SATBT' and VIEW_NAME_VALUE='SASSC'),
 356,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,345)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 357,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,346)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 358,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,347)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 359,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,348)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 360,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,349)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal History Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 361,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,350)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADAS' and VIEW_NAME_VALUE='SASSC'),
 362,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,351)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADVB' and VIEW_NAME_VALUE='SASSC'),
 363,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,352)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADHT' and VIEW_NAME_VALUE='SASSC'),
 364,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,353)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SADRT' and VIEW_NAME_VALUE='SASSC'),
 365,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,354)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARIT' and VIEW_NAME_VALUE='SASSC'),
 366,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,355)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 367,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,356)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAVBT' and VIEW_NAME_VALUE='SASSC'),
 368,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,357)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SARBT' and VIEW_NAME_VALUE='SASSC'),
 369,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,358)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='StudyPermit Appeal Required Tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='SAIAB' and VIEW_NAME_VALUE='SASSC'),
 370,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,359)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADAS' and VIEW_NAME_VALUE='RASSC'),
 371,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,360)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADVB' and VIEW_NAME_VALUE='RASSC'),
 372,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,361)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADHT' and VIEW_NAME_VALUE='RASSC'),
 373,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,362)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RADRT' and VIEW_NAME_VALUE='RASSC'),
 374,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,363)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAIAB' and VIEW_NAME_VALUE='RASSC'),
 375,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,364)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARIT' and VIEW_NAME_VALUE='RASSC'),
 376,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,365)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 377,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,366)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RAVBT' and VIEW_NAME_VALUE='RASSC'),
 378,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,367)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='ResidentPermit Appeal Required tab  Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='RARBT' and VIEW_NAME_VALUE='RASSC'),
 379,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,368)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IPRIT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IPRIT' and VIEW_NAME_VALUE='IPASS'),
 380,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,369)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IRVBT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IRVBT' and VIEW_NAME_VALUE='IPASS'),
 381,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,370)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IAABT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IAABT' and VIEW_NAME_VALUE='IPASS'),
 382,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,371)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IARBT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IARBT' and VIEW_NAME_VALUE='IPASS'),
 383,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,372)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IPRIT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IPRIT' and VIEW_NAME_VALUE='IPASS'),
 384,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,373)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IRVBT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IRVBT' and VIEW_NAME_VALUE='IPASS'),
 385,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,374)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IAABT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IAABT' and VIEW_NAME_VALUE='IPASS'),
 386,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,375)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IARBT' and VIEW_NAME_VALUE='IPASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IARBT' and VIEW_NAME_VALUE='IPASS'),
 387,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,376)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVBIV' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVBIV' and VIEW_NAME_VALUE='IPVPS'),
 388,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,377)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVSBT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVSBT' and VIEW_NAME_VALUE='IPVPS'),
 389,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,378)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVABT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVABT' and VIEW_NAME_VALUE='IPVPS'),
 390,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,379)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVCBT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVCBT' and VIEW_NAME_VALUE='IPVPS'),
 391,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,380)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVBIV' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVBIV' and VIEW_NAME_VALUE='IPVPS'),
 392,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,381)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVSBT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVSBT' and VIEW_NAME_VALUE='IPVPS'),
 393,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,382)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVABT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVABT' and VIEW_NAME_VALUE='IPVPS'),
 394,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,383)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='IVCBT' and VIEW_NAME_VALUE='IPVPS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='InvestorPermit View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='IVCBT' and VIEW_NAME_VALUE='IPVPS'),
 395,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,384)END
