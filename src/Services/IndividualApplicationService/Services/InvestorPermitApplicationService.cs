using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ITGAdminServiceContract;
using ExternalBusinessLogics;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using CommonEntity;
using static ApplicationConstants.PermitApplicationConstants;

namespace IndividualApplicationService
{
    [Authorize]
    public class InvestorPermitApplicationService : PermitApplicationEntityService.InvestorPermitApplicationService.InvestorPermitApplicationServiceBase
    {
        public InvestorPermitApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Common

        #region GetPermitApplicationInitialData

        public override Task<entDDLData> GetInvestorPermitApplicationInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = PermitApplicationConstants.PermitApplication.applied_by_id
                    + "," + MasterConstants.preferred_title_id
                    + "," + MasterConstants.marital_status_id
                    + "," + MasterConstants.employment_status_id
                    + "," + MasterConstants.relationship_id
                    + "," + MasterConstants.nationality_id
                    + "," + MasterConstants.gender_id
                    + "," + PermitApplicationConstants.PermitApplication.application_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_category_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_stage_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_status_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_current_action_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_recommondation_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_next_action_id
                    + "," + PermitApplicationConstants.PermitApplication.type_of_permit_id
                    + "," + PermitApplicationConstants.PermitApplication.duration_id
                    + "," + PermitApplicationConstants.PermitApplication.remuneration_id
                    + "," + PermitApplicationConstants.PermitApplication.allowance_id
                    + "," + EmployerConstants.Employer.industry_type_id
                    + "," + MasterConstants.Address.Province_Id
                    + "," + MasterConstants.Address.Island_Id
                    + "," + MasterConstants.Address.Tikina_Id
                    + "," + MasterConstants.Address.City_or_Village_Id
                    + "," + PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id
                    + "," + PermitApplicationConstants.PermitApplication.Applying_for_period_id
                    + "," + PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id
                    + "," + PermitApplicationConstants.PermitApplication.Applicant_type_id
                    + "," + PermitApplicationConstants.PermitApplication.Purpose_of_application_id
                    + "," + PermitApplicationConstants.PermitApplication.Duration_id
                    + "," + PermitApplicationConstants.PermitApplication.Currency_id
                    + "," + PermitApplicationConstants.PermitApplication.Benifit_id
                    + "," + PermitApplicationConstants.PermitApplication.document_for_id
                     +"," + PermitApplicationConstants.PermitApplication.Type_Of_Business_id
                     +"," + PermitApplicationConstants.PermitApplication.Nature_Of_Business_id
                     +"," + InstitutionConstants.Institution.student_permit_ststus
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppliedBy", PermitApplicationConstants.PermitApplication.applied_by_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPreferredTitle", MasterConstants.preferred_title_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMartialStatus", MasterConstants.marital_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmploymentStatus", MasterConstants.employment_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRelationship", MasterConstants.relationship_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStage", PermitApplicationConstants.PermitApplication.permit_application_stage_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationCurrentAction", PermitApplicationConstants.PermitApplication.permit_application_current_action_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationRecommondation", PermitApplicationConstants.PermitApplication.permit_application_recommondation_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationNextAction", PermitApplicationConstants.PermitApplication.permit_application_next_action_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLDuration", PermitApplicationConstants.PermitApplication.duration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLRemuneration", PermitApplicationConstants.PermitApplication.remuneration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAllowance", PermitApplicationConstants.PermitApplication.allowance_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustry", EmployerConstants.Employer.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Employed_with_organization", PermitApplicationConstants.PermitApplication.Applicant_Employed_with_Organization_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applying_For_Period", PermitApplicationConstants.PermitApplication.Applying_for_period_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Type_of_Industry_Organization", PermitApplicationConstants.PermitApplication.Type_of_Industry_Organization_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Applicant_Type", PermitApplicationConstants.PermitApplication.Applicant_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuewithMetadataDDL("DDL_Applicant_Type_with_Constraint", PermitApplicationConstants.PermitApplication.Applicant_type_id);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Reference_Type", PermitApplicationConstants.PermitApplication.document_for_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Purpose_Application", PermitApplicationConstants.PermitApplication.Purpose_of_application_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Duration", PermitApplicationConstants.PermitApplication.Duration_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Currency", PermitApplicationConstants.PermitApplication.Currency_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Benifit", PermitApplicationConstants.PermitApplication.Benifit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Business_Type", PermitApplicationConstants.PermitApplication.Type_Of_Business_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Nature_Business", PermitApplicationConstants.PermitApplication.Nature_Of_Business_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExternalApplicationStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStudentPermitStatus", InstitutionConstants.Institution.student_permit_ststus, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion

        #region CreateNewPermitApplicationSearch

        public override Task<entExternalInvestorPermitApplicationSearch> CreateNewInvestorPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busExternalInvestorPermitApplicationSearch lbusExternalInvestorPermitApplicationSearch = new busExternalInvestorPermitApplicationSearch();
                return Task.FromResult(lbusExternalInvestorPermitApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region SearchPermitApplication

     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationSearchResult> SearchInvestorPermitApplication(entExternalInvestorPermitApplicationSearch aentExternalInvestorPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entInvestorPermitApplicationSearchResult lentInvestorPermitApplicationSearchResult = new entInvestorPermitApplicationSearchResult();
            try
            {
                busExternalInvestorPermitApplicationSearch lbusExternalInvestorPermitApplicationSearch = new busExternalInvestorPermitApplicationSearch();
                lbusExternalInvestorPermitApplicationSearch.GetBus(aentExternalInvestorPermitApplicationSearch);

                busInvestorPermitApplicationSearchSet lbusInvestorPermitApplicationSearchSet = new busInvestorPermitApplicationSearchSet();
                busSearchResultSet<busExternalInvestorPermitApplicationSearchSet> result = new busSearchResultSet<busExternalInvestorPermitApplicationSearchSet>();

                // implemented by kathir for visitiors visa
                if (lbusExternalInvestorPermitApplicationSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusExternalInvestorPermitApplicationSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusExternalInvestorPermitApplicationSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusExternalInvestorPermitApplicationSearch.permit_type_value = string.Empty;
                }

                if (string.IsNullOrEmpty(lbusExternalInvestorPermitApplicationSearch.isortcolumn))
                {
                    lbusExternalInvestorPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusExternalInvestorPermitApplicationSearch.Ascending = false;
                }
                lbusExternalInvestorPermitApplicationSearch.Ascending = false;
                JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                if (lJWTUserData != null && !string.IsNullOrWhiteSpace(lJWTUserData.Login_Type))
                {
                    //if (lJWTUserData.Login_Type == PermitApplicationConstants.PermitApplication.applied_by_individual_value && lbusExternalInvestorPermitApplicationSearch.applied_by_source_id > 0)
                    //{
                        result = blBase.SearchResultSetByPage<busExternalInvestorPermitApplicationSearchSet, busExternalInvestorPermitApplicationSearch>(lbusExternalInvestorPermitApplicationSearch);
                    //}
                }

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        // bu kathir for visitorss visa
                        if(lbusExternalInvestorPermitApplicationSearch.screen_menu_name == "PERMT")
                        {
                            if(obj.permit_category_value == "VISPR")
                            {
                                if (obj.permit_category_value == "VISPR" && obj.application_type_value == "EXTEN")
                                {
                                    lentInvestorPermitApplicationSearchResult.PlstentInvestorPermitApplicationSearchResultset.Add(obj.GetProto());
                                }
                            }
                            else
                            {
                                lentInvestorPermitApplicationSearchResult.PlstentInvestorPermitApplicationSearchResultset.Add(obj.GetProto());
                            }
                        }
                        else
                        {
                            lentInvestorPermitApplicationSearchResult.PlstentInvestorPermitApplicationSearchResultset.Add(obj.GetProto());
                        }
////                        if (obj.external_status_value == PermitApplicationConstants.PermitApplication.pending_submission_status_value ||
////                           obj.external_status_value == PermitApplicationConstants.PermitApplication.application_in_progress_status_value ||
////                           obj.external_status_value == PermitApplicationConstants.PermitApplication.approved_status_value ||
////obj.external_status_value == PermitApplicationConstants.PermitApplication.rejected_status_value ||
////obj.external_status_value == PermitApplicationConstants.PermitApplication.on_hold_status_value ||
////obj.external_status_value == PermitApplicationConstants.PermitApplication.application_Cancelled_status_value||
////obj.external_status_value == PermitApplicationConstants.PermitApplication.application_payment_progress_status_value)
////                        {
////                            obj.status_description = obj.status_description;
////                        }
////                        else
////                        {
////                            obj.status_description = PermitApplicationConstants.PermitApplication.application_in_progress_description;
////                        }
///if
///        
                    }
                    lentInvestorPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentInvestorPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentInvestorPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentInvestorPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();

            }
        }
        #endregion

        #region CreateNewPermitApplication

     //   [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.StrData1) && !string.IsNullOrWhiteSpace(request.StrData2) && !string.IsNullOrWhiteSpace(request.StrData4) && request.LongData2 > 0)
                {

                    blInvestorPermitApplication lblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CreateNewPermitApplication();
                    lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                    lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                    lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                    lbusPermitApplication.idoBase.permit_category_value = request.StrData4;
                    lbusPermitApplication.idoBase.applied_for_employer_id = 0;
                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;

                    lbusPermitApplication.ibusInvestorPermitApplication.idoBase.application_type_questioner = request.ApplicationTypeQuestioner;
                    lbusPermitApplication.ibusInvestorPermitApplication.idoBase.applying_period = request.ApplyingPeriod;
                    lbusPermitApplication.idoBase.permit_type_value = "INVPR";
                    lbusPermitApplication.idoBase.is_appeal_submit_validation_required = "Y";

                    //lblPermitApplication.CreateNewPermitApplicationBasedonQuestionaries();
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region SavePermitApplicationBasedOnStepNumber

     //   [AllowAnonymous]
        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();

                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblInvestorPermitApplication.SaveInvestorPermitApplication();

                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #endregion

        #region InvestorApplication

        #region Company Person Employed Position Detail

        #region DeleteEmployerPersonEmployedPositionDetail

     //   [AllowAnonymous]

        public override Task<entInvestorPermitApplicationEmployedPersonDetailList> DeleteCompanyPersonEmployedPositionDetail(entLongData aentLongData, ServerCallContext context)
        {
            busInvestorPermitApplicationEmployedPersonDetail lbusInvestorPermitApplicationEmployedPersonDetail = new busInvestorPermitApplicationEmployedPersonDetail();
            List<busInvestorPermitApplicationEmployedPersonDetail> lstbusInvestorPermitApplicationEmployedPersonDetail = new List<busInvestorPermitApplicationEmployedPersonDetail>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusInvestorPermitApplicationEmployedPersonDetail.idoBase.investor_permit_application_employed_person_detail_id = aentLongData.Data;
                    lbusInvestorPermitApplicationEmployedPersonDetail.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blInvestorPermitApplicationEmployedPersonDetail lblInvestorPermitApplicationEmployedPersonDetail = new blInvestorPermitApplicationEmployedPersonDetail(lbusInvestorPermitApplicationEmployedPersonDetail);
                    lstbusInvestorPermitApplicationEmployedPersonDetail = lblInvestorPermitApplicationEmployedPersonDetail.DeleteCompanyPersonEmployedPositionDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationEmployedPersonDetail.GetProto(lstbusInvestorPermitApplicationEmployedPersonDetail));
        }

        #endregion

        #endregion

        #region Company ThreshHold Detail

        #region DeleteThreshHoldDetail

     //   [AllowAnonymous]

        public override Task<entInvestorPermitApplicationInvestmentThresholdList> DeleteCompanyThreshHoldDetail(entLongData aentLongData, ServerCallContext context)
        {
            busInvestorPermitApplicationInvestmentThreshold lbusInvestorPermitApplicationInvestmentThreshold = new busInvestorPermitApplicationInvestmentThreshold();
            List<busInvestorPermitApplicationInvestmentThreshold> lstbusInvestorPermitApplicationInvestmentThreshold = new List<busInvestorPermitApplicationInvestmentThreshold>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusInvestorPermitApplicationInvestmentThreshold.idoBase.investor_permit_application_investment_threshold_id = aentLongData.Data;
                    lbusInvestorPermitApplicationInvestmentThreshold.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blInvestorPermitApplicationInvestmentThreshold lblInvestorPermitApplicationInvestmentThreshold = new blInvestorPermitApplicationInvestmentThreshold(lbusInvestorPermitApplicationInvestmentThreshold);
                    lstbusInvestorPermitApplicationInvestmentThreshold = lblInvestorPermitApplicationInvestmentThreshold.DeleteCompanyThreshHoldDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationInvestmentThreshold.GetProto(lstbusInvestorPermitApplicationInvestmentThreshold));
        }

        #endregion

        #endregion

        #region Company ShareHolding Detail

        #region DeleteShareHoldingDetail

     //   [AllowAnonymous]

        public override Task<entInvestorPermitApplicationShareHoldingStructureDetailList> DeleteShareHoldingDetail(entLongData aentLongData, ServerCallContext context)
        {
            busInvestorPermitApplicationShareHoldingStructureDetail lbusInvestorPermitApplicationShareHoldingStructureDetail = new busInvestorPermitApplicationShareHoldingStructureDetail();
            List<busInvestorPermitApplicationShareHoldingStructureDetail> lstbusInvestorPermitApplicationShareHoldingStructureDetail = new List<busInvestorPermitApplicationShareHoldingStructureDetail>();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusInvestorPermitApplicationShareHoldingStructureDetail.idoBase.investor_permit_application_share_holding_structure_detail_id = aentLongData.Data;
                    lbusInvestorPermitApplicationShareHoldingStructureDetail.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blInvestorPermitApplicationShareHoldingStructureDetail lblInvestorPermitApplicationShareHoldingStructureDetail = new blInvestorPermitApplicationShareHoldingStructureDetail(lbusInvestorPermitApplicationShareHoldingStructureDetail);
                    lstbusInvestorPermitApplicationShareHoldingStructureDetail = lblInvestorPermitApplicationShareHoldingStructureDetail.DeleteShareHoldingDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationShareHoldingStructureDetail.GetProto(lstbusInvestorPermitApplicationShareHoldingStructureDetail));
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationPrimaryApplicantDependentsDetail

        #region CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail

     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationPrimaryApplicantDependentsDetail> CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail(Empty request, ServerCallContext aServerCallContext)
        {
            busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            return Task.FromResult(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }

        #endregion

        #region SaveNewInvestorPermitApplicationPrimaryApplicantDependentsDetail

     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationPrimaryApplicantDependentsDetail> SaveInvestorPermitApplicationDependentsDetail(entInvestorPermitApplicationPrimaryApplicantDependentsDetail aentInvestorPermitApplicationPrimaryApplicantDependentsDetail, ServerCallContext aServerCallContext)
        {
            busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetBus(aentInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                blInvestorPermitApplicationPrimaryApplicantDependentsDetail lblInvestorPermitApplicationPrimaryApplicantDependentsDetail = new blInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail();


            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }

        #endregion

        #region DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail

     //   [AllowAnonymous]

        public override Task<entInvestorPermitApplicationPrimaryApplicantDependentsDetailList> DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData, ServerCallContext context)
        {
            busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id = aentLongData.Data;
                    blInvestorPermitApplicationPrimaryApplicantDependentsDetail lblInvestorPermitApplicationPrimaryApplicantDependentsDetail = new blInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                    lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail));
        }

        #endregion

        #endregion

        #endregion

        #region Load Method
     //   [AllowAnonymous]
        public override Task<entDDLData> LoadDiclaimerDocumentsList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lentDDLData = lblInvestorPermitApplication.LoadDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
           entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = new entInvestorPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                //long Primary_Applicant_Id = lblPermitApplication.GetPrimaryApplicantId();
                lentInvestorPermitApplicationDocumentsList = lblInvestorPermitApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInvestorPermitApplicationDocumentsList);
        }
       
     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationCharacterDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entInvestorPermitApplicationCharacterDeclarationList lentInvestorPermitApplicationCharactorDeclarationList = new entInvestorPermitApplicationCharacterDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lentInvestorPermitApplicationCharactorDeclarationList = lblInvestorPermitApplication.LoadCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInvestorPermitApplicationCharactorDeclarationList);
        }

     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entInvestorPermitApplicationDeclarationList lentInvestorPermitApplicationDeclarationList = new entInvestorPermitApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lentInvestorPermitApplicationDeclarationList = lblInvestorPermitApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInvestorPermitApplicationDeclarationList);
        }

      

        #endregion

        #region Save Method


     //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveCharactorDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblInvestorPermitApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

     //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveApplicationDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveApplicationDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
          
     //   [AllowAnonymous]
        public override Task<entPermitApplication> SaveAssitingPersonDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveAssitingPersonDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        #endregion

        #region UploadDocumentusingReferenceType

     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationDocuments> UploadDocumentusingReferenceType(entInvestorPermitApplicationDocuments request, ServerCallContext context)
        {
            busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusInvestorPermitApplicationDocuments.GetBus(request);
                lbusInvestorPermitApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationDocuments.GetProto());
        }


        #endregion      

        #region Delete ApplicationDocument Parameter Based

        public override Task<entInvestorPermitApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entInvestorDocumentDelete aentDocumentDelete, ServerCallContext context)
        {
            busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
            entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = new entInvestorPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusInvestorPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (aentDocumentDelete.DocmentDetailId > 0)
                {
                    lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentDocumentDelete.DocmentDetailId;
                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                    lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitAppDocumentDetail();
                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentFile();
                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentDetail();
                    blInvestorPermitApplication lblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                    lbusPermitApplication = lblPermitApplication.LoadPermitApplicationByInvestorPermitApplicationId(aentDocumentDelete.InvestorPermitApplicationId);


                    if(lbusPermitApplication!=null)
                    {
                        blInvestorPermitApplication llblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);

                        if (aentDocumentDelete.InvestorPermitApplicationId > 0 && aentDocumentDelete.SourceId > 0 && aentDocumentDelete.SourceValue != null)
                        {
                            if(!string.IsNullOrWhiteSpace(aentDocumentDelete.DateOfBirth))
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(aentDocumentDelete.DateOfBirth);

                            }
                            else
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = null;
                            }
                            lentInvestorPermitApplicationDocumentsList = llblPermitApplication.LoadDocumentBasedonReferenceTypeAfterDelete(aentDocumentDelete.InvestorPermitApplicationId, aentDocumentDelete.SourceId, aentDocumentDelete.SourceValue);
                        }
                    }
                    
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentInvestorPermitApplicationDocumentsList);
        }

        #endregion

        #region Dependent Load Method

        #region Load Dependent Based on Applicant Id
     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationPrimaryApplicantDependentsDetailList> LoadDependentListByApplicantID(entLongData request, ServerCallContext context)
        {
            entInvestorPermitApplicationPrimaryApplicantDependentsDetailList lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = new entInvestorPermitApplicationPrimaryApplicantDependentsDetailList();
            try
            {
                busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
                lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_detail_id = request.Data;

                blInvestorPermitApplicationPrimaryApplicantDependentsDetail lblInvestorPermitApplicationPrimaryApplicantDependentsDetail = new blInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);

                lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.LoadDependentListByApplicantID();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList);
        }
        #endregion

        #region Load Dependent Information
     //   [AllowAnonymous]
        public override Task<entInvestorPermitApplicationPrimaryApplicantDependentsDetail> LoadDependentInformation(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();

            lbusPermitApplication.GetBus(request);
            blInvestorPermitApplicationPrimaryApplicantDependentsDetail lblInvestorPermitApplicationPrimaryApplicantDependentsDetail = new blInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
            try
            {
                lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.LoadDependentInformation(lbusPermitApplication);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #endregion

        #region Open Investor Application

        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                    lblInvestorPermitApplication.LoadInvestorPermitApplicationandChilds();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Submit Investor Application

     //   [AllowAnonymous]
        public override Task<entPermitApplication> SubmitPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblInvestorPermitApplication.SubmitInvestorPermitApplication();
                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Dependent Validaion

        public override Task<entInvestorPermitApplicationPrimaryApplicantDetail> DependentValidation(entLongData3 request, ServerCallContext context)
        {
            busInvestorPermitApplicationPrimaryApplicantDetail lbusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                if (request.Data1 > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data1;
                    blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                    lbusInvestorPermitApplicationPrimaryApplicantDetail = lblInvestorPermitApplication.ValidateDependantInfomation();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion


        #region Additional Info and Document

        #region Additional Information & Document

        public override Task<entPermitApplication> SaveAdditionalInfoandDocument(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busInvestorPermitApplication lbusInvestorPermitApplication = new busInvestorPermitApplication();

            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();

                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
                lblInvestorPermitApplication.SaveAdditionalInfoandDocument();
                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        #endregion

        #region DeleteApplicationAdditonalInfoDocument 

        public override Task<entInvestorPermitApplicationDocuments> DeleteInvestorApplicationAdditonalInfoDocument(entLongData aentLongData, ServerCallContext context)
        {
            busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
            busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busInvestorPermitApplication lbusInvestorPermitApplication = new busInvestorPermitApplication();
                lbusInvestorPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();
                lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentLongData.Data;
                blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitAppDocumentDetail();
                lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id = lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_id;
                lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentFile();
                lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentDetail();
                blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                if (lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id > 0)
                {
                    lblInvestorPermitApplicationDocuments.OpenInvestorPermitAppDocuments();
                    lblInvestorPermitApplicationDocuments.LoadDocumentDetailBasedobDocumentId();
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationDocuments.GetProto());

        }

        #endregion

        #endregion

    }
}
