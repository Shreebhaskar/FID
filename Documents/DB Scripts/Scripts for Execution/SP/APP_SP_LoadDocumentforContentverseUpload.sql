create or alter proc APP_SP_LoadDocumentforContentverseUpload @REFERENCETYPE varchar(5),@REFERENCE_ID bigint
as 
begin


if(@REFERENCETYPE = 'EMPRG')
begin


select * into #DOcs from APP_EMPLOYER_REGISTRATION_DOCUMENT with(nolock) where EMPLOYER_REGISTRATION_ID = @REFERENCE_ID
and DMS_REF_NO is null or DMS_REF_NO = ''

select * from #DOcs

select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in(select DOCUMENT_FILE_ID from #DOcs)
and  DMS_REF_NO is null or DMS_REF_NO = ''

end

else if(@REFERENCETYPE = 'AGREG')
begin


select * into #DOcs1 from APP_AGENT_REGISTRATION_DOCUMENT with(nolock) where AGENT_REGISTRATION_ID = @REFERENCE_ID
and DMS_REF_NO is null or DMS_REF_NO = ''

select * from #DOcs1

select * from APP_DOCUMENT_FILE with(nolock) where DOCUMENT_FILE_ID in(select DOCUMENT_FILE_ID from #DOcs1)
and  DMS_REF_NO is null or DMS_REF_NO = ''

end




--select * into #Documents from APP_DOCUMENT_FILE with(nolock) where (DMS_REF_NO is null or DMS_REF_NO = '') and SOURCE_ID >0

-----0 Doc

--select * from #Documents
------ 1 EMployer Reg doc

--select epdc.* into #EMPDOC from APP_EMPLOYER_REGISTRATION_DOCUMENT EPDC with(nolock)
--join #Documents ds on ds.DOCUMENT_FILE_ID = EPDC.DOCUMENT_FILE_ID 
--and ds.REFERENCE_TYPE_VALUE = 'EMPRG' 

--select * from #EMPDOC


------- 2 EMployer Reg

--select * from APP_EMPLOYER_REGISTRATION emp with(nolock) 
--where EMPLOYER_REGISTRATION_ID in (select EMPLOYER_REGISTRATION_ID from #EMPDOC)

------ 3 Agent Reg doc

--select epdc.* into #AGDOC from APP_AGENT_REGISTRATION_DOCUMENT EPDC with(nolock)
--join #Documents ds on ds.DOCUMENT_FILE_ID = EPDC.DOCUMENT_FILE_ID 
--and ds.REFERENCE_TYPE_VALUE = 'AGREG'

--select * from #AGDOC

------ 4 Agent reg

--select * from APP_AGENT_REGISTRATION emp with(nolock) 
--where AGENT_REGISTRATION_ID in (select AGENT_REGISTRATION_ID from #AGDOC)

--drop table if exists #AGDOC,#Documents,#EMPDOC

end