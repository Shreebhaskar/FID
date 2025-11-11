using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using CommonEntity;
using ExternalBusinessLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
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

        public void SavePermitApplicationRecommendation()
        {
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null)
                {
                    Save();
                    if (ibusPermitApplicationRecommendation.ibusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendation.ibusPermitApplicationRecommendationDocument.ientDocumentFile != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileName))
                    {
                        ibusPermitApplicationRecommendation.ibusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                        blPermitApplicationRecommendationDocument lblPermitApplicationRecommendationDocument = new blPermitApplicationRecommendationDocument(ibusPermitApplicationRecommendation.ibusPermitApplicationRecommendationDocument);
                        lblPermitApplicationRecommendationDocument.SavePermitApplicationRecommendationDocument();
                    }
                    if (ibusPermitApplicationRecommendation.idoBase.recommended_for_value == PermitApplicationConstants.PermitApplication.rejected_recommended_for_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                        {
                            foreach (busPermitApplicationRecommendationRejectReason lbusPermitApplicationRecommendationRejectReason in ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason)
                            {
                                lbusPermitApplicationRecommendationRejectReason.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                                blPermitApplicationRecommendationRejectReason lblPermitApplicationRecommendationRejectReason = new blPermitApplicationRecommendationRejectReason(lbusPermitApplicationRecommendationRejectReason);
                                lblPermitApplicationRecommendationRejectReason.Save();
                            }
                        }
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Any(x => x.idoBase.permit_application_recommendation_onhold_id == 0))
                        {
                            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Where(x => x.idoBase.permit_application_recommendation_onhold_id == 0).FirstOrDefault();
                            if (lbusPermitApplicationRecommendationOnhold != null && lbusPermitApplicationRecommendationOnhold.idoBase != null)
                            {
                                lbusPermitApplicationRecommendationOnhold.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                                int index = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.IndexOf(lbusPermitApplicationRecommendationOnhold);
                                blPermitApplicationRecommendationOnhold lblPermitApplicationRecommendationOnhold = new blPermitApplicationRecommendationOnhold(lbusPermitApplicationRecommendationOnhold);
                                lblPermitApplicationRecommendationOnhold.Save();
                            }
                        }
                    }

                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList.Count > 0)
                    {
                        foreach (busPermitApplicationRecommendationCheckList lbusPermitApplicationRecommendationCheckList in ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList)
                        {
                            lbusPermitApplicationRecommendationCheckList.idoBase.permit_application_recommendation_id = ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id;
                            blPermitApplicationRecommendationCheckList lblPermitApplicationRecommendationCheckList = new blPermitApplicationRecommendationCheckList(lbusPermitApplicationRecommendationCheckList);
                            lblPermitApplicationRecommendationCheckList.Save();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entPassingParam LoadNextActionAndOfficerByRecommendationValue()
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.recommendation_value))
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_permit_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.rejected_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_rejection_letter_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_customer_response_action_value;
                    }

                    //Conditional Approval Added
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.approved_on_condition_action_value;
                    }




                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_minister_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.cancelled_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.application_cancelled_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_description = AdminWrapper.GetConfigConstDescriptionByConfigIdandConfigConst(ibusPermitApplicationRecommendation.idoBase.next_action_id, ibusPermitApplicationRecommendation.idoBase.next_action_value);
                    }
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_description))
                    {
                        lentPassingParam.StrData3 = ibusPermitApplicationRecommendation.idoBase.next_action_description;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentPassingParam;
        }



        public busPermitApplicationRecommendation SavePermitApplicationRecommendationBulkInsert(string parent_recommendation_value)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = null;
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null)
                {
                    string is_check_list = MasterConstants.NoConst;
                    string is_reject_reason = MasterConstants.NoConst;
                    string is_document = MasterConstants.NoConst;
                    string is_on_hold = MasterConstants.NoConst;
                    string is_remark = MasterConstants.NoConst;
                    string is_conditional_approve = MasterConstants.NoConst;
                    string json_format_recommendation = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation);
                    string json_format_recommendation_check_list = string.Empty;
                    string json_format_recommendation_reject_reason = string.Empty;
                    string json_format_recommendation_onhold = string.Empty;
                    string json_format_recommendation_onhold_reason = string.Empty;
                    string json_format_recommendation_documents = string.Empty;
                    string json_format_recommendation_remarks = string.Empty;
                    string json_format_recommendation_conditional_approve = string.Empty;
                    string json_format_recommendation_conditional_approve_reason = string.Empty;
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument.Count > 0)
                    {
                        is_document = MasterConstants.YesConst;
                        json_format_recommendation_documents = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument);
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                    {
                        is_reject_reason = MasterConstants.YesConst;
                        json_format_recommendation_reject_reason = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Any(x => x.idoBase.permit_application_recommendation_onhold_id == 0))
                        {
                            is_on_hold = MasterConstants.YesConst;
                            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Where(x => x.idoBase.permit_application_recommendation_onhold_id == 0).FirstOrDefault();
                            json_format_recommendation_onhold = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold);
                            json_format_recommendation_onhold_reason = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason);
                        }
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark.Count > 0)
                    {
                        is_remark = MasterConstants.YesConst;
                        json_format_recommendation_remarks = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark);
                    }

                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList.Count > 0 && ibusPermitApplicationRecommendation.idoBase.recommendation_value != PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        is_check_list = MasterConstants.YesConst;
                        json_format_recommendation_check_list = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Any(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0))
                        {
                            is_conditional_approve = MasterConstants.YesConst;
                            busPermitApplicationRecommendationConditionalApprove lbusPermitApplicationRecommendationConditionalApprove = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Where(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0).FirstOrDefault();
                            json_format_recommendation_conditional_approve = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationConditionalApprove);
                        }
                    }
                    

                    if (ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id == 0)
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_INSERT",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve });

                        //DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_INSERT",
                        //    new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id" },
                        //    new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID });
                    }
                    else
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_UPDATE",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@PERMIT_APPLICATION_RECOMMENDATION_ID", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve });

                        //DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_UPDATE",
                        //   new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@PERMIT_APPLICATION_RECOMMENDATION_ID" },
                        //   new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        public entPassingParam LoadCitizenshipNextActionAndOfficerByRecommendationValue()
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.recommendation_value))
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_ps_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_citizenship_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.rejected_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_rejection_letter_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_customer_response_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.Schedule_Interview)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.Pending_Interview_Schedule;
                    }

                    //Conditional Approval Added
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.approved_on_condition_action_value;
                    }




                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_minister_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.cancelled_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.application_cancelled_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_description = AdminWrapper.GetConfigConstDescriptionByConfigIdandConfigConst(ibusPermitApplicationRecommendation.idoBase.next_action_id, ibusPermitApplicationRecommendation.idoBase.next_action_value);
                    }
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_description))
                    {
                        lentPassingParam.StrData3 = ibusPermitApplicationRecommendation.idoBase.next_action_description;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentPassingParam;
        }

        public void UpdateInterViewScheduleDetailsInRecommendation()
        {
            try
            {
                if(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule.Count > 0)
                {
                    foreach(busPermitApplicationRecommendationInterviewSchedule var in ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule)
                    {
                        if(var.idoBase.permit_application_recommendation_interview_schedule_id == 0)
                        {
                            blPermitApplicationRecommendationInterviewSchedule lblPermitApplicationRecommendationInterviewSchedule = new blPermitApplicationRecommendationInterviewSchedule(var);
                            lblPermitApplicationRecommendationInterviewSchedule.SaveRecommendationInterviewSchedule();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public busPermitApplicationRecommendation SaveCitizenshipApplicationRecommendationBulkInsert(string parent_recommendation_value)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = null;
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null)
                {
                    string is_check_list = MasterConstants.NoConst;
                    string is_reject_reason = MasterConstants.NoConst;
                    string is_document = MasterConstants.NoConst;
                    string is_on_hold = MasterConstants.NoConst;
                    string is_remark = MasterConstants.NoConst;
                    string is_conditional_approve = MasterConstants.NoConst;
                    string json_format_recommendation = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation);
                    string json_format_recommendation_check_list = string.Empty;
                    string json_format_recommendation_reject_reason = string.Empty;
                    string json_format_recommendation_onhold = string.Empty;
                    string json_format_recommendation_onhold_reason = string.Empty;
                    string json_format_recommendation_documents = string.Empty;
                    string json_format_recommendation_remarks = string.Empty;
                    string json_format_recommendation_conditional_approve = string.Empty;
                    string json_format_recommendation_conditional_approve_reason = string.Empty;
                    string is_interview_schedule = MasterConstants.NoConst;
                    string json_format_recommendation_interviewSchedule = string.Empty;


                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument.Count > 0)
                    {
                        is_document = MasterConstants.YesConst;
                        json_format_recommendation_documents = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument);
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                    {
                        is_reject_reason = MasterConstants.YesConst;
                        json_format_recommendation_reject_reason = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Any(x => x.idoBase.permit_application_recommendation_onhold_id == 0))
                        {
                            is_on_hold = MasterConstants.YesConst;
                            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Where(x => x.idoBase.permit_application_recommendation_onhold_id == 0).FirstOrDefault();
                            json_format_recommendation_onhold = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold);
                            json_format_recommendation_onhold_reason = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason);
                        }
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark.Count > 0)
                    {
                        is_remark = MasterConstants.YesConst;
                        json_format_recommendation_remarks = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark);
                    }

                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList.Count > 0 && ibusPermitApplicationRecommendation.idoBase.recommendation_value != PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        is_check_list = MasterConstants.YesConst;
                        json_format_recommendation_check_list = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Any(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0))
                        {
                            is_conditional_approve = MasterConstants.YesConst;
                            busPermitApplicationRecommendationConditionalApprove lbusPermitApplicationRecommendationConditionalApprove = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Where(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0).FirstOrDefault();
                            json_format_recommendation_conditional_approve = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationConditionalApprove);
                        }
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.Schedule_Interview)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule.Any(x => x.idoBase.permit_application_recommendation_interview_schedule_id == 0))
                        {
                            is_interview_schedule = MasterConstants.YesConst;
                            busPermitApplicationRecommendationInterviewSchedule lbusPermitApplicationRecommendationInterviewSchedule = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule.Where(x => x.idoBase.permit_application_recommendation_interview_schedule_id == 0).FirstOrDefault();
                            json_format_recommendation_interviewSchedule = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationInterviewSchedule);
                        }
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id == 0)
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_CITIZENSHIP_APPLICATION_RECOMMENDETION_INSERT",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve", "@is_interview_schedule", "@json_format_recommendation_interviewSchedule" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve, is_interview_schedule, json_format_recommendation_interviewSchedule });

                    }
                    else
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_CITIZENSHIP_APPLICATION_RECOMMENDETION_UPDATE",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@PERMIT_APPLICATION_RECOMMENDATION_ID", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve" , "@is_interview_schedule", "@json_format_recommendation_interviewSchedule" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve, is_interview_schedule, json_format_recommendation_interviewSchedule });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        public entPassingParam LoadPIUpliftpNextActionAndOfficerByRecommendationValue()
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.recommendation_value))
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_ps_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_PIUplift;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.rejected_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_rejection_letter_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_customer_response_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.Schedule_Interview)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.Pending_Interview_Schedule;
                    }

                    //Conditional Approval Added
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.approved_on_condition_action_value;
                    }




                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_minister_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.cancelled_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.application_cancelled_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_description = AdminWrapper.GetConfigConstDescriptionByConfigIdandConfigConst(ibusPermitApplicationRecommendation.idoBase.next_action_id, ibusPermitApplicationRecommendation.idoBase.next_action_value);
                    }
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_description))
                    {
                        lentPassingParam.StrData3 = ibusPermitApplicationRecommendation.idoBase.next_action_description;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentPassingParam;
        }

        public busPermitApplicationRecommendation SavePermitApplicationRecommendationBulkInsertforImmigrationSearch(string parent_recommendation_value)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = null;
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null)
                {
                    string is_check_list = MasterConstants.NoConst;
                    string is_reject_reason = MasterConstants.NoConst;
                    string is_document = MasterConstants.NoConst;
                    string is_on_hold = MasterConstants.NoConst;
                    string is_remark = MasterConstants.NoConst;
                    string is_conditional_approve = MasterConstants.NoConst;
                    string is_immigration_search_qualify_reason = MasterConstants.NoConst;
                    string json_format_recommendation = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation);
                    string json_format_recommendation_check_list = string.Empty;
                    string json_format_recommendation_reject_reason = string.Empty;
                    string json_format_recommendation_onhold = string.Empty;
                    string json_format_recommendation_onhold_reason = string.Empty;
                    string json_format_recommendation_documents = string.Empty;
                    string json_format_recommendation_remarks = string.Empty;
                    string json_format_recommendation_conditional_approve = string.Empty;
                    string json_format_recommendation_conditional_approve_reason = string.Empty;
                    string json_format_recommendation_immigration_search_qualify_reason = string.Empty;

                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument.Count > 0)
                    {
                        is_document = MasterConstants.YesConst;
                        json_format_recommendation_documents = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationDocument);
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                    {
                        is_reject_reason = MasterConstants.YesConst;
                        json_format_recommendation_reject_reason = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Any(x => x.idoBase.permit_application_recommendation_onhold_id == 0))
                        {
                            is_on_hold = MasterConstants.YesConst;
                            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationOnhold.Where(x => x.idoBase.permit_application_recommendation_onhold_id == 0).FirstOrDefault();
                            json_format_recommendation_onhold = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold);
                            json_format_recommendation_onhold_reason = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason);
                        }
                    }
                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark.Count > 0)
                    {
                        is_remark = MasterConstants.YesConst;
                        json_format_recommendation_remarks = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRemark);
                    }

                    if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList.Count > 0 && ibusPermitApplicationRecommendation.idoBase.recommendation_value != PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        is_check_list = MasterConstants.YesConst;
                        json_format_recommendation_check_list = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationCheckList);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        if (ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove != null && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Count > 0 && ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Any(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0))
                        {
                            is_conditional_approve = MasterConstants.YesConst;
                            busPermitApplicationRecommendationConditionalApprove lbusPermitApplicationRecommendationConditionalApprove = ibusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationConditionalApprove.Where(x => x.idoBase.permit_application_recommendation_conditional_approve_id == 0).FirstOrDefault();
                            json_format_recommendation_conditional_approve = JsonUtility.SerializeObject(lbusPermitApplicationRecommendationConditionalApprove);
                        }
                    }

                    if (ibusPermitApplicationRecommendation.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify != null && ibusPermitApplicationRecommendation.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify.Count > 0)
                    {
                        is_immigration_search_qualify_reason = MasterConstants.YesConst;
                        json_format_recommendation_immigration_search_qualify_reason = JsonUtility.SerializeObject(ibusPermitApplicationRecommendation.ilstbusImmigrationSearchApplicantExemptionbyDesentQualify);
                    }

                    if (ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id == 0)
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_INSERT_FOR_IMMIGRATION_SEARCH",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve", "@is_immigration_search_qualify_reason", "@json_format_recommendation_immigration_search_qualify_reason" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve, is_immigration_search_qualify_reason, json_format_recommendation_immigration_search_qualify_reason });
                    }
                    else
                    {
                        DataSet lDataSet = dlBase.SelectSP("APP_SP_PERMIT_APPLICATION_RECOMMENDETION_UPDATE",
                            new string[] { "@json_format_recommendation", "@json_format_recommendation_check_list", "@json_format_recommendation_reject_reason", "@json_format_recommendation_onhold", "@json_format_recommendation_onhold_reason", "@is_check_list", "@is_reject_reason", "@is_document", "@is_on_hold", "@user_login_id", "@PERMIT_APPLICATION_RECOMMENDATION_ID", "@json_format_recommendation_documents", "@is_remark", "@json_format_recommendation_remarks", "@is_conditional_approve", "@json_format_recommendation_conditional_approve" },
                            new object[] { json_format_recommendation, json_format_recommendation_check_list, json_format_recommendation_reject_reason, json_format_recommendation_onhold, json_format_recommendation_onhold_reason, is_check_list, is_reject_reason, is_document, is_on_hold, ibusPermitApplicationRecommendation.userInfo.userLoginID, ibusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id, json_format_recommendation_documents, is_remark, json_format_recommendation_remarks, is_conditional_approve, json_format_recommendation_conditional_approve });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplicationRecommendation;
        }

        public entPassingParam LoadImmigrationSearchNextActionAndOfficerByRecommendationValue()
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (ibusPermitApplicationRecommendation != null && ibusPermitApplicationRecommendation.idoBase != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.recommendation_value))
                {
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.manager_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_manager_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_manager_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.verification_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_verification_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.director_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_director_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_director_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.ps_approval_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_ps_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_ps_approval_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_compliance_check_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_complaince_check_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.recommending_for_inspection_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_inspection_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.secondary_assessment_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_secondary_assessment_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_ImmigrationSearch;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.rejected_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.issuance_of_rejection_letter_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_customer_response_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.Schedule_Interview)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.Pending_Interview_Schedule;
                    }

                    //Conditional Approval Added
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_on_condition_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.approved_on_condition_action_value;
                    }




                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.senior_officer_review_recommendation_value || ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.reassign_for_senior_officer_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_senior_officer_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.minister_review_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.pending_minister_review_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.cancelled_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.application_cancelled_action_value;
                    }
                    else if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_recommendation_value)
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_value = PermitApplicationConstants.PermitApplication.on_hold_for_confirmation_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        ibusPermitApplicationRecommendation.idoBase.next_action_description = AdminWrapper.GetConfigConstDescriptionByConfigIdandConfigConst(ibusPermitApplicationRecommendation.idoBase.next_action_id, ibusPermitApplicationRecommendation.idoBase.next_action_value);
                    }
                    if (ibusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.on_hold_recommendation_value)
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_value))
                    {
                        lentPassingParam.StrData1 = ibusPermitApplicationRecommendation.idoBase.next_action_value;
                    }
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendation.idoBase.next_action_description))
                    {
                        lentPassingParam.StrData3 = ibusPermitApplicationRecommendation.idoBase.next_action_description;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentPassingParam;
        }
    }
}
