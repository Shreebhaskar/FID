CREATE or ALTER     PROCEDURE [dbo].[APP_SP_LoadAllQuestionBasedOnReferenceTypefromMaster]
(
@PERMIT_TYPE varchar(5),
@APPLICATION_TYPE varchar(5),
@APPLICATION_CATEGORY varchar(5),
@ISQUALIFIED CHAR(1),
@TYPE_OF_INDUSTRY varchar(5) = null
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


select distinct pe.PERMIT_MASTER_QUESTIONS_ID,pe.QUESTIONS,
pe.EXPEMPTED_FOR_QUALIFIED_EMPLOYER,pe.IS_MANDATORY into #temp 
from APP_PERMIT_MASTER_QUESTIONS pe with(nolock) where APPLICATION_TYPE_VALUE = @MASTER_APPPLICATION_TYPE
and IS_DEFAULT = 'Y' and 
( START_DATE <=getdate()) and(END_DATE is null or END_DATE >= getdate())

if (@ISQUALIFIED = 'Y')
begin
	delete from #temp where EXPEMPTED_FOR_QUALIFIED_EMPLOYER = 'Y'
end

select * into #temp2 from APP_PERMIT_MASTER_QUESTIONS pe with(nolock) where APPLICATION_TYPE_VALUE = @MASTER_APPPLICATION_TYPE
and IS_DEFAULT = 'N'  and 
( START_DATE <=getdate()) and(END_DATE is null or END_DATE >= getdate())

select distinct pe.PERMIT_MASTER_QUESTIONS_ID,pe.QUESTIONS,
pe.EXPEMPTED_FOR_QUALIFIED_EMPLOYER,pe.IS_MANDATORY into #temp3
from APP_PERMIT_MASTER_QUESTION_ENTITY en with(nolock) 
join #temp2  pe on pe.PERMIT_MASTER_QUESTIONS_ID = en.PERMIT_MASTER_QUESTION_ID
where en.ENTITY_TYPE_VALUE = @TYPE_OF_INDUSTRY and en.ADDD = 'Y' and en.REMOVE = 'N'

select * from #temp
union all
select * from #temp3

drop table if exists #temp,#temp2,#temp3



END