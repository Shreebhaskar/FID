IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSAS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSAS' and VIEW_NAME_VALUE='WPSAS'),
 532,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,521)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPETE' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPETE' and VIEW_NAME_VALUE='WPSAS'),
 533,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,522)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPFTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPFTB' and VIEW_NAME_VALUE='WPSAS'),
 534,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,523)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPOBT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPOBT' and VIEW_NAME_VALUE='WPSAS'),
 535,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,524)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPPTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPPTB' and VIEW_NAME_VALUE='WPSAS'),
 536,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,525)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSDS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSDS' and VIEW_NAME_VALUE='WPSAS'),
 537,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,526)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPMTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPMTB' and VIEW_NAME_VALUE='WPSAS'),
 538,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,527)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPATA' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPATA' and VIEW_NAME_VALUE='WPSAS'),
 539,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,528)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSTB' and VIEW_NAME_VALUE='WPSAS'),
 540,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,529)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSTB' and VIEW_NAME_VALUE='WPSAS'),
 541,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,530)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSVT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSVT' and VIEW_NAME_VALUE='WPSAS'),
 542,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,531)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSATB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSATB' and VIEW_NAME_VALUE='WPSAS'),
 543,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,532)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSRTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSRTB' and VIEW_NAME_VALUE='WPSAS'),
 544,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,533)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSHTA' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSHTA' and VIEW_NAME_VALUE='WPSAS'),
 545,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,534)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSAAT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSAAT' and VIEW_NAME_VALUE='WPSAS'),
 546,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,535)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSAT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSAT' and VIEW_NAME_VALUE='WPSAS'),
 547,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,536)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSART' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSART' and VIEW_NAME_VALUE='WPSAS'),
 548,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,537)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSRCS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSRCS' and VIEW_NAME_VALUE='WPSAS'),
 549,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,538)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSAS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSAS' and VIEW_NAME_VALUE='WPSAS'),
 550,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,539)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPETE' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPETE' and VIEW_NAME_VALUE='WPSAS'),
 551,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,540)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPFTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPFTB' and VIEW_NAME_VALUE='WPSAS'),
 552,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,541)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPOBT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPOBT' and VIEW_NAME_VALUE='WPSAS'),
 553,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,542)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPPTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPPTB' and VIEW_NAME_VALUE='WPSAS'),
 554,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,543)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSDS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSDS' and VIEW_NAME_VALUE='WPSAS'),
 555,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,544)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPMTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPMTB' and VIEW_NAME_VALUE='WPSAS'),
 556,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,545)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPATA' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPATA' and VIEW_NAME_VALUE='WPSAS'),
 557,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,546)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WPSTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WPSTB' and VIEW_NAME_VALUE='WPSAS'),
 558,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,547)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSTB' and VIEW_NAME_VALUE='WPSAS'),
 559,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,548)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSVT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSVT' and VIEW_NAME_VALUE='WPSAS'),
 560,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,549)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSATB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSATB' and VIEW_NAME_VALUE='WPSAS'),
 561,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,550)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSRTB' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSRTB' and VIEW_NAME_VALUE='WPSAS'),
 562,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,551)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSHTA' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSHTA' and VIEW_NAME_VALUE='WPSAS'),
 563,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,552)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSAAT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSAAT' and VIEW_NAME_VALUE='WPSAS'),
 564,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,553)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSSAT' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSSAT' and VIEW_NAME_VALUE='WPSAS'),
 565,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,554)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSART' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSART' and VIEW_NAME_VALUE='WPSAS'),
 566,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,555)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='WorkPermit Search All Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='WSRCS' and VIEW_NAME_VALUE='WPSAS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='WorkPermit Search All Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='WSRCS' and VIEW_NAME_VALUE='WPSAS'),
 567,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,556)END
