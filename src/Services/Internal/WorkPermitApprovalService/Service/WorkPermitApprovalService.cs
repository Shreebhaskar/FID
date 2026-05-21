using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using CommonEntity;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.Workflow.Runtime;
using Galaxy.Workflow.Template;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using IBMSIntegrationEntity;
using InternalBusinessLogics;
using InternalServiceLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using static ApplicationObjects.busPermitApplicationSearchScreen;

namespace WorkPermitApprovalService
{
    public class WorkPermitApprovalService : WorkPermitApprovalEntity.WorkPermitApprovalService.WorkPermitApprovalServiceBase
    {
        public WorkPermitApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Permit Application


        #region SearchWorkflow
        public override Task<entWorkflowSearchResult> SearchWorkFlowForApplication(entWorkflowSearch aentWorkflowSearch, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entWorkflowSearchResult lentWorkflowSearchResult = new entWorkflowSearchResult();
            try
            {
                lentWorkflowSearchResult = new srvAdminServiceUtility().SearchWorkFlow(aentWorkflowSearch);

                if (lentWorkflowSearchResult.SearchResult != null && lentWorkflowSearchResult.SearchResult.Count > 0)
                {
                    foreach (var obj in lentWorkflowSearchResult.SearchResult)
                    {
                        if(obj.SourceRefValue==PermitApplicationConstants.Workflow_Configuration.Constant)
                        {
                            string isQualifiedEmployerColor = ApplicationWrapper.SetQualifiedEmployerColorcode(obj.SourceRefNo);
                            if (!string.IsNullOrWhiteSpace(isQualifiedEmployerColor))
                            {
                                obj.ColorForTAT = string.IsNullOrEmpty(obj.ColorForTAT) ? isQualifiedEmployerColor
        : string.Concat(obj.ColorForTAT, ",", isQualifiedEmployerColor);
                            }
                        }     
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkflowSearchResult);
        }
        #endregion


        #region SearchWorkFlowForApplication
        public override Task<entWorkflowSearchResultForApplication> SearchWorkFlow(entWorkflowSearchForApplication aentWorkflowSearchForApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entWorkflowSearchResultForApplication lentWorkflowSearchResultForApplication = new entWorkflowSearchResultForApplication();
            try
            {
                busWorkflowSearchForApplication lbusWorkflowSearchForApplication = new busWorkflowSearchForApplication();
                lbusWorkflowSearchForApplication.GetBus(aentWorkflowSearchForApplication);

                busWorkflowSearchSetForApplication lbusWorkflowSearchSetForApplication = new busWorkflowSearchSetForApplication();
                busSearchResultSet<busWorkflowSearchSetForApplication> result = new busSearchResultSet<busWorkflowSearchSetForApplication>();

                if (string.IsNullOrEmpty(lbusWorkflowSearchForApplication.istrSortColumn))
                {
                    lbusWorkflowSearchForApplication.OrderByColumnName = "IW.WORKFLOW_ID";
                    lbusWorkflowSearchForApplication.Ascending = false;
                }
                result = blBase.SearchResultSetByPage<busWorkflowSearchSetForApplication, busWorkflowSearchForApplication>(lbusWorkflowSearchForApplication);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        if(obj.is_qualified_employer==MasterConstants.YesConst)
                        {
                            obj.is_qualified_employer_color = "Blue";
                        }

                        var tempObj = obj; // Create a temporary variable
                        ApplicationUtility.ApplicationWrapper.SetWorkflowstepInfo(ref tempObj);
                        obj.colorForTAT = blWorkflow.GetColorCodeBasedOnTAT((int)tempObj.total_tat_in_minutes, (int)tempObj.completed_tat_in_minutes);
                        lentWorkflowSearchResultForApplication.SearchResult.Add(tempObj.GetProto());
                    }
                    lentWorkflowSearchResultForApplication.TotalCount = result.TotalCount;
                    lentWorkflowSearchResultForApplication.PageNumber = result.PageNumber;
                    lentWorkflowSearchResultForApplication.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentWorkflowSearchResultForApplication);
        }
        #endregion


        #region Common

        #region GetPermitApplicationInitialData
        public override Task<entDDLData> GetPermitApplicationInitialData(Empty request, ServerCallContext context)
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
                    + "," + PermitApplicationConstants.PermitApplication.Purpose_of_application_id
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Purpose_Application", PermitApplicationConstants.PermitApplication.Purpose_of_application_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Recommond_For", PermitApplicationConstants.PermitApplication.recommended_for_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLWorkPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDL = lentDDL.RemoveOtherPermitType("DDLWorkPermitType");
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
        public override Task<entPermitApplicationSearch> CreateNewPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationSearch.GetProto());
        }

        #endregion

        #region SearchPermitApplication
        public override Task<entPermitApplicationSearchResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

                busPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busPermitApplicationSearchSet();
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearch.isortcolumn))
                {
                    lbusPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                if (DBInfo.iDBInfo.iUserInfo != null && !string.IsNullOrWhiteSpace(DBInfo.iDBInfo.iUserInfo.userLoginID))
                {
                    lbusPermitApplicationSearch.user_login_id = DBInfo.iDBInfo.iUserInfo.userLoginID;
                }
                lbusPermitApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusPermitApplicationSearch.assigned_date_from);

                lbusPermitApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusPermitApplicationSearch.assigned_date_to);

                lbusPermitApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusPermitApplicationSearch.payment_date_from);

                lbusPermitApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusPermitApplicationSearch.payment_date_to);

                lbusPermitApplicationSearch.payment_status = aentPermitApplicationSearch.PaymentStatus;

                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(lbusPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        //obj.color_code = blWorkflow.GetColorCodeBasedOnTAT(obj.total_tat_minutes, obj.completed_tat_minutes);
                        lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPermitApplicationSearchResult);
        }
        #endregion

        #region SaveWorkPermitApplicationDetails

        public override async Task<entPermitApplication> SaveWorkPermitApplicationDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.SaveWorkPermitApplicationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region ChangeWorkPermitApplicationRecommendation

        public override async Task<entPermitApplication> ChangeWorkPermitApplicationRecommendation(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.ChangeWorkPermitApplicationRecommendation();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region OpenPermitApplicationWithAllChilds

        public override async Task<entPermitApplication> OpenPermitApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenPermitApplicationWithAllChild(true);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationPrimaryApplicantDetails

        public override async Task<entPermitApplication> LoadPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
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

        public override async Task<entPermitApplication> LoadPermitApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDocuments();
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

        public override async Task<entPermitApplication> LoadPermitApplicationDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationDependentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationEmploymentDetails

        public override async Task<entPermitApplication> LoadPermitApplicationEmploymentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationEmploymentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationEmployerDetails

        public override async Task<entPermitApplication> LoadPermitApplicationEmployerDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationEmployerDetails();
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

        public override async Task<entPermitApplication> LoadPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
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

        #region LoadPermitApplicationBorderInformationDetails

        public override async Task<entPermitApplication> LoadPermitApplicationBorderInformationDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationBorderInformationDetails();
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

        public override async Task<entPermitApplication> LoadPermitApplicationRequiredInfoAppealDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
                    lblPermitApplication.LoadPermitApplicationRequiredInfoAppealDetails();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationOverSeasEmployerDetails

        public override async Task<entPermitApplication> LoadPermitApplicationOverSeasEmployerDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationOverSeasEmployerDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region PrintPermitLetter

        public override Task<entByteData> PrintPermitLetter(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region PrintRejectionLetter

        public override Task<entByteData> PrintRejectionLetter(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region PermitApplicationRecommendation

        #region CreateNewPermitApplicationRecommendation

        public override async Task<entPermitApplicationRecommendation> CreateNewPermitApplicationRecommendation(entPassingParam aentPassingParam, ServerCallContext aServerCallContext)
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

        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewPermitApplicationRecommendationOnhold(Empty request, ServerCallContext aServerCallContext)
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

        #region CreateNewPermitApplicationRecommendationApprovedOnCondition

        public override async Task<entPermitApplicationRecommendationConditionalApprove> CreateNewPermitApplicationRecommendationConditionalApprove(Empty request, ServerCallContext aServerCallContext)
        {
            busPermitApplicationRecommendationConditionalApprove lbusPermitApplicationRecommendationConditionalApprove = new busPermitApplicationRecommendationConditionalApprove();
            
            return await Task.FromResult(lbusPermitApplicationRecommendationConditionalApprove.GetProto());
        }

        #endregion

        #region LoadNextActionAndOfficerByRecommendationValue

        public override async Task<entPassingParam> LoadNextActionAndOfficerByRecommendationValue(entStringData request, ServerCallContext context)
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

        #region SavePermitApplicationRecommendation
        public override async Task<entPermitApplication> SavePermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation, ServerCallContext aServerCallContext)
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
                lblPermitApplication.OpenPermitApplicationWithAllChild(true);
                lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
                lblPermitApplication.LoadPermitApplicationRecommendationDetails(true);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SavePermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                    lblPermitApplication.SendEmailAfterTransact(lbusPermitApplication, lbusPermitApplicationRecommendation, lblPermitApplication);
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

        #region PermitApplicationRecommendationDocument

        #region DeletePermitApplicationRecommendationDocument

        public override Task<entPermitApplicationRecommendationDocumentList> DeletePermitApplicationRecommendationDocument(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            List<busPermitApplicationRecommendationDocument> llstbusPermitApplicationRecommendationDocument = new List<busPermitApplicationRecommendationDocument>();
            busPermitApplicationRecommendationDocument lbusPermitApplicationRecommendationDocument = new busPermitApplicationRecommendationDocument();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPermitApplicationRecommendationDocument.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_document_id = request.Data;
                    blPermitApplicationRecommendationDocument lblPermitApplicationRecommendationDocument = new blPermitApplicationRecommendationDocument(lbusPermitApplicationRecommendationDocument);
                    llstbusPermitApplicationRecommendationDocument = lblPermitApplicationRecommendationDocument.DeletePermitApplicationRecommendationDocument();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendationDocument.GetProto(llstbusPermitApplicationRecommendationDocument));
        }

        #endregion

        #endregion

        #endregion

        #region PermitApplicationAssignedOfficerHistory

        #region CheckWhetherLoggedinUserisHigherOfficer
        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficer(entLongData aentLongData, ServerCallContext aServerCallContext)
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
        public override Task<entPermitApplicationAssignedOfficerHistory> CreatePermitApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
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
        public override async Task<entPermitApplication> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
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
                lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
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
        public override async Task<entPermitApplication> SavePermitApplicationAssignedOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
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
        public override async Task<entPermitApplication> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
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
                lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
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

        #region PermitApplicationRecommondationCustomerResponceDocumentDetail


        #region OpenPermitApplicationRecommendationCustomerResponseDocumentDetail

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenPermitApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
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

        #region SavePermitApplicationRecommendationCustomerResponseDocumentDetail

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SavePermitApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail, ServerCallContext aServerCallContext)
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

        #region WorkPermit

        #region WorkPermitApplicationDocumentsDetail

        #region OpenWorkPermitApplicationDocumentsDetail

        public override Task<entWorkPermitApplicationDocumentsDetail> OpenWorkPermitApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentLongData.Data;
                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationDocumentsDetail.GetProto());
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
                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                    lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id = aentLongData.Data;
                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    lblWorkPermitApplicationDocumentsDetail.OpenWorkPermitApplicationDocumentsDetail();
                    byte[] ViewResult = lblWorkPermitApplicationDocumentsDetail.ViewWorkPermitApplicationDocument();
                    lentByteData.ContentType = lbusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentType;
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

        #region SaveWorkPermitApplicationDocumentsDetail

        public override Task<entWorkPermitApplicationDocumentsDetailList> SaveWorkPermitApplicationDocumentsDetail(entWorkPermitApplicationDocumentsDetail aentWorkPermitApplicationDocumentsDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();
            busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
            busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments=new busWorkPermitApplicationDocuments();  
            try
            {
                if (aentWorkPermitApplicationDocumentsDetail != null)
                {
                    lbusWorkPermitApplicationDocumentsDetail.GetBus(aentWorkPermitApplicationDocumentsDetail);
                    lbusWorkPermitApplicationDocumentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();

                    lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id = lbusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id;
                    blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(lbusWorkPermitApplicationDocuments);
                    lblWorkPermitApplicationDocuments.OpenWorkPermitAppDocuments();
                    if (lbusWorkPermitApplicationDocumentsDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblWorkPermitApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }

                    blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(lbusWorkPermitApplicationDocumentsDetail);
                    lstbusWorkPermitApplicationDocumentsDetail = lblWorkPermitApplicationDocumentsDetail.SaveWorkPermitApplicationDocumentsDetail();
                    if (lbusWorkPermitApplicationDocumentsDetail.errorMsgList == null || lbusWorkPermitApplicationDocumentsDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusWorkPermitApplicationDocumentsDetail.GetProto(lstbusWorkPermitApplicationDocumentsDetail));
        }

        #endregion

        #endregion

        #region WorkPermitPrimaryApplicantDetail

        #region SaveWorkPermitPrimaryApplicantDetail

        public override Task<entWorkPermitApplicationPrimaryApplicantDetail> SaveWorkPermitPrimaryApplicantDetail(entWorkPermitApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(request);
                    //lbusWorkPermitApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusWorkPermitApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blWorkPermitApplicationPrimaryApplicantDetail lblWorkPermitApplicationPrimaryApplicantDetail = new blWorkPermitApplicationPrimaryApplicantDetail(lbusWorkPermitApplicationPrimaryApplicantDetail);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblWorkPermitApplicationPrimaryApplicantDetail.SaveWorkPermitPrimaryApplicantDetail();
                    if (lbusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null || lbusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantDependentsDetail

        #region SaveWorkPermitApplicationPrimaryApplicantDependentsDetail

        public override Task<entPermitApplication> SaveWorkPermitApplicationPrimaryApplicantDependentsDetail(entWorkPermitApplicationPrimaryApplicantDependentsDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request != null)
                {
                    lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetBus(request);
                    //lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblPermitApplication.SaveWorkPermitApplicationPrimaryApplicantDependentsDetail(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                    if (lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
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

        #endregion

        #endregion

        #region UpdateStatusForPermitDetails

        public override async Task<entPermit> UpdateStatusForPermitDetails(entPermit aentPermit, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();

            busPermit lbusPermit = new busPermit();
            try
            {
                if (aentPermit != null)
                {
                    lbusPermit.GetBus(aentPermit);
                    lbusPermit.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blPermit lblPermit = new blPermit(lbusPermit);
                    lblPermit.UpdatePermit();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermit.GetProto());
        }

        #endregion

        #region DownloadWorkPermitSearchScreenResultData

        public override Task<entByteData> DownloadWorkPermitSearchScreenResultData(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                blPermitApplication lblPermitApplication = new blPermitApplication(new busPermitApplication());
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);
                lbusPermitApplicationSearch.PageNumber = 0;
                lbusPermitApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateWorkPrmitSearchResultsAsExcel(lbusPermitApplicationSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = ApplicationUtility.FileWrapper.file_type_excel;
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

        #region DownloadWorkPermitApplicationSearchScreenResultData

        public override Task<entByteData> DownloadWorkPermitApplicationSearchScreenResultData(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);
                lbusPermitApplicationSearch.PageNumber = 0;
                lbusPermitApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateWorkPrmitApplicationSearchResultsAsExcel(lbusPermitApplicationSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = ApplicationUtility.FileWrapper.file_type_excel;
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

        #region IBMS Integration

        public override Task<entGetActiveControversiallist> GetControversialList(entGetActiveControversiallistInput request, ServerCallContext context)
        {
            entGetActiveControversiallist lentGetActiveControversiallist = new entGetActiveControversiallist();
            try
            {
                if (request != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentGetActiveControversiallist = lInternalServiceLogic.GetControversialList(request);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentGetActiveControversiallist);
        }


        public override Task<entTravelhistory> GetTravelHistory(entTravelhistoryInput request, ServerCallContext context)
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();
            try
            {
                if (request != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentTravelhistory = lInternalServiceLogic.GetTravelHistory(request);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentTravelhistory);
        }

        public override Task<entLastTravelRecord> CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput, ServerCallContext context)
        {
            entLastTravelRecord lentLastTravelRecord = new entLastTravelRecord();
            try
            {
                if (aentLastTravelRecordInput != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentLastTravelRecord = lInternalServiceLogic.CheckifPersonLeftCountry(aentLastTravelRecordInput);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentLastTravelRecord);
        }

        public override Task<entGetListOfPassportInfo> GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput, ServerCallContext context)
        {
            entGetListOfPassportInfo lentGetListOfPassportInfo = new entGetListOfPassportInfo();
            try
            {
                if (aentGetListOfPassportInfoInput != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentGetListOfPassportInfo = lInternalServiceLogic.GetPassportList(aentGetListOfPassportInfoInput);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentGetListOfPassportInfo);
        }

        public override Task<entPermitInfo> GetPermitDetails(entPermitInfoInput aentPermitInfoInput, ServerCallContext context)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                if (aentPermitInfoInput != null)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentPermitInfo = lInternalServiceLogic.GetPermitDetails(aentPermitInfoInput);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPermitInfo);
        }

        //public override Task<entCreatePermit> CreatePermit(entCreatePermitInput request, ServerCallContext context)
        //{
        //    entCreatePermit lentCreatePermit = new entCreatePermit();
        //    try
        //    {
        //        if (request != null)
        //        {
        //            InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
        //            lentCreatePermit = lInternalServiceLogic.CreatePermit(request);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentCreatePermit);
        //}

        #endregion

        #region SearchScreenPermitApplication   

        public override Task<entPermitApplicationSearchResult> SearchScreenPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busPermitApplicationSearchScreen lbusPermitApplicationSearchScreen = new busPermitApplicationSearchScreen();
                lbusPermitApplicationSearchScreen.GetBus(aentPermitApplicationSearch);

                busPermitApplicationSearchScreenSet lbusPermitApplicationSearchScreenSet = new busPermitApplicationSearchScreenSet();
                busSearchResultSet<busPermitApplicationSearchScreenSet> result = new busSearchResultSet<busPermitApplicationSearchScreenSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearchScreen.isortcolumn))
                {
                    lbusPermitApplicationSearchScreen.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusPermitApplicationSearchScreen.Ascending = false;
                }
                lbusPermitApplicationSearchScreen.Ascending = false;
                // lbusPermitApplicationSearchScreen.SetAgentSourceId();

                lbusPermitApplicationSearchScreen.assigned_date_from = ApplicationWrapper.setFromDate(lbusPermitApplicationSearchScreen.assigned_date_from);

                lbusPermitApplicationSearchScreen.assigned_date_to = ApplicationWrapper.SetToDate(lbusPermitApplicationSearchScreen.assigned_date_to);

                result = blBase.SearchResultSetByPage<busPermitApplicationSearchScreenSet, busPermitApplicationSearchScreen>(lbusPermitApplicationSearchScreen);



                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region DeletePermitApplicationWithAllChilds

        public override async Task<entPermitApplication> DeletePermitApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.DeletePermitApplicationWithAllChilds();
                    if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region DownloadPermitApplicationSearchScreenResultData

        public override Task<entByteData> DownloadPermitApplicationSearchScreenResultData(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPermitApplicationSearchScreen lbusPermitApplicationSearchScreen = new busPermitApplicationSearchScreen();
                blPermitApplication lblPermitApplication = new blPermitApplication(new busPermitApplication());
                lbusPermitApplicationSearchScreen.GetBus(aentPermitApplicationSearch);
                lbusPermitApplicationSearchScreen.PageNumber = 0;
                lbusPermitApplicationSearchScreen.PageSize = 0;

                ApplicationWrapper.GeneratePrmitApplicationSearchResultsAsExcel(lbusPermitApplicationSearchScreen, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = ApplicationUtility.FileWrapper.file_type_excel;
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

        #region Save Employement position 

        public override Task<entWorkPermitApplicationPrimaryApplicantPositionDetail> SaveEmployementPositionDetail(entWorkPermitApplicationPrimaryApplicantPositionDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busWorkPermitApplicationPrimaryApplicantPositionDetail lbusWorkPermitApplicationPrimaryApplicantPositionDetail = new busWorkPermitApplicationPrimaryApplicantPositionDetail();
            try
            {
                if (request != null)
                {
                    lbusWorkPermitApplicationPrimaryApplicantPositionDetail.GetBus(request);
                    //lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusWorkPermitApplicationPrimaryApplicantPositionDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blWorkPermitApplicationPrimaryApplicantPositionDetail lblWorkPermitApplicationPrimaryApplicantPositionDetail = new blWorkPermitApplicationPrimaryApplicantPositionDetail(lbusWorkPermitApplicationPrimaryApplicantPositionDetail);
                    lblWorkPermitApplicationPrimaryApplicantPositionDetail.SaveEmployementPositionDetail(lbusWorkPermitApplicationPrimaryApplicantPositionDetail);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusWorkPermitApplicationPrimaryApplicantPositionDetail.GetProto());
        }

        #endregion

        #region Load Additional Info

        public override async Task<entPermitApplication> LoadPermitApplicationAdditonalInfoDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationAdditionalInfoDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region Get Previous Application List

        public override async Task<entPermitApplicationList> LoadPreviousApplication(entPreviousApplicationInput aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entPermitApplicationList lentPermitApplicationList = new entPermitApplicationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lentPermitApplicationList = lblPermitApplication.LoadPreviousApplication(aentPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lentPermitApplicationList);
        }

        #endregion


        public override async Task<entPermitApplication> LoadPermitApplicationPIUpliftDocumentDetails(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationPIUpliftDocumentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> RemoveValidationForAppealApplicationSubmit(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.RemoveValidationForAppealApplicationSubmit();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entStringData> ValidationForAppealApplicationSubmit(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entStringData lentStringData = new entStringData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lentStringData =lblPermitApplication.ValidationForAppealApplicationSubmit(request);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
    }
}
