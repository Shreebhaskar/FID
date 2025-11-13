using ApplicationConstants;
using ApplicationObjects;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;

namespace InternalApplicationBatch
{
    public class OnHoldApplicationBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofOnHoldApplicationBatch(true);
            InitializeDataForOnHoldApplicationBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (InterAppBatchConstants.OnHoldBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((InterAppBatchConstants.OnHoldBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofOnHoldApplicationBatch();
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                BatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
            }

            return isBatchNeedstoRun;
        }

        private void UpdateMetadataofOnHoldApplicationBatch(bool is_before_condition = false)
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.OnHoldBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    if (!is_before_condition)
                    {
                        entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                        if (lentlastrunningtimeConfigMetaData != null)
                        {
                            lentlastrunningtimeConfigMetaData.MetaDataValue = DateTime.Now.ToString();
                            lBatchServiceLogic.SaveConfigMetaData(lentlastrunningtimeConfigMetaData);
                        }
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.NoConst;
                            lBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
                        }
                    }
                    else
                    {
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                            DateTime date = Convert.ToDateTime(lentlastrunningtimeConfigMetaData.MetaDataValue).Date.AddDays(1).AddMinutes(-1);
                            if (date <= Convert.ToDateTime(("00:00")))
                            {
                                lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.YesConst;
                                lBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                BatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
            }
        }
        private void InitializeDataForOnHoldApplicationBatch()
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.OnHoldBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.onhold_batch_config_const);
                SetValuesForOnHoldApplicationBatch(lentConfigMetaDataList);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SetValuesForOnHoldApplicationBatch(entConfigMetaDataList lentConfigMetaDataList)
        {
            try
            {
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchLastRunningDateTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchNeedsToRun = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchRunningPeriod = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_period_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchRunningTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchRunningTimeInterval = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.OnHoldBatchConfiguration.BatchRunningTimeIntervalType = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_type_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal void ExecuteOnHoldApplicationBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Onhold Application Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch execution started at " + DateTime.Now);
                    List<cdoPermitApplication> lstcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "STATUS_VALUE" }, new string[] { "=" }, new object[] { PermitApplicationConstants.PermitApplication.on_hold_status_value }).OrderBy(x => x.permit_application_id).ToList();
                    if (lstcdoPermitApplication != null && lstcdoPermitApplication.Count > 0)
                    {
                        foreach (cdoPermitApplication lcdoPermitApplication in lstcdoPermitApplication)
                        {
                            cdoPermitApplicationRecommendation lcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(new string[] { "RECOMMENDATION_VALUE", "PERMIT_APPLICATION_ID" }, new string[] { "=", "=" }, new object[] { PermitApplicationConstants.PermitApplication.on_hold_recommendation_value, lcdoPermitApplication.permit_application_id }).OrderByDescending(x => x.permit_application_recommendation_id).FirstOrDefault();
                            if (lcdoPermitApplicationRecommendation != null)
                            {
                                cdoPermitApplicationRecommendationOnhold lcdoPermitApplicationRecommendationOnhold = dlBase.Select<cdoPermitApplicationRecommendationOnhold>( new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" }, new object[] { lcdoPermitApplicationRecommendation.permit_application_recommendation_id, MasterConstants.NoConst }).OrderByDescending(x => x.permit_application_recommendation_onhold_id).FirstOrDefault();
                                if (lcdoPermitApplicationRecommendationOnhold != null && (lcdoPermitApplicationRecommendationOnhold.onhold_response_till_date == null || lcdoPermitApplicationRecommendationOnhold.onhold_response_till_date < DateTime.Today))
                                {
                                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation() { idoBase = lcdoPermitApplicationRecommendation };
                                    blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                                    lblPermitApplicationRecommendation.Open();
                                    lbusPermitApplicationRecommendation.idoBase.is_recommendation_completed = MasterConstants.YesConst;
                                    lblPermitApplicationRecommendation.Save();
                                    busPermitApplication lbusPermitApplication = new busPermitApplication() { idoBase = lcdoPermitApplication };
                                    lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                                    lblPermitApplication.Open();
                                    lbusPermitApplication.idoBase.recommendation_value = lcdoPermitApplicationRecommendation.parent_recommendation_value;
                                    lbusPermitApplication = UpdatePreviousStageValueRecommandationValuestatusValue(lbusPermitApplication);
                                    lblPermitApplication.Save();
                                    lblPermitApplication.ChangeWorkFlowStepStatus(true);
                                }
                            }
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Onhold Application Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                BatchUtility.LogException("Error at ExecuteOnHoldApplicationBatch() : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
            }
        }

        internal void ExecuteApprovedOnConditionApplicationBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Approved On condition Application Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Approved On condition Batch execution started at " + DateTime.Now);
                    //List<cdoPermitApplication> lstcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "STATUS_VALUE" }, new string[] { "=" }, new object[] { PermitApplicationConstants.PermitApplication.approved_on_condition_status_value }).OrderBy(x => x.permit_application_id).ToList();
                    List<string> strings = new List<string>();
                    strings.Add("PSS25020618A");
                    strings.Add("PSS25020098A");
                    //strings.Add("PSS25050235A");
                    //strings.Add("PWLO25050157A");

                    foreach (object var in strings)
                    {
                        List<cdoPermitApplication> lstcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_NO" }, new string[] { "=" }, new object[] { var }).OrderBy(x => x.permit_application_id).ToList();
                        if (lstcdoPermitApplication != null && lstcdoPermitApplication.Count > 0)
                        {
                            foreach (cdoPermitApplication lcdoPermitApplication in lstcdoPermitApplication)
                            {
                                cdoPermitApplicationRecommendation lcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(new string[] { "RECOMMENDATION_VALUE", "PERMIT_APPLICATION_ID" }, new string[] { "=", "=" }, new object[] { PermitApplicationConstants.PermitApplication.approved_on_condition_status_value, lcdoPermitApplication.permit_application_id }).OrderByDescending(x => x.permit_application_recommendation_id).FirstOrDefault();
                                if (lcdoPermitApplicationRecommendation != null)
                                {
                                    cdoPermitApplicationRecommendationConditionalApprove lcdoPermitApplicationRecommendationConditionalApprove = dlBase.Select<cdoPermitApplicationRecommendationConditionalApprove>(new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" }, new object[] { lcdoPermitApplicationRecommendation.permit_application_recommendation_id, MasterConstants.NoConst }).OrderByDescending(x => x.permit_application_recommendation_conditional_approve_id).FirstOrDefault();


                                    if (lcdoPermitApplicationRecommendationConditionalApprove != null && lcdoPermitApplicationRecommendationConditionalApprove.response_date == null && lcdoPermitApplicationRecommendationConditionalApprove.conditional_approved_till_date < DateTime.Today)
                                    {
                                        busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation() { idoBase = lcdoPermitApplicationRecommendation };
                                        blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                                        lblPermitApplicationRecommendation.Open();
                                        lbusPermitApplicationRecommendation.idoBase.is_recommendation_completed = MasterConstants.YesConst;
                                        lblPermitApplicationRecommendation.Save();
                                        busPermitApplication lbusPermitApplication = new busPermitApplication() { idoBase = lcdoPermitApplication };
                                        lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                                        lblPermitApplication.Open();
                                        lbusPermitApplication.idoBase.recommendation_value = lcdoPermitApplicationRecommendation.parent_recommendation_value;
                                        lbusPermitApplication = UpdatePreviousStageValueRecommandationValuestatusValue(lbusPermitApplication);
                                        lblPermitApplication.Save();
                                        lblPermitApplication.ChangeWorkFlowStepStatus(true);
                                    }
                                }
                            }
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.OnHoldBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Onhold Application Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Onhold Application Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                BatchUtility.LogException("Error at ExecuteOnHoldApplicationBatch() : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
            }
        }

        private busPermitApplication UpdatePreviousStageValueRecommandationValuestatusValue(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.manager_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.manager_review_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.director_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.director_review_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_ps_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.ps_approval_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.ps_approval_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.compliance_check_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.compliance_check_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.inspection_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.Inspection_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.secondary_assessment_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.secondary_assessment_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.senior_officer_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.senior_officer_review_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.senior_officer_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.senior_officer_review_in_progress_status_value;
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                BatchUtility.LogException("Error at UpdatePreviousStageValueRecommandationValuestatusValue() : " + e, InterAppBatchConstants.Common.BatchName.OnHoldBatchName);
            }
            return abusPermitApplication;
        }
    }
}
