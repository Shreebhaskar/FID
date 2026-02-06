CREATE OR ALTER PROCEDURE APP_SP_REPORT_OfficerAssignedHistoryReport
@ASSIGNED_TO varchar(50),
@ASSIGNED_DATE_FROM DATETIME,
@ASSIGNED_DATE_TO DATETIME
as 
begin

-- Declaration --

	declare @WORKING_HOURS_PER_DAY_IN_MINS decimal(16,2) = (select LTRIM(DATEDIFF(MINUTE, 0, '08:00')))

-- Take Assigned application and insert into #temp_permit_application --

	drop table if exists #temp_permit_application;
	select PA.* into #temp_permit_application from APP_PERMIT_APPLICATION PA with(nolock)
	where PA.STATUS_VALUE not in ('PENSU', 'PAYIN', 'APCAN')

-- Take the result data for OfficerAssignedHistoryReport and insert into #result --

	drop table if exists #result;
	select PA.PERMIT_APPLICATION_ID, PA.PERMIT_APPLICATION_NO,
	case when(PA.PERMIT_CATEGORY_VALUE = 'WRKPR') then AE.ORGANIZATION_NAME 
	when (PA.PERMIT_CATEGORY_VALUE = 'INVPR') then CONCAT(IU.FIRST_NAME, ' ', IU.LAST_NAME)
	end as EMPLOYER_OR_INDIVIDUAL_NAME, 
	case when(PA.PERMIT_CATEGORY_VALUE = 'WRKPR') then concat(WPAPA.GIVEN_NAMES, ' ', WPAPA.SURNAME) 
	when (PA.PERMIT_CATEGORY_VALUE = 'INVPR') then CONCAT(IPAPA.GIVEN_NAMES, ' ', IPAPA.SURNAME)
	end as APPLICANT_NAME,
	case when(PA.PERMIT_CATEGORY_VALUE = 'WRKPR') then WPAPA.PASSPORT_NUMBER
	when (PA.PERMIT_CATEGORY_VALUE = 'INVPR') then IPAPA.PASSPORT_NUMBER
	end as APPLICANT_PASSPORT_NUMBER,
	dbo.GetConfigDescriptionValues(PA.STATUS_ID, PA.STATUS_VALUE) as APPLICATION_STATUS,
	PA.SUBMITTED_DATE, WFES.STEP_NAME, dbo.GetConfigDescriptionValues(WFES.STEP_STATUS_ID, WFES.STEP_STATUS_VALUE) STEP_STATUS, WFES.STEP_STATUS_VALUE,WFES.ASSIGNED_DATE_TIME,
	WFES.ACTUAL_TAT_IN_MINUTES,
	cast((WFES.ACTUAL_TAT_IN_MINUTES / cast(cast(WFTEP.PROPERTY_VALUE as int) * @WORKING_HOURS_PER_DAY_IN_MINS as decimal(16,2))) * 100 as decimal(16,2)) as COMPLETED_TAT_PERCENTAGE
	into #result 
	from #temp_permit_application PA
	left join APP_WORK_PERMIT_APPLICATION WPA with(nolock) on WPA.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
	left join APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL WPAPA with(nolock) on WPAPA.WORK_PERMIT_APPLICATION_ID = WPA.WORK_PERMIT_APPLICATION_ID
	left join APP_INVESTOR_PERMIT_APPLICATION IPA with(nolock) on IPA.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
	left join APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL IPAPA with(nolock) on IPAPA.INVESTOR_PERMIT_APPLICATION_ID = IPA.INVESTOR_PERMIT_APPLICATION_ID
	left join APP_EMPLOYER AE with(nolock) on AE.EMPLOYER_ID = PA.APPLIED_FOR_EMPLOYER_ID
	left join APP_INDIVIDUAL_USER IU with(nolock) on IU.INDIVIDUAL_USER_ID = PA.APPLIED_BY_SOURCE_ID
	left join itg_workflow WF with(nolock) on WF.WORKFLOW_ID = PA.WORK_FLOW_ID
	left join itg_workflow_element_step WFES with(nolock) on WFES.WORKFLOW_ID = WF.WORKFLOW_ID
	left join itg_workflow_template_element WFTE with(nolock) on WFTE.WORKFLOW_TEMPLATE_ELEMENT_ID = WFES.WORKFLOW_TEMPLATE_ELEMENT_ID
	left join itg_workflow_template_element_properties WFTEP with(nolock) on WFTEP.WORKFLOW_TEMPLATE_ELEMENT_ID = WFTE.WORKFLOW_TEMPLATE_ELEMENT_ID
	where (@ASSIGNED_TO is null OR @ASSIGNED_TO = '' OR WFES.ASSIGNED_TO = @ASSIGNED_TO)
	and (@ASSIGNED_DATE_FROM is null OR WFES.ASSIGNED_DATE_TIME >= @ASSIGNED_DATE_FROM)
	and (@ASSIGNED_DATE_TO is null OR WFES.ASSIGNED_DATE_TIME <= @ASSIGNED_DATE_TO)
	and WFTEP.PROPERTY_NAME_VALUE = 'SLADY'

-- Return the average data from #result and USER_NAME --

	select cast(AVG(ACTUAL_TAT_IN_MINUTES) as decimal(16,2)) as AVG_TAT_IN_MINUTES, dbo.GetUserFullNameByUserLoginId(@ASSIGNED_TO) USER_FULL_NAME
	, cast(AVG(COMPLETED_TAT_PERCENTAGE) as decimal(16,2)) as AVG_COMPLETED_TAT_PERCENTAGE  from #result where STEP_STATUS_VALUE in ('CMPTD')

-- Return the data from the #result -- 

	select * from #result

-- drop created temp tables 

	drop table if exists #temp_permit_application;
	drop table if exists #result;

end