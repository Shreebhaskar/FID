using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendation : blBase
    {
        public blPermitApplicationRecommendation(busPermitApplicationRecommendation abusPermitApplicationRecommendation) : base(abusPermitApplicationRecommendation)
        {
            ibusPermitApplicationRecommendation = abusPermitApplicationRecommendation;
            iDLBase = new dlBase(abusPermitApplicationRecommendation.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendation ibusPermitApplicationRecommendation { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public busPermitApplication SaveCustomerResponse()
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ibusPermitApplicationRecommendation.idoBase.is_recommendation_completed = MasterConstants.YesConst;

                Save();
                if (ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id > 0)
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation != null
                    && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null
                    && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0)
                        {
                            foreach (var item in ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold)
                            {
                                item.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                                item.idoBase.is_responded = MasterConstants.YesConst;
                                item.idoBase.response_date = DateTime.Now;

                                blPermitApplicationRecommendationOnhold lblPermitApplicationRecommendationOnhold = new blPermitApplicationRecommendationOnhold(item);
                                lblPermitApplicationRecommendationOnhold.SavePermitApplicationRecommendationOnhold();

                                item.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_onhold_id = item.idoBase.permit_application_recommendation_onhold_id;
                                blPermitApplicationRecommendationCustomerResponse lblPermitApplicationRecommendationCustomerResponse = new blPermitApplicationRecommendationCustomerResponse(item.ibusPermitApplicationRecommendationCustomerResponse);
                                lblPermitApplicationRecommendationCustomerResponse.SaveCustomerResponse();
                            }
                        }
                    }                 

                    if (ibusPermitApplicationRecommendation.idoBase.permit_application_id > 0)
                    {
                        lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationRecommendation.idoBase.permit_application_id;
                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                        lblPermitApplication.LoadPermitApplicationforPreview();
                        lbusPermitApplication.idoBase.recommendation_value = ibusPermitApplicationRecommendation.idoBase.parent_recommendation_value;
                        UpdatePreviousStageValueRecommandationValuestatusValue(lbusPermitApplication);
                        lblPermitApplication.Save();
                        lblPermitApplication.ChangeWorkFlowStepStatus();
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplication;
        }

        public busPermitApplication SaveCustomerResponseForConditionalApproval()
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ibusPermitApplicationRecommendation.idoBase.is_recommendation_completed = MasterConstants.YesConst;

                Save();
                if (ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id > 0)
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation != null
                    && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null
                    && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0)
                        {
                            foreach (var item in ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove)
                            {
                                item.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                                item.idoBase.is_responded = MasterConstants.YesConst;
                                item.idoBase.response_date = DateTime.Now;

                                blPermitApplicationRecommendationConditionalApprove lblPermitApplicationRecommendationConditionalApprove = new blPermitApplicationRecommendationConditionalApprove(item);
                                lblPermitApplicationRecommendationConditionalApprove.SavePermitApplicationRecommendationConditionalApprove();

                                item.ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_conditional_approve_id = item.idoBase.permit_application_recommendation_conditional_approve_id;
                                blPermitApplicationRecommendationCustomerResponse lblPermitApplicationRecommendationCustomerResponse = new blPermitApplicationRecommendationCustomerResponse(item.ibusPermitApplicationRecommendationCustomerResponse);
                                lblPermitApplicationRecommendationCustomerResponse.SaveCustomerResponse();
                            }
                        }
                    }                   
                    if (ibusPermitApplicationRecommendation.idoBase.permit_application_id > 0)
                    {
                        lbusPermitApplication.idoBase.permit_application_id = ibusPermitApplicationRecommendation.idoBase.permit_application_id;
                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                        lblPermitApplication.LoadPermitApplicationforPreview();
                        lbusPermitApplication.idoBase.recommendation_value = ibusPermitApplicationRecommendation.idoBase.parent_recommendation_value;
                        UpdatePreviousStageValueRecommandationValuestatusValue(lbusPermitApplication);
                        lblPermitApplication.Save();
                        lblPermitApplication.ChangeWorkFlowStepStatusForApprovedonCondition();
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplication;
        }

        private static void UpdatePreviousStageValueRecommandationValuestatusValue(busPermitApplication abusPermitApplication)
        {
            try
            {
                if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.manager_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.manager_review_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.director_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.director_review_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_ps_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.ps_approval_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.ps_approval_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.compliance_check_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.compliance_check_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.inspection_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.Inspection_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.secondary_assessment_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.secondary_assessment_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.senior_officer_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.senior_officer_review_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }
                else if (abusPermitApplication.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                {
                    abusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.minister_review_stage_value;
                    abusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_minister_review_action_value;
                    abusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.minister_review_in_progress_status_value;

                    //External Status
                    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_in_progress_status_value;
                }

                //if(!string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.external_previous_status_value) && abusPermitApplication.idoBase.external_previous_status_value == PermitApplicationConstants.PermitApplication.ExternalApplication.approved_on_condition_status_value)
                //{
                //    abusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.approved_on_condition_status_value;
                //}

            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        public void ViewCustomerResponses()
        {
            try
            {
                List<busPermitApplicationRecommendationOnhold> ilstbusPermitApplicationRecommendationOnhold = dlBase.Select<busPermitApplicationRecommendationOnhold>(
                          new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID", "IS_RESPONDED" }, new string[] { "=", "=" },
                          new object[] { ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, MasterConstants.YesConst }).ToList();

                if (ilstbusPermitApplicationRecommendationOnhold != null && ilstbusPermitApplicationRecommendationOnhold.Count > 0)
                {

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CreateNewPermitApplicationRecommendation(entPassingParam aentPassingParam)
        {
            try
            {
                ibusPermitApplicationRecommendation.iDDLStatus = LoadDDLStatusBasedOnCurrentStatus(aentPassingParam);
                ibusPermitApplicationRecommendation.idoBase.entered_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                ibusPermitApplicationRecommendation.idoBase.entered_date = DateTime.Now.Date;
                ibusPermitApplicationRecommendation.idoBase.entered_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplicationRecommendation.idoBase.entered_by);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<entDDLClass> LoadDDLStatusBasedOnCurrentStatus(entPassingParam aentPassingParam)
        {
            try
            {
                List<entDDLClass> ilistDDLClass = new List<entDDLClass>();
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.permit_application_recommondation_id);
                if (lentconfigValueList.IlistConfigValue.Count > 0 && lentconfigValueList != null)
                {
                    foreach (var obj in lentconfigValueList.IlistConfigValue)
                    {
                        entDDLClass lDDLClass = new entDDLClass();
                        lDDLClass.Id = obj.ConfigId;
                        lDDLClass.Constant = obj.ConfigConstant;
                        lDDLClass.Description = obj.ConfigConstDescription;
                        ilistDDLClass.Add(lDDLClass);
                    }

                    if (ilistDDLClass != null && ilistDDLClass.Count > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(aentPassingParam.StrData1) && aentPassingParam.LongData1 > 0)
                        {
                            cdoPermitApplicationRecommendation lcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { aentPassingParam.LongData1 }).OrderByDescending(x => x.permit_application_recommendation_id).FirstOrDefault();
                            switch (aentPassingParam.StrData1)
                            {
                                case PermitApplicationConstants.PermitApplication.verification_recommendation_value:

                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.manager_review_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value);

                                    break;

                                case PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != lcdoPermitApplicationRecommendation?.recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.manager_review_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.director_review_recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.director_review_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.approved_recommendation_value &&
                                   x.Constant != PermitApplicationConstants.PermitApplication.rejected_recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.approved_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.approved_recommendation_value);
                                    break;

                                case PermitApplicationConstants.PermitApplication.rejected_recommendation_value:
                                    ilistDDLClass.RemoveAll(x => x.Constant != PermitApplicationConstants.PermitApplication.rejected_recommendation_value);
                                    break;

                            }
                        }
                    }

                    entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigId == PermitApplicationConstants.PermitApplication.permit_application_recommondation_id && x.ConfigConstant == aentPassingParam.StrData1).FirstOrDefault();

                    if (lentConfigValue != null)
                    {
                        entDDLClass iDDLClass = new entDDLClass();
                        iDDLClass.Id = lentConfigValue.ConfigId;
                        iDDLClass.Constant = lentConfigValue.ConfigConstant;
                        iDDLClass.Description = lentConfigValue.ConfigConstDescription;
                        ilistDDLClass.Add(iDDLClass);
                    }
                }
                return ilistDDLClass;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
