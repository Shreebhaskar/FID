USE [FIJI_IMMI_DB]
GO
/****** Object:  StoredProcedure [dbo].[APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster]    Script Date: 20-09-2024 21:06:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
    create or   ALTER   PROCEDURE [dbo].[APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster]
(
@REFERENCE_TYPE varchar(5),
@PERMIT_TYPE varchar(5),
@APPLICATION_TYPE varchar(5),
@APPLICATION_CATEGORY varchar(5),
@ISQUALIFIED CHAR(1),
@TYPE_OF_INDUSTRY varchar(5) = null,
@STR_DOB varchar(200)= null
)
AS
BEGIN

declare @MASTER_APPPLICATION_TYPE varchar(5)

if(@APPLICATION_TYPE = 'NEW' and @APPLICATION_CATEGORY = 'REGLR')
begin

set @MASTER_APPPLICATION_TYPE = 'NEWRG'

end
else if(@APPLICATION_TYPE = 'NEW' and @APPLICATION_CATEGORY = 'APPEL')
begin

set @MASTER_APPPLICATION_TYPE = 'NEWAP'

end

else if(@APPLICATION_TYPE = 'EXTEN' and @APPLICATION_CATEGORY = 'REGLR')
begin

set @MASTER_APPPLICATION_TYPE = 'EXERG'

end
else if(@APPLICATION_TYPE = 'EXTEN' and @APPLICATION_CATEGORY = 'APPEL')
begin

set @MASTER_APPPLICATION_TYPE = 'EXEAP'

end

if(@APPLICATION_TYPE = 'BALAN' and @APPLICATION_CATEGORY = 'REGLR')
begin

set @MASTER_APPPLICATION_TYPE = 'BALRG'

end

if(@APPLICATION_TYPE = 'BALAN' and @APPLICATION_CATEGORY = 'APPEL')
begin

set @MASTER_APPPLICATION_TYPE = 'BALAP'

end


select distinct pe.PERMIT_MASTER_DOCUMENT_ID,pe.DOCUMENT_TYPE_VALUE,
dbo.GetConfigDescriptionValues(pe.DOCUMENT_TYPE_ID,pe.DOCUMENT_TYPE_VALUE) DOCUMENT_TYPE,
pe.EXPEMPTED_FOR_QUALIFIED_EMPLOYER,pe.IS_MANDATORY into #temp 
from APP_PERMIT_MASTER_DOCUMENT pe with(nolock) where APPLICATION_TYPE_VALUE = @MASTER_APPPLICATION_TYPE
and DOCUMENT_FOR_VALUE = @REFERENCE_TYPE and IS_DEFAULT = 'Y' and PERMIT_MASTER_ID = (select PERMIT_MASTER_ID from APP_PERMIT_MASTER with(nolock)
where PERMIT_TYPE_VALUE = @PERMIT_TYPE) and
( START_DATE <=getdate()) and(END_DATE is null or END_DATE ='' or END_DATE >= getdate())
if (@ISQUALIFIED = 'Y')
begin
	delete from #temp where EXPEMPTED_FOR_QUALIFIED_EMPLOYER = 'Y'
end

select * into #temp2 from APP_PERMIT_MASTER_DOCUMENT pe with(nolock) where APPLICATION_TYPE_VALUE = @MASTER_APPPLICATION_TYPE
and DOCUMENT_FOR_VALUE = @REFERENCE_TYPE and IS_DEFAULT = 'N'  and PERMIT_MASTER_ID = (select PERMIT_MASTER_ID from APP_PERMIT_MASTER with(nolock)
where PERMIT_TYPE_VALUE = @PERMIT_TYPE) and
( START_DATE <=getdate()) and(END_DATE is null or END_DATE ='' or END_DATE >= getdate())

select distinct pe.PERMIT_MASTER_DOCUMENT_ID,pe.DOCUMENT_TYPE_VALUE,
dbo.GetConfigDescriptionValues(pe.DOCUMENT_TYPE_ID,pe.DOCUMENT_TYPE_VALUE) DOCUMENT_TYPE,
pe.EXPEMPTED_FOR_QUALIFIED_EMPLOYER,pe.IS_MANDATORY into #temp3
from APP_PERMIT_MASTER_DOCUMENT_ENTITY en with(nolock) 
join #temp2  pe on pe.PERMIT_MASTER_DOCUMENT_ID = en.PERMIT_MASTER_DOCUMENT_ID
where en.ENTITY_TYPE_VALUE = @TYPE_OF_INDUSTRY and en.ADDD = 'Y' and en.REMOVE = 'N'

select * into #final from #temp
union all
select *  from #temp3


if(@REFERENCE_TYPE = 'DEPEN')
begin
--alter table #final add IS_FOR_MINER char(1) null

declare @Age int  = (select dbo.CalculateAge(@STR_DOB ))

if(@Age is not null and @Age<18 )
begin

select fi.*,cm.IS_FOR_MINER into #Modify from #final fi outer apply(

   select ISNULL(ccv.META_DATA_VALUE,'Y') IS_FOR_MINER from itg_config_meta_data ccv with(nolock)
   where CONFIG_VALUE_SERIAL_ID in (select CONFIG_VALUE_SERIAL_ID from itg_config_value cv with(nolock) 
   where CONFIG_ID = 4011 and CONFIG_CONSTANT = fi.DOCUMENT_TYPE_VALUE) 
   and META_DATA_NAME = 'IS_FOR_MINER') CM

   update #Modify set IS_MANDATORY = 'N' where IS_FOR_MINER = 'N'

   select PERMIT_MASTER_DOCUMENT_ID,DOCUMENT_TYPE_VALUE,DOCUMENT_TYPE,EXPEMPTED_FOR_QUALIFIED_EMPLOYER,IS_MANDATORY from #Modify

   end

   else
begin
select * from #final
end

end
else

begin

select * from #final
end



drop table if exists #temp,#temp2,#temp3,#final,#Modify

END
