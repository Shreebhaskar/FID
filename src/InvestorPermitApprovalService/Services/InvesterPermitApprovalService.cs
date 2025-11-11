
//using ApplicationEntity;
//using ApplicationObjects;
//using ApplicationUtility;
//using ExternalBusinessLogics;
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.Workflow.Runtime;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;



namespace InvesterPermitApprovalService
{
    public class InvestorPermitService : ApplicationEntity.InvestorPermitService.InvestorPermitServiceBase
    {
        public InvestorPermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region PermitApplication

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
                    + "," + PermitApplicationConstants.PermitApplication.recommended_for_id
                    + "," + PermitApplicationConstants.PermitApplication.Payment_Status;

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


                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Recommond_For", PermitApplicationConstants.PermitApplication.recommended_for_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewInvestorPermitApplicationSearch
        public override Task<entInvestorPermitApplicationSearch> CreateNewInvestorPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
            return Task.FromResult(lbusInvestorPermitApplicationSearch.GetProto());
        }

        #endregion

        #region SearchInvestorPermitApplication
        public override Task<entInvestorPermitApplicationSearchResult> SearchInvestorPermitApplication(entInvestorPermitApplicationSearch aentInvestorPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entInvestorPermitApplicationSearchResult lentInvestorPermitApplicationSearchResult = new entInvestorPermitApplicationSearchResult();
            try
            {
                busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
                lbusInvestorPermitApplicationSearch.GetBus(aentInvestorPermitApplicationSearch);

                busInvestorPermitApplicationSearchSet lbusInvestorPermitApplicationSearchSet = new busInvestorPermitApplicationSearchSet();
                busSearchResultSet<busInvestorPermitApplicationSearchSet> result = new busSearchResultSet<busInvestorPermitApplicationSearchSet>();

                // implemented by kathir for visitiors visa
                if (lbusInvestorPermitApplicationSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusInvestorPermitApplicationSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusInvestorPermitApplicationSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusInvestorPermitApplicationSearch.permit_type_value = string.Empty;
                }


                if (string.IsNullOrEmpty(lbusInvestorPermitApplicationSearch.isortcolumn))
                {
                    lbusInvestorPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusInvestorPermitApplicationSearch.Ascending = false;
                }

                if (DBInfo.iDBInfo.iUserInfo != null && !string.IsNullOrWhiteSpace(DBInfo.iDBInfo.iUserInfo.userLoginID))
                {
                    lbusInvestorPermitApplicationSearch.user_login_id = DBInfo.iDBInfo.iUserInfo.userLoginID;
                }
                lbusInvestorPermitApplicationSearch.payment_status= aentInvestorPermitApplicationSearch.PaymentStatus;
                //lbusInvestorPermitApplicationSearch.Ascending = false;

                lbusInvestorPermitApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusInvestorPermitApplicationSearch.assigned_date_from);

                lbusInvestorPermitApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusInvestorPermitApplicationSearch.assigned_date_to);

                lbusInvestorPermitApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusInvestorPermitApplicationSearch.payment_date_from);

                lbusInvestorPermitApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusInvestorPermitApplicationSearch.payment_date_to);
                //lbusInvestorPermitApplicationSearch.SetSourceId();
                result = blBase.SearchResultSetByPage<busInvestorPermitApplicationSearchSet, busInvestorPermitApplicationSearch>(lbusInvestorPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        obj.color_code = blWorkflow.GetColorCodeBasedOnTAT(obj.total_tat_minutes, obj.completed_tat_minutes);
                        lentInvestorPermitApplicationSearchResult.PlstentInvestorPermitApplicationSearchResultset.Add(obj.GetProto());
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

        #region ChangeWorkPermitApplicationRecommendation

        public override async Task<entPermitApplication> ChangeInvestorPermitApplicationRecommendation(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.ChangeInvestorPermitApplicationRecommendation();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region OpenInvestorPermitApplicationWithAllChilds

        public override async Task<entPermitApplication> OpenInvestorPermitApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenInvestorPermitApplicationWithAllChilds(true);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadInvestorPermitApplicationDeclarationCommand

        
        #endregion

        #region LoadAssisgtingPersonDeclaration

        public override Task<entPermitApplication> LoadAssisgtingPersonDeclaration(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadAssisgtingPersonDeclaration();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationPrimaryApplicantDetails

        public override async Task<entPermitApplication> LoadInvesterPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationPrimaryApplicantDocuments

        public override async Task<entPermitApplication> LoadInvesterPermitApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationDependentDetails

        public override async Task<entPermitApplication> LoadInvestorPermitApplicationDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvestorPermitApplicationDependentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationRequiredInfoAppealDetails

        public override async Task<entPermitApplication> LoadInvestorPermitApplicationRequiredInfoAppealDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
                    lblPermitApplication.LoadInvestorPermitApplicationRequiredInfoAppealDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationRecommendationDetails

        public override async Task<entPermitApplication> LoadInvestorPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }




        #endregion

        #region PermitApplicationAssignedOfficerHistory

        #region CheckWhetherLoggedinUserisHigherOfficer
        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforInvestor(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusPermitApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id = aentLongData.Data;
                    blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficer();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }

        #endregion

        #region CreatePermitApplicationAssignedOfficerHistory
        public override Task<entPermitApplicationAssignedOfficerHistory> CreateInvestorPermitApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
            try
            {
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
                lbusPermitApplicationAssignedOfficerHistory.ilstentUserList = lblPermitApplicationAssignedOfficerHistory.LoadUserListBasedonStatusFlowandGroup();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }

        #endregion

        #region SavePermitApplicationHigherOfficerManualAssign
        public override async Task<entPermitApplication> SaveInvestorPermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenPermitApplicationWithAllChild(true);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SavePermitApplicationHigherOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SavePermitApplicationAssignedOfficerManualAssign
        public override async Task<entPermitApplication> SaveInvestorPermitApplicationAssignedOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenPermitApplicationWithAllChild();
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SavePermitApplicationAssignedOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SavePermitApplicationAssignedOfficerSelfAssign
        public override async Task<entPermitApplication> SaveInvestorPermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenPermitApplicationWithAllChild(true);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SavePermitApplicationAssignedOfficerSelfAssign(lbusPermitApplicationAssignedOfficerHistory);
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
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #endregion       

        #region InvestorPermit
        #region InvestorPermitApplicationDocumentsDetail

        #region OpenInvest0rPermitApplicationDocumentsDetail

        public override async Task<entInvestorPermitApplicationDocumentsDetail> OpenInvestorPermitApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentLongData.Data;
                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                    lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusInvestorPermitApplicationDocumentsDetail.GetProto());
        }

        #endregion

        #region ViewWorkPermitApplicationDocument

        public override Task<entByteData> ViewWorkPermitApplicationDocument(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
                    lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentLongData.Data;
                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                    lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitApplicationDocumentsDetail();
                    byte[] ViewResult = lblInvestorPermitApplicationDocumentsDetail.ViewInvestorPermitApplicationDocument();
                    lentByteData.ContentType = lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentType;
                    lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region SaveInvestorPermitApplicationDocumentsDetail

        public override Task<entInvestorPermitApplicationDocumentsDetailList> SaveInvestorPermitApplicationDocumentsDetail(entInvestorPermitApplicationDocumentsDetail aentInvestorPermitApplicationDocumentsDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
            busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            try
            {
                if (aentInvestorPermitApplicationDocumentsDetail != null)
                {
                    lbusInvestorPermitApplicationDocumentsDetail.GetBus(aentInvestorPermitApplicationDocumentsDetail);
                    lbusInvestorPermitApplicationDocumentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();

                    lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id = lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_id;
                    blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                    lblInvestorPermitApplicationDocuments.OpenInvestorPermitAppDocuments();
                    if (lbusInvestorPermitApplicationDocumentsDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblInvestorPermitApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }

                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                    lstbusInvestorPermitApplicationDocumentsDetail = lblInvestorPermitApplicationDocumentsDetail.SaveInvestorPermitApplicationDocumentsDetail();
                    if (lbusInvestorPermitApplicationDocumentsDetail.errorMsgList == null || lbusInvestorPermitApplicationDocumentsDetail.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationDocumentsDetail.GetProto(lstbusInvestorPermitApplicationDocumentsDetail));
        }

        #endregion

       
        #endregion
        #endregion

        #endregion

        #region InvestorPermitApplicationRecommendation

        #region CreateNewPermitApplicationRecommendation

        public override async Task<entPermitApplicationRecommendation> CreateNewInvestorPermitApplicationRecommendation(entPassingParam aentPassingParam, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (aentPassingParam != null)
                {
                    blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                    lblPermitApplicationRecommendation.CreateNewPermitApplicationRecommendation(aentPassingParam);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        }

        #endregion

        #region CreateNewPermitApplicationRecommendationOnhold

        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewInvestorPermitApplicationRecommendationOnhold(Empty request, ServerCallContext aServerCallContext)
        {
            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = new busPermitApplicationRecommendationOnhold();
            try
            {
                blPermitApplicationRecommendationOnhold lblPermitApplicationRecommendationOnhold = new blPermitApplicationRecommendationOnhold(lbusPermitApplicationRecommendationOnhold);
                lblPermitApplicationRecommendationOnhold.CreateNewPermitApplicationRecommendationOnhold();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplicationRecommendationOnhold.GetProto());
        }

        #endregion

        #region LoadNextActionAndOfficerByInvestorRecommendationValue

        public override async Task<entPassingParam> LoadNextActionAndOfficerByInvestorRecommendationValue(entStringData request, ServerCallContext context)
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                    lbusPermitApplicationRecommendation.idoBase.recommendation_value = request.Data;
                    blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                    lentPassingParam = lblPermitApplicationRecommendation.LoadNextActionAndOfficerByRecommendationValue();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lentPassingParam);
        }

        #endregion

        #region SaveInvestorPermitApplicationRecommendation
        public override async Task<entPermitApplication> SaveInvestorPermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                lbusPermitApplicationRecommendation.GetBus(aentPermitApplicationRecommendation);
                lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationRecommendation.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenInvestorPermitApplicationWithAllChilds(true);
                lblPermitApplication.LoadPermitApplicationRecommendationDetails(true);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SavePermitApplicationRecommendation(lbusPermitApplicationRecommendation);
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
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #endregion

        #region LoadPermitApplicationEmployerDetails

        public override async Task<entPermitApplication> LoadInvestorPermitApplicationEmployerDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvestorPermitApplicationEmployerDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion


        #region InvestorPermitApplicationRecommondationCustomerResponceDocumentDetail


        #region OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id = aentLongData.Data;
                    blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
                    lblPermitApplicationRecommendationCustomerResponseDocumentDetail.OpenPermitApplicationRecommendationCustomerResponseDocumentDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto());
        }

        #endregion

        #region SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
            try
            {
                if (aentPermitApplicationRecommendationCustomerResponseDocumentDetail != null)
                {
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetBus(aentPermitApplicationRecommendationCustomerResponseDocumentDetail);
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();
                    blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
                    lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = lblPermitApplicationRecommendationCustomerResponseDocumentDetail.SavePermitApplicationRecommendationCustomerResponseDocumentDetail();
                    if (lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.errorMsgList == null || lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto(lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail));
        }

        #endregion

        #endregion

        #endregion

        #region DownloadWorkPermitApplicationSearchScreenResultData

        public override Task<entByteData> DownloadInvestorPermitApplicationSearchScreenResultData(entInvestorPermitApplicationSearch aentInvestorPermitApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
                lbusInvestorPermitApplicationSearch.GetBus(aentInvestorPermitApplicationSearch);
                lbusInvestorPermitApplicationSearch.PageNumber = 0;
                lbusInvestorPermitApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateInvestorWorkPrmitApplicationSearchResultsAsExcel(lbusInvestorPermitApplicationSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }
                else
                {
                    // Failed to download the CS Code Report. Please try again in a while.
                    lentByteData.Msg = ApplicationWrapper.Messages.SetentErrorMessages(2461);
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion

        #region InvestorPermitPrimaryApplicantDetail

        #region SaveInvestorPermitPrimaryApplicantDetail

        public override Task<entInvestorPermitApplicationPrimaryApplicantDetail> SaveInvestorPermitPrimaryApplicantDetail(entInvestorPermitApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInvestorPermitApplicationPrimaryApplicantDetail lbusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusInvestorPermitApplicationPrimaryApplicantDetail.GetBus(request);
                    //lbusInvestorPermitApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusInvestorPermitApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blInvestorPermitApplicationPrimaryApplicantDetail lblInvestorPermitApplicationPrimaryApplicantDetail = new blInvestorPermitApplicationPrimaryApplicantDetail(lbusInvestorPermitApplicationPrimaryApplicantDetail);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblInvestorPermitApplicationPrimaryApplicantDetail.SaveInvestorPermitPrimaryApplicantDetail();
                    if (lbusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList == null || lbusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationPrimaryApplicantDependentsDetail

        #region SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail

        public override Task<entPermitApplication> SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail(entInvestorPermitApplicationPrimaryApplicantDependentsDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request != null)
                {
                    lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetBus(request);
                    //lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblPermitApplication.SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                    if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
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

        #region LoadPermitApplicationAdditionalInfo

        public override async Task<entPermitApplication> LoadInvesterPermitApplicationAdditionalInfo(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvestorPermitApplicationAdditionalInfoDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override async Task<entPermitApplication> LoadInvesterPermitApplicationPIupliftDocument(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadInvestorPermitApplicationPIUpliftDocumentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

    }
}
