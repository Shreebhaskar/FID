CREATE or alter FUNCTION dbo.fn_GetEmployerDocuments (
    @EmployerID INT, 
    @PermitApplicationID INT
)
RETURNS @ResultTable TABLE
(
    DOCUMENT_TYPE_VALUE VARCHAR(50),
    EMPLOYER_DOCUMENT_ID INT
)
AS
BEGIN
    -- Temporary table to hold the transformed document types
    DECLARE @EmpDocumentTemp TABLE
    (
        DOCUMENT_TYPE_VALUE VARCHAR(50),
        EMPLOYER_DOCUMENT_ID INT
    );

    -- Insert transformed document types into @EmpDocumentTemp
    INSERT INTO @EmpDocumentTemp (DOCUMENT_TYPE_VALUE, EMPLOYER_DOCUMENT_ID)
    SELECT 
        CASE 
            WHEN ed.DOCUMENT_TYPE_VALUE = 'BURGN' THEN 'CCOBG'
            WHEN ed.DOCUMENT_TYPE_VALUE = 'FRCSC' THEN 'CCTCC'
            WHEN ed.DOCUMENT_TYPE_VALUE = 'FNPFC' THEN 'CCFCP'
            WHEN ed.DOCUMENT_TYPE_VALUE = 'LTRBF' THEN 'LFRBF'
            WHEN ed.DOCUMENT_TYPE_VALUE = 'COMPR' THEN 'LFRBF'
            WHEN ed.DOCUMENT_TYPE_VALUE = 'COMRG' THEN 'CMPRG'
        END AS DOCUMENT_TYPE_VALUE,
        ed.EMPLOYER_DOCUMENT_ID
    FROM 
        APP_EMPLOYER_DOCUMENTS ed
    WHERE 
        ed.EMPLOYER_ID = @EmployerID;

    -- Get PERMIT_TYPE_VALUE from APP_PERMIT_APPLICATION
    DECLARE @PermitTypeValue VARCHAR(50);
    SELECT @PermitTypeValue = PERMIT_TYPE_VALUE 
    FROM APP_PERMIT_APPLICATION 
    WHERE PERMIT_APPLICATION_ID = @PermitApplicationID;

    -- Get APPLICATION_TYPE_VALUE and APPLICATION_CATEGORY_VALUE from APP_PERMIT_APPLICATION
    DECLARE @ApplicationTypeValue VARCHAR(50);
    DECLARE @ApplicationCategoryValue VARCHAR(50);
    SELECT 
        @ApplicationTypeValue = APPLICATION_TYPE_VALUE,
        @ApplicationCategoryValue = APPLICATION_CATEGORY_VALUE
    FROM 
        APP_PERMIT_APPLICATION 
    WHERE 
        PERMIT_APPLICATION_ID = @PermitApplicationID;

    -- Determine the MasterApplicationType based on APPLICATION_TYPE_VALUE and APPLICATION_CATEGORY_VALUE
    DECLARE @MasterApplicationType VARCHAR(50);
    SELECT @MasterApplicationType = CASE 
        WHEN @ApplicationTypeValue = 'NEW' AND @ApplicationCategoryValue = 'REGLR' THEN 'NEWRG'
        WHEN @ApplicationTypeValue = 'NEW' AND @ApplicationCategoryValue = 'APPEL' THEN 'NEWAP'
        WHEN @ApplicationTypeValue = 'EXTEN' AND @ApplicationCategoryValue = 'REGLR' THEN 'EXERG'
        WHEN @ApplicationTypeValue = 'EXTEN' AND @ApplicationCategoryValue = 'APPEL' THEN 'EXEAP'
    END;

    -- Get PERMIT_MASTER_ID from APP_PERMIT_MASTER
    DECLARE @PermitMasterID INT;
    SELECT @PermitMasterID = PERMIT_MASTER_ID 
    FROM APP_PERMIT_MASTER 
    WHERE PERMIT_TYPE_VALUE = @PermitTypeValue;

    -- Temporary table to hold the permit master documents
    DECLARE @permitMasterDocument TABLE
    (
        DOCUMENT_TYPE_VALUE VARCHAR(50)
    );

    -- Insert permit master documents into @permitMasterDocument
    INSERT INTO @permitMasterDocument (DOCUMENT_TYPE_VALUE)
    SELECT 
        DOCUMENT_TYPE_VALUE
    FROM 
        APP_PERMIT_MASTER_DOCUMENT 
    WHERE 
        DOCUMENT_FOR_VALUE = 'EMPLR' 
        AND PERMIT_MASTER_ID = @PermitMasterID 
        AND APPLICATION_TYPE_VALUE = @MasterApplicationType;

    -- Select the matching documents from @EmpDocumentTemp
    INSERT INTO @ResultTable (DOCUMENT_TYPE_VALUE, EMPLOYER_DOCUMENT_ID)
    SELECT 
        ed.DOCUMENT_TYPE_VALUE,
        ed.EMPLOYER_DOCUMENT_ID
    FROM 
        @EmpDocumentTemp ed
    WHERE 
        ed.DOCUMENT_TYPE_VALUE IN (SELECT DOCUMENT_TYPE_VALUE FROM @permitMasterDocument);

    RETURN;
END;

IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL' 
    AND COLUMN_NAME = 'IS_DOCUMENT_UPLOADED'
)
BEGIN
    ALTER TABLE APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL
    ADD IS_DOCUMENT_UPLOADED CHAR(1);
END;



GO
/***** Object:  StoredProcedure [dbo].[APP_SP_LoadDocumentforContentverseUpload]    Script Date: 29-08-2024 23:20:23 *****/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create or ALTER   proc [dbo].[APP_SP_LoadApplicationDocumentforContentverseUpload] @APPLICATIONID bigint
as 
begin

select AWPADD.* into #DOcs from APP_WORK_PERMIT_APPLICATION AWPA with(nolock) 
LEFT JOIN APP_WORK_PERMIT_APPLICATION_DOCUMENTS AWPAD with(nolock)
ON AWPAD.WORK_PERMIT_APPLICATION_ID=AWPA.WORK_PERMIT_APPLICATION_ID
LEFT JOIN APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL AWPADD with(nolock)
ON AWPADD.WORK_PERMIT_APPLICATION_DOCUMENT_ID=AWPAD.WORK_PERMIT_APPLICATION_DOCUMENT_ID
where  AWPADD.DMS_REF_NO is null or AWPADD.DMS_REF_NO = '' AND AWPA.PERMIT_APPLICATION_ID=@APPLICATIONID

select * from #DOcs

select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in(select DOCUMENT_FILE_ID from #DOcs)
and  DMS_REF_NO is null or DMS_REF_NO = ''

end

IF NOT Exists (select * from ITG_CONFIG_VALUE where CONFIG_ID='1001' AND CONFIG_CONSTANT='PRTAP' )
BEGIN
 INSERT INTO ITG_CONFIG_VALUE (CONFIG_ID,CONFIG_CONSTANT,CONFIG_CONST_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,DELETED_FLAG,UPDATE_SEQ,REFERENCE_ID)
 VALUES('1001','PRTAP','Permit Application','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)
END;


IF NOT Exists (select * from ITG_CONFIG_META_DATA where CONFIG_VALUE_SERIAL_ID=(SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP') AND META_DATA_NAME='DMS_Cabinet_ID' AND META_DATA_VALUE='95')
BEGIN

  INSERT INTO ITG_CONFIG_META_DATA
 (CONFIG_VALUE_SERIAL_ID,META_DATA_NAME,META_DATA_TYPE,META_DATA_VALUE,META_DATA_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,
 DELETED_FLAG ,UPDATE_SEQ,REFERENCE_ID)
 VALUES((SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP'),'DMS_Cabinet_ID','string','95','Null','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)

END;
IF NOT Exists (select * from ITG_CONFIG_META_DATA where CONFIG_VALUE_SERIAL_ID=(SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP') AND META_DATA_NAME='DMS_Drawer_ID' AND META_DATA_VALUE='95')
BEGIN

  INSERT INTO ITG_CONFIG_META_DATA
 (CONFIG_VALUE_SERIAL_ID,META_DATA_NAME,META_DATA_TYPE,META_DATA_VALUE,META_DATA_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,
 DELETED_FLAG ,UPDATE_SEQ,REFERENCE_ID)
 VALUES((SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP'),'DMS_Drawer_ID','string','95','Null','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)

END;
IF NOT Exists (select * from ITG_CONFIG_META_DATA where CONFIG_VALUE_SERIAL_ID=(SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP') AND META_DATA_NAME='DMS_Document_Type' AND META_DATA_VALUE='Permit Application')
BEGIN

  INSERT INTO ITG_CONFIG_META_DATA
 (CONFIG_VALUE_SERIAL_ID,META_DATA_NAME,META_DATA_TYPE,META_DATA_VALUE,META_DATA_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,
 DELETED_FLAG ,UPDATE_SEQ,REFERENCE_ID)
 VALUES((SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP'),'DMS_Document_Type','string','Permit Application','Null','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)

END;

IF NOT Exists (select * from ITG_CONFIG_META_DATA where CONFIG_VALUE_SERIAL_ID=(SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' 
and CONFIG_CONSTANT='PRTAP') AND META_DATA_NAME='ISExistingPermitValidation' AND META_DATA_VALUE='Y')
BEGIN

  INSERT INTO ITG_CONFIG_META_DATA
 (CONFIG_VALUE_SERIAL_ID,META_DATA_NAME,META_DATA_TYPE,META_DATA_VALUE,META_DATA_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,
 DELETED_FLAG ,UPDATE_SEQ,REFERENCE_ID)
 VALUES((SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP'),'ISExistingPermitValidation','string','Y','Null','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)

END;

IF NOT Exists (select * from ITG_CONFIG_META_DATA where CONFIG_VALUE_SERIAL_ID=(SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP') 
AND META_DATA_NAME='IsNewTypeValidation' AND META_DATA_VALUE='Y')
BEGIN

  INSERT INTO ITG_CONFIG_META_DATA
 (CONFIG_VALUE_SERIAL_ID,META_DATA_NAME,META_DATA_TYPE,META_DATA_VALUE,META_DATA_DESCRIPTION,CREATED_BY,CREATED_DATE,MODIFIED_BY,MODIFIED_DATE,
 DELETED_FLAG ,UPDATE_SEQ,REFERENCE_ID)
 VALUES((SELECT CONFIG_VALUE_SERIAL_ID from ITG_CONFIG_VALUE  WHERE CONFIG_ID='1001' and CONFIG_CONSTANT='PRTAP'),'IsNewTypeValidation','string','Y','Null','ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0)

END;

delete from APP_PERMIT_MASTER_FEES_DETAIL where PERMIT_MASTER_FEES_ID 
not in(select PERMIT_MASTER_FEES_ID from APP_PERMIT_MASTER_FEES)
--- New REgistrtaion-----------
update APP_PERMIT_MASTER_FEES
set APPLICATION_TYPE_ID=4022
update APP_PERMIT_MASTER_FEES_DETAIL
set FEES_AMOUNT='164.48'
where PERMIT_MASTER_FEES_ID in(select PERMIT_MASTER_FEES_ID from APP_PERMIT_MASTER_FEES
where APPLICATION_TYPE_VALUE in('NEWRG','EXERG')) and FEES_TYPE_VALUE='ISSFE'

update APP_PERMIT_MASTER_FEES_DETAIL
set FEES_AMOUNT='413.35'
where PERMIT_MASTER_FEES_ID in(select PERMIT_MASTER_FEES_ID from APP_PERMIT_MASTER_FEES
where APPLICATION_TYPE_VALUE in('NEWRG','EXERG')) and FEES_TYPE_VALUE='APLFE'


-----Appeal Process----------

update APP_PERMIT_MASTER_FEES_DETAIL
set FEES_AMOUNT='0.00'
where PERMIT_MASTER_FEES_ID in(select PERMIT_MASTER_FEES_ID from APP_PERMIT_MASTER_FEES
where APPLICATION_TYPE_VALUE in('NEWAP','EXEAP')) and FEES_TYPE_VALUE='ISSFE'

update APP_PERMIT_MASTER_FEES_DETAIL
set FEES_AMOUNT='825.78'
where PERMIT_MASTER_FEES_ID in(select PERMIT_MASTER_FEES_ID from APP_PERMIT_MASTER_FEES
where APPLICATION_TYPE_VALUE in('NEWAP','EXEAP')) and FEES_TYPE_VALUE='APLFE'






GO
/****** Object:  StoredProcedure [dbo].[APP_SP_MoveEmployerDocumentstoPermitApplicationDocuments]    Script Date: 30-08-2024 20:54:03 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER   PROC [dbo].[APP_SP_MoveEmployerDocumentstoPermitApplicationDocuments]
@permit_application_id bigint
as 
begin

begin try

begin tran doc

declare @Employer_id bigint=0,@workPermitApplicationId bigint = 0

select @Employer_id = APPLIED_FOR_EMPLOYER_ID from APP_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @permit_application_id

select @workPermitApplicationId=WORK_PERMIT_APPLICATION_ID from APP_WORK_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID = @permit_application_id

select distinct wdoc.DOCUMENT_TYPE_VALUE,count(WDD.WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID) cnt into #APPDOC
from APP_WORK_PERMIT_APPLICATION_DOCUMENTS WDOC with(nolock) 
left join APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL WDD with(nolock) on WDOC.WORK_PERMIT_APPLICATION_DOCUMENT_ID = WDD.WORK_PERMIT_APPLICATION_DOCUMENT_ID
where WORK_PERMIT_APPLICATION_ID = (@workPermitApplicationId)
and wdoc.DOCUMENT_FOR_VALUE = 'EMPLR' group by wdoc.DOCUMENT_TYPE_VALUE having count(WDD.WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID)>0

if((select count(*) from #APPDOC)>0)
begin
commit TRANSACTION doc
print 'Already Exists'
return 
end

select * into #employer from APP_WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL with(nolock) where WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = (
select WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID from APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL with(nolock) where WORK_PERMIT_APPLICATION_ID = @workPermitApplicationId )

if(@Employer_id>0)

begin

select * into #EmpDocuments from APP_EMPLOYER_DOCUMENTS with(nolock) where EMPLOYER_ID = @Employer_id

create table #doctable (documentId bigint,typevalue varchar(5))

select @workPermitApplicationId WORK_PERMIT_APPLICATION_ID,4010 DOCUMENT_FOR_ID,'EMPLR' DOCUMENT_FOR_VALUE,(select WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID from #employer)
DOCUMENT_FOR_SOURCE_ID,4011 DOCUMENT_TYPE_ID,
case when ed.DOCUMENT_TYPE_VALUE = 'BURGN' then 'CCOBG'
 when ed.DOCUMENT_TYPE_VALUE = 'FRCSC' then 'CCTCC'
 when ed.DOCUMENT_TYPE_VALUE = 'FNPFC' then 'CCFCP'
 when ed.DOCUMENT_TYPE_VALUE = 'LTRBF' then 'LFRBF'
 when ed.DOCUMENT_TYPE_VALUE = 'COMPR' then 'LFRBF'
  when ed.DOCUMENT_TYPE_VALUE = 'COMRG' then 'CMPRG'
end DOCUMENT_TYPE_VALUE, 
'Y' IS_MANDATORY,'Admin' CREATED_BY,getdate() CREATED_DATE,'Admin' MODIFIED_BY,getdate()MODIFIED_DATE,'N' DELETED_FLAG,0 UPDATE_SEQ,0 REFERENCE_ID,0 PERMIT_MASTER_DOCUMENT_ID,
DOCUMENT_FILE_ID
into #insertDocs
from #EmpDocuments ed 

select * into #insertDoc from #insertDocs  where DOCUMENT_TYPE_VALUE in (SELECT DOCUMENT_TYPE_VALUE 
FROM dbo.fn_GetEmployerDocuments(@Employer_id, @permit_application_id))
 
----- insert Document
insert into APP_WORK_PERMIT_APPLICATION_DOCUMENTS (WORK_PERMIT_APPLICATION_ID,
DOCUMENT_FOR_ID,
DOCUMENT_FOR_VALUE,
DOCUMENT_FOR_SOURCE_ID,
DOCUMENT_TYPE_ID,
DOCUMENT_TYPE_VALUE,
IS_MANDATORY,
CREATED_BY,
CREATED_DATE,
MODIFIED_BY,
MODIFIED_DATE,
DELETED_FLAG,
UPDATE_SEQ,
REFERENCE_ID,
PERMIT_MASTER_DOCUMENT_ID)
output  inserted.WORK_PERMIT_APPLICATION_DOCUMENT_ID,inserted.DOCUMENT_TYPE_VALUE into #doctable (documentId,typevalue)
select WORK_PERMIT_APPLICATION_ID,DOCUMENT_FOR_ID,
DOCUMENT_FOR_VALUE,
DOCUMENT_FOR_SOURCE_ID,
DOCUMENT_TYPE_ID,
DOCUMENT_TYPE_VALUE,
IS_MANDATORY,CREATED_BY,
CREATED_DATE,
MODIFIED_BY,
MODIFIED_DATE,
DELETED_FLAG,
UPDATE_SEQ,
REFERENCE_ID,
PERMIT_MASTER_DOCUMENT_ID from #insertDoc where DOCUMENT_TYPE_VALUE is not null

select * from #doctable

select * into #docfile from #insertDoc  where DOCUMENT_TYPE_VALUE is not null

declare @detail_count bigint =0,@initalcount bigint = 0 

set @detail_count=( select  count(*) from #doctable )

while(@initalcount<@detail_count)
begin
-----Loop & insert Documentdetail
select * into #temp from #doctable  order by documentId asc OFFSET @initalcount ROWS FETCH FIRST 1 ROWS ONLY

declare @doctype varchar(5)=(select typevalue from #temp)

create table #DocfileInserted (DocFIleId bigint,DMS_REF_NO nvarchar(50))

select * into #temp1 from #docfile  order by DOCUMENT_FILE_ID asc OFFSET @initalcount ROWS FETCH FIRST 1 ROWS ONLY

insert into APP_DOCUMENT_FILE (REFERENCE_TYPE_ID,
REFERENCE_TYPE_VALUE,
RELATIVE_PATH,
FILE_CONTENT,
DOCUMENT_SIZE,
DOCUMENT_TYPE,
DOCUMENT_FILE_NAME,
CREATED_BY,
CREATED_DATE,
MODIFIED_BY,
MODIFIED_DATE,
DELETED_FLAG,
UPDATE_SEQ,
DMS_REF_NO,
DMS_FOLDER_ID,
SOURCE_ID,
SOURCE_REFERENCE_NO,
SOURCE_REFERENCE_ID)
output inserted.DOCUMENT_FILE_ID,inserted.DMS_REF_NO into #DocfileInserted (DocFIleId,DMS_REF_NO)
select REFERENCE_TYPE_ID,'EMPLR',RELATIVE_PATH,FILE_CONTENT,DOCUMENT_SIZE,DOCUMENT_TYPE,DOCUMENT_FILE_NAME,
'Admin',getdate(),'Admin',getdate(),'N',0,case when do.DMS_REF_NO is null then ed.DMS_REF_NO else do.DMS_REF_NO end,DMS_FOLDER_ID,(select top 1 WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID from #employer)SOURCE_ID,
(select PERMIT_APPLICATION_NO from APP_PERMIT_APPLICATION with(nolock) where PERMIT_APPLICATION_ID=@permit_application_id),@permit_application_id
from APP_DOCUMENT_FILE do with(nolock)
left join APP_EMPLOYER_DOCUMENTS ed with(nolock) on do.DOCUMENT_FILE_ID = ed.DOCUMENT_FILE_ID 
where do.DOCUMENT_FILE_ID in (select DOCUMENT_FILE_ID from #temp1)

select * from #DocfileInserted

insert into APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL(WORK_PERMIT_APPLICATION_DOCUMENT_ID,
DOCUMENT_FILE_ID,
DMS_REF_NO,
DOCUMENT_REF_NO,
EXPIRY_DATE,
DOCUMENT_DATE,
ISSUED_DATE,
OLD_VALUE,
DOCUMENT_STATUS_ID,
DOCUMENT_STATUS_VALUE,
CREATED_BY,
CREATED_DATE,
MODIFIED_BY,
MODIFIED_DATE,
DELETED_FLAG,
UPDATE_SEQ,
REFERENCE_ID,
COMMENTS,
CHANGED_BY)
select (select documentId from #temp),(select top 1 DocFIleId from #DocfileInserted)DOCUMENT_FILE_ID,(select top 1 DMS_REF_NO from #DocfileInserted) DMS_REF_NO,DOCUMENT_REF_NO,(select EXPIRY_DATE from APP_EMPLOYER_DOCUMENTS where document_file_id in (select DOCUMENT_FILE_ID from #temp1)),null,null,null,4025,null,
'Admin',getdate(),'Admin',getdate(),'N',0,0,null,null
from #EmpDocuments where DOCUMENT_TYPE_VALUE = (case when @doctype='CCOBG' then 'BURGN'
 when @doctype = 'CCTCC' then 'FRCSC'
 when @doctype = 'CCFCP' then 'FNPFC'
 when @doctype = 'LFRBF' then 'LTRBF' 
 when @doctype = 'LFRBF' then 'COMPR'
  when @doctype = 'CMPRG' then 'COMRG'
end 
)
order by 1 asc

set @initalcount = @initalcount+1;
drop table if exists #temp,#temp1,#DocfileInserted

end

select * from APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL with(nolock) where WORK_PERMIT_APPLICATION_DOCUMENT_ID  in(select documentId from #doctable)



select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in (select DOCUMENT_FILE_ID from #docfile where DOCUMENT_TYPE_VALUE is not null)

commit tran doc

end

end try

begin catch

declare  @SPERROR varchar(max) = 'Line Number: ' + CAST(ERROR_LINE() as varchar(max)) + ' Error Number: ' + CAST(ERROR_NUMBER() as varchar(max)) 
		+ ' Error Message: ' +  ERROR_MESSAGE() + ' Proc: ' + ERROR_PROCEDURE()
		
		IF @@TRANCOUNT > 0
		BEGIN
		------------------
			ROLLBACK TRANSACTION doc
			print 'error'
		END

end catch

drop table if exists #APPDOC,#doctable,#EmpDocuments,#employer,#temp,#insertDoc,#docfile,#DocfileInserted,#temp1,#insertDocs

end



GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateAgentRefNo]    Script Date: 30-08-2024 20:54:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  ALTER      PROCEDURE [dbo].[APP_SP_GenerateAgentRefNo]    (@CONFIG_ID int,@CONFIG_CONSTANT varchar(5)    ,@METADATANAME varchar(50)  )    AS    BEGIN       Declare @RefNo varchar(20),@prefix varchar(5),@sufix varchar(10)  set @prefix = 'AR'--set @sufix='PCN'                 Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   --SET @RefNo=NULLif @RefNo is NULL     BEGIN      Set @RefNo ='000000001'    END    ELSE        beginDECLARE @length INT;DECLARE @incrementedInt INT;DECLARE @incrementedString NVARCHAR(10);-- Get the length of the original stringSET @length = LEN(@RefNo);-- Convert the string to an integer and increment itSET @incrementedInt = CAST(@RefNo AS INT) + 1;-- Convert the incremented integer back to a string with leading zerosSET @incrementedString = RIGHT(REPLICATE('0', @length) + CAST(@incrementedInt AS NVARCHAR(10)), @length);SET @RefNo =  @incrementedString;  	end   Update  data  set data.META_DATA_VALUE = @RefNo       from ITG_CONFIG_META_DATA data  WITH(NOLOCK)      inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID      where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME      set @RefNo = @prefix+@RefNo  --+@sufix  select @RefNo   END        	
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_GenerateEmployerRefNo]    Script Date: 30-08-2024 20:54:54 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
ALTER         PROCEDURE [dbo].[APP_SP_GenerateEmployerRefNo]    
(@CONFIG_ID int,
@CONFIG_CONSTANT varchar(5)    
,@METADATANAME varchar(50)  
)    
AS    
BEGIN     
  
Declare @RefNo varchar(20),@prefix varchar(5),@sufix varchar(10)  

set @prefix = 'ER'
--set @sufix='PCN'

Select @RefNo = data.META_DATA_VALUE  from ITG_CONFIG_VALUE cv with(nolock)   
left join ITG_CONFIG_META_DATA data with(nolock) on data.CONFIG_VALUE_SERIAL_ID = cv.CONFIG_VALUE_SERIAL_ID    
where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME   
--SET @RefNo=NULL
if @RefNo is NULL    
 BEGIN    
  Set @RefNo ='000000001'   
 END    
ELSE    
    begin
DECLARE @length INT;
DECLARE @incrementedInt INT;
DECLARE @incrementedString NVARCHAR(10);

-- Get the length of the original string
SET @length = LEN(@RefNo);

-- Convert the string to an integer and increment it
SET @incrementedInt = CAST(@RefNo AS INT) + 1;

-- Convert the incremented integer back to a string with leading zeros
SET @incrementedString = RIGHT(REPLICATE('0', @length) + CAST(@incrementedInt AS NVARCHAR(10)), @length);
SET @RefNo =  @incrementedString;  
	end 

  Update data set data.META_DATA_VALUE = @RefNo     
  from ITG_CONFIG_META_DATA data  WITH(NOLOCK)    
  inner join ITG_CONFIG_VALUE cv  WITH(NOLOCK)on cv.CONFIG_VALUE_SERIAL_ID = data.CONFIG_VALUE_SERIAL_ID    
  where cv.CONFIG_ID = @CONFIG_ID and cv.CONFIG_CONSTANT = @CONFIG_CONSTANT and data.META_DATA_NAME = @METADATANAME  
  
  set @RefNo = @prefix+@RefNo
  --+@sufix

  select @RefNo

END   
 

 IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=2019 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 2019, 'Your are not an active user. Please contact your administrator.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END
 

  IF NOT Exists (select * from ITG_MESSAGE where MESSAGE_NO=2521 )
BEGIN
INSERT INTO [dbo].[ITG_MESSAGE]([MESSAGE_NO],[MESSAGE],[MESSAGE_TYPE_ID],[MESSAGE_TYPE_VALUE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID])
VALUES
( 2521, 'Give permit no does not belongs to the given passport number.',3,'ERROR', 'Admin', GETDATE() ,'Admin', GETDATE(),'N', 0 ,0)
END
