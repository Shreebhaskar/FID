IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEDS' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEDS' and VIEW_NAME_VALUE='VVEDS'),
 396,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,385)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEET' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEET' and VIEW_NAME_VALUE='VVEDS'),
 397,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,386)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VSEFB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VSEFB' and VIEW_NAME_VALUE='VVEDS'),
 398,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,387)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VSEOB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VSEOB' and VIEW_NAME_VALUE='VVEDS'),
 399,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,388)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDSS' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDSS' and VIEW_NAME_VALUE='VVEDS'),
 400,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,389)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEMPB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEMPB' and VIEW_NAME_VALUE='VVEDS'),
 401,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,390)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'),
 402,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,391)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEPSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEPSB' and VIEW_NAME_VALUE='VVEDS'),
 403,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,392)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDSB' and VIEW_NAME_VALUE='VVEDS'),
 404,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,393)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDVB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDVB' and VIEW_NAME_VALUE='VVEDS'),
 405,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,394)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDPB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDPB' and VIEW_NAME_VALUE='VVEDS'),
 406,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,395)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDRB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDRB' and VIEW_NAME_VALUE='VVEDS'),
 407,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,396)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEHSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEHSB' and VIEW_NAME_VALUE='VVEDS'),
 408,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,397)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'),
 409,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,398)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VESAB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VESAB' and VIEW_NAME_VALUE='VVEDS'),
 410,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,399)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'),
 411,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,400)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'),
 412,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,401)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEBIT' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEBIT' and VIEW_NAME_VALUE='VVEDS'),
 413,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,402)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEPBE' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEPBE' and VIEW_NAME_VALUE='VVEDS'),
 414,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,403)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEDS' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEDS' and VIEW_NAME_VALUE='VVEDS'),
 415,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,404)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEET' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEET' and VIEW_NAME_VALUE='VVEDS'),
 416,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,405)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VSEFB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VSEFB' and VIEW_NAME_VALUE='VVEDS'),
 417,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,406)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VSEOB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VSEOB' and VIEW_NAME_VALUE='VVEDS'),
 418,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,407)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDSS' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDSS' and VIEW_NAME_VALUE='VVEDS'),
 419,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,408)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEMPB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEMPB' and VIEW_NAME_VALUE='VVEDS'),
 420,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,409)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'),
 421,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,410)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEPSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEPSB' and VIEW_NAME_VALUE='VVEDS'),
 422,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,411)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDSB' and VIEW_NAME_VALUE='VVEDS'),
 423,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,412)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDVB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDVB' and VIEW_NAME_VALUE='VVEDS'),
 424,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,413)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDPB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDPB' and VIEW_NAME_VALUE='VVEDS'),
 425,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,414)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEDRB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEDRB' and VIEW_NAME_VALUE='VVEDS'),
 426,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,415)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEHSB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEHSB' and VIEW_NAME_VALUE='VVEDS'),
 427,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,416)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEATB' and VIEW_NAME_VALUE='VVEDS'),
 428,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,417)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VESAB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VESAB' and VIEW_NAME_VALUE='VVEDS'),
 429,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,418)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'),
 430,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,419)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VERTB' and VIEW_NAME_VALUE='VVEDS'),
 431,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,420)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEBIT' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEBIT' and VIEW_NAME_VALUE='VVEDS'),
 432,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,421)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEPBE' and VIEW_NAME_VALUE='VVEDS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEPBE' and VIEW_NAME_VALUE='VVEDS'),
 433,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,422)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVES' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVES' and VIEW_NAME_VALUE='VVVES'),
 434,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,423)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVETE' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVETE' and VIEW_NAME_VALUE='VVVES'),
 435,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,424)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEFB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEFB' and VIEW_NAME_VALUE='VVVES'),
 436,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,425)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEOB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEOB' and VIEW_NAME_VALUE='VVVES'),
 437,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,426)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEPB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEPB' and VIEW_NAME_VALUE='VVVES'),
 438,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,427)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VPDSC' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VPDSC' and VIEW_NAME_VALUE='VVVES'),
 439,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,428)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VCVPD' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VCVPD' and VIEW_NAME_VALUE='VVVES'),
 440,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,429)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVBT' and VIEW_NAME_VALUE='VVVES'),
 441,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,430)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVSBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVSBT' and VIEW_NAME_VALUE='VVVES'),
 442,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,431)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVABT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVABT' and VIEW_NAME_VALUE='VVVES'),
 443,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,432)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVCBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVCBT' and VIEW_NAME_VALUE='VVVES'),
 444,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,433)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEASS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEASS' and VIEW_NAME_VALUE='VEASS'),
 445,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,434)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEETE' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEETE' and VIEW_NAME_VALUE='VEASS'),
 446,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,435)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEFB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEFB' and VIEW_NAME_VALUE='VEASS'),
 447,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,436)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEOB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEOB' and VIEW_NAME_VALUE='VEASS'),
 448,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,437)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEPB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEPB' and VIEW_NAME_VALUE='VEASS'),
 449,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,438)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEADS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEADS' and VIEW_NAME_VALUE='VEASS'),
 450,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,439)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAMBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAMBT' and VIEW_NAME_VALUE='VEASS'),
 451,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,440)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADSC' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADSC' and VIEW_NAME_VALUE='VEASS'),
 452,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,441)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAPSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAPSB' and VIEW_NAME_VALUE='VEASS'),
 453,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,442)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADSB' and VIEW_NAME_VALUE='VEASS'),
 454,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,443)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADVB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADVB' and VIEW_NAME_VALUE='VEASS'),
 455,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,444)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADBS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADBS' and VIEW_NAME_VALUE='VEASS'),
 456,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,445)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBT' and VIEW_NAME_VALUE='VEASS'),
 457,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,446)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAHTB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAHTB' and VIEW_NAME_VALUE='VEASS'),
 458,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,447)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAATB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAATB' and VIEW_NAME_VALUE='VEASS'),
 459,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,448)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VASAB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VASAB' and VIEW_NAME_VALUE='VEASS'),
 460,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,449)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADRB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADRB' and VIEW_NAME_VALUE='VEASS'),
 461,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,450)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VACSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VACSB' and VIEW_NAME_VALUE='VEASS'),
 462,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,451)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VABIT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VABIT' and VIEW_NAME_VALUE='VEASS'),
 463,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,452)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARIT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARIT' and VIEW_NAME_VALUE='VEASS'),
 464,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,453)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAVBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAVBT' and VIEW_NAME_VALUE='VEASS'),
 465,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,454)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBA' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBA' and VIEW_NAME_VALUE='VEASS'),
 466,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,455)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBR' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBR' and VIEW_NAME_VALUE='VEASS'),
 467,'0','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,456)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVES' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVES' and VIEW_NAME_VALUE='VVVES'),
 468,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,457)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVETE' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVETE' and VIEW_NAME_VALUE='VVVES'),
 469,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,458)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEFB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEFB' and VIEW_NAME_VALUE='VVVES'),
 470,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,459)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEOB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEOB' and VIEW_NAME_VALUE='VVVES'),
 471,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,460)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVEPB' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVEPB' and VIEW_NAME_VALUE='VVVES'),
 472,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,461)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VPDSC' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VPDSC' and VIEW_NAME_VALUE='VVVES'),
 473,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,462)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VCVPD' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VCVPD' and VIEW_NAME_VALUE='VVVES'),
 474,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,463)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVVBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVVBT' and VIEW_NAME_VALUE='VVVES'),
 475,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,464)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVSBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVSBT' and VIEW_NAME_VALUE='VVVES'),
 476,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,465)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVABT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVABT' and VIEW_NAME_VALUE='VVVES'),
 477,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,466)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VVCBT' and VIEW_NAME_VALUE='VVVES'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VVCBT' and VIEW_NAME_VALUE='VVVES'),
 478,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,467)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEASS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEASS' and VIEW_NAME_VALUE='VEASS'),
 479,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,468)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEETE' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEETE' and VIEW_NAME_VALUE='VEASS'),
 480,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,469)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEFB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEFB' and VIEW_NAME_VALUE='VEASS'),
 481,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,470)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEOB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEOB' and VIEW_NAME_VALUE='VEASS'),
 482,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,471)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAEPB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAEPB' and VIEW_NAME_VALUE='VEASS'),
 483,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,472)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VEADS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VEADS' and VIEW_NAME_VALUE='VEASS'),
 484,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,473)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAMBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAMBT' and VIEW_NAME_VALUE='VEASS'),
 485,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,474)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADSC' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADSC' and VIEW_NAME_VALUE='VEASS'),
 486,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,475)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAPSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAPSB' and VIEW_NAME_VALUE='VEASS'),
 487,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,476)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADSB' and VIEW_NAME_VALUE='VEASS'),
 488,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,477)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADVB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADVB' and VIEW_NAME_VALUE='VEASS'),
 489,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,478)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADBS' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADBS' and VIEW_NAME_VALUE='VEASS'),
 490,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,479)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBT' and VIEW_NAME_VALUE='VEASS'),
 491,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,480)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAHTB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAHTB' and VIEW_NAME_VALUE='VEASS'),
 492,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,481)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAATB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAATB' and VIEW_NAME_VALUE='VEASS'),
 493,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,482)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VASAB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VASAB' and VIEW_NAME_VALUE='VEASS'),
 494,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,483)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VADRB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VADRB' and VIEW_NAME_VALUE='VEASS'),
 495,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,484)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VACSB' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VACSB' and VIEW_NAME_VALUE='VEASS'),
 496,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,485)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VABIT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VABIT' and VIEW_NAME_VALUE='VEASS'),
 497,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,486)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARIT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARIT' and VIEW_NAME_VALUE='VEASS'),
 498,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,487)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VAVBT' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VAVBT' and VIEW_NAME_VALUE='VEASS'),
 499,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,488)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBA' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBA' and VIEW_NAME_VALUE='VEASS'),
 500,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,489)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VARBR' and VIEW_NAME_VALUE='VEASS'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VARBR' and VIEW_NAME_VALUE='VEASS'),
 501,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,490)END


IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 502,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,491)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 503,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,492)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 504,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,493)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 505,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,494)END

IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 506,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,495)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 507,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,496)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 508,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,497)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 509,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,498)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 510,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,499)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Search Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 511,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,500)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 512,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,501)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 513,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,502)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 514,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,503)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 515,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,504)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 516,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,505)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 517,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,506)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 518,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,507)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 519,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,508)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 520,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,509)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension View Permit Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 521,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,510)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 522,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,511)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 523,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,512)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 524,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,513)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 525,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,514)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal View Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 526,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,515)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='MyTaskDiv' and VIEW_NAME_VALUE='PRTDV'),
 527,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,516)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 528,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,517)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='ViewVisitorsVisaPermitExtensionSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 529,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,518)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsVsaExtensionAppealSubDiv' and VIEW_NAME_VALUE='PRTDV'),
 530,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,519)END
IF NOT Exists(SELECT  role_id,RESOURCE_ID FROM itg_role_resource WHERE role_id = 
(Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role' ) and  RESOURCE_ID=(select resource_id from itg_resource where 
RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'))
BEGIN 
 INSERT INTO itg_role_resource
 (ROLE_ID,RESOURCE_ID,PERMISSION_ID,PERMISSION_VALUE,
CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES( (Select role_id from itg_role where role_name='Visitors Visa Extension Appeal Edit Role'),
 (select resource_id from itg_resource where RESOURCE_NAME='VisitorsPermitExtensionDiv' and VIEW_NAME_VALUE='PRTDV'),
 531,'1','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,520)END
