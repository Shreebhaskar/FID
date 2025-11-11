using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using CommonEntity;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;

namespace ResidencePermitApprovalService
{

    [Authorize]
    public class ResidencePermitApprovalService : ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceBase
    {
        public ResidencePermitApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
        #region GetResidentPermitApplicationInitialData
        public override Task<entDDLData> GetResidentPermitApplicationInitialData(Empty request, ServerCallContext context)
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
                     + "," + PermitApplicationConstants.PermitApplication.Type_Of_Business_id
                     + "," + PermitApplicationConstants.PermitApplication.Nature_Of_Business_id
                     + "," + PermitApplicationConstants.ResidentPermit.LegalstatusType
                      + "," + PermitApplicationConstants.PermitApplication.Payment_Status
                      + "," + PermitApplicationConstants.ResidentPermit.Special_purpose;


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

                lentDDL = new entDDL().GetConfigValuesfromlistForrResidentPermit("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Special_Purpose_Types", PermitApplicationConstants.ResidentPermit.Special_purpose, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_LegalstatusType", PermitApplicationConstants.ResidentPermit.LegalstatusType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewResidentPermitApplicationSearch
        public override Task<entResidentPermitApplicationSearch> CreateNewResidentPermitApplicationSearch(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationSearch lbusResidentPermitApplicationSearch = new busResidentPermitApplicationSearch();
            try
            {
                lbusResidentPermitApplicationSearch = new busResidentPermitApplicationSearch();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusResidentPermitApplicationSearch.GetProto());
        }
        #endregion

        #region SearchResidentPermitApplication
        public override Task<entResidentPermitApplicationSearchResult> SearchResidentPermitApplication(entResidentPermitApplicationSearch request, ServerCallContext context)
        {
            entResidentPermitApplicationSearchResult lentResidentPermitApplicationSearchResult = new entResidentPermitApplicationSearchResult();
            try
            {
                busResidentPermitApplicationSearch lbusResidentPermitApplicationSearch = new busResidentPermitApplicationSearch();
                lbusResidentPermitApplicationSearch.GetBus(request);

                busResidentPermitApplicationSearchSet lbusResidentPermitApplicationSearchSet = new busResidentPermitApplicationSearchSet();
                busSearchResultSet<busResidentPermitApplicationSearchSet> result = new busSearchResultSet<busResidentPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusResidentPermitApplicationSearch.isortcolumn))
                {
                    lbusResidentPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusResidentPermitApplicationSearch.Ascending = false;
                }

                lbusResidentPermitApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusResidentPermitApplicationSearch.assigned_date_from);

                lbusResidentPermitApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusResidentPermitApplicationSearch.assigned_date_to);

                lbusResidentPermitApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusResidentPermitApplicationSearch.payment_date_from);

                lbusResidentPermitApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusResidentPermitApplicationSearch.payment_date_to);

                result = blBase.SearchResultSetByPage<busResidentPermitApplicationSearchSet, busResidentPermitApplicationSearch>(lbusResidentPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentResidentPermitApplicationSearchResult.PlstentResidentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentResidentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentResidentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentResidentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentResidentPermitApplicationSearchResult);
        }
        #endregion

        #region OpenResidentPermitApplication
        public override Task<entPermitApplication> OpenResidentPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;

                    blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                    lblResidentPermitApplication.OpenResidentPermitApplication();

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenResidentPermitWithAllChilds(true);
                    lblPermitApplication.SetRejectedApplicationNUmber();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SavePermitApplicationBasedOnStepNumber
        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();

                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                lblResidentPermitApplication.SaveResidentPermitApplication();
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

        #region LoadResidentPermitApplicantDocuments
        public override async Task<entPermitApplication> LoadResidentPermitApplicantDocuments(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadResidentPermitApplicantDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SaveResidentPermitApplicationDocumentsDetail
        public override Task<entResidentPermitApplicationDocumentDetailList> SaveResidentPermitApplicationDocumentsDetail(entResidentPermitApplicationDocumentDetail aentResidentPermitApplicationDocumentDetail, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();
            busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
            busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
            try
            {
                if (aentResidentPermitApplicationDocumentDetail != null)
                {
                    lbusResidentPermitApplicationDocumentDetail.GetBus(aentResidentPermitApplicationDocumentDetail);
                    lbusResidentPermitApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();

                    lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id = lbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_id;
                    blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(lbusResidentPermitApplicationDocuments);
                    lblResidentPermitApplicationDocuments.OpenResidentPermitAppDocuments();
                    if (lbusResidentPermitApplicationDocumentDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblResidentPermitApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }

                    blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(lbusResidentPermitApplicationDocumentDetail);
                    lstbusResidentPermitApplicationDocumentDetail = lblResidentPermitApplicationDocumentDetail.SaveResidentPermitApplicationDocumentDetail();

                    if (lbusResidentPermitApplicationDocumentDetail.errorMsgList == null || lbusResidentPermitApplicationDocumentDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusResidentPermitApplicationDocumentDetail.GetProto(lstbusResidentPermitApplicationDocumentDetail));
        }
        #endregion

        #region OpenResidentPermitApplicationDocumentsDetail
        public override Task<entResidentPermitApplicationDocumentDetail> OpenResidentPermitApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id = aentLongData.Data;
                    blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(lbusResidentPermitApplicationDocumentDetail);
                    lblResidentPermitApplicationDocumentDetail.OpenResidentPermitApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationDocumentDetail.GetProto());
        }
        #endregion

        #region DownloadResidentPermitApplicationSearch
        public override Task<entByteData> DownloadResidentPermitApplicationSearch(entResidentPermitApplicationSearch request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busResidentPermitApplicationSearch lbusResidentPermitApplicationSearch = new busResidentPermitApplicationSearch();
                lbusResidentPermitApplicationSearch.GetBus(request);
                lbusResidentPermitApplicationSearch.PageNumber = 0;
                lbusResidentPermitApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateResidentPermitApplicationSearchResultsAsExcel(lbusResidentPermitApplicationSearch, out string lFileName, out byte[] lbyte);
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

        #region CheckWhetherLoggedinUserisHigherOfficerforResidentPermit
        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforResidentPermit(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPermitApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id = request.Data;
                    blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerResidentPermit(); //Residentpermit need to change resident permit
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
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

        #region SavePermitApplicationAssignedOfficerSelfAssign
        public override async Task<entPermitApplication> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                lblResidentPermitApplication.OpenResidentPermitApplication();


                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.LoadresidentPermitDetailsAfterOpen(true);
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

        #region SavePermitApplicationHigherOfficerManualAssign
        public override async Task<entPermitApplication> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenResidentPermitWithAllChilds(true);

                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SaveVisitorsPermitApplicationHigherOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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

        #region LoadResidentPermitApplicationRecommendationDetails
        public override Task<entPermitApplication> LoadResidentPermitApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadResidentPermitApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SaveResidentPermitApplicationRecommendation
        public override Task<entPermitApplication> SaveResidentPermitApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                lbusPermitApplicationRecommendation.GetBus(request);
                lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationRecommendation.idoBase.permit_application_id;
                InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);

                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                lblResidentPermitApplication.OpenResidentPermitApplication();
                lblPermitApplication.OpenResidentPermitWithAllChilds(true);

                lblPermitApplication.LoadResidentPermitApplicationRecommendationDetails(true);
                lblPermitApplication.SaveResidentPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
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

        #region CreateNewResidentPermitPermitApplicationRecommendationOnhold
        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewResidentPermitPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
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

        #region OpenResidentPermitRecommendationCustomerResponseDocumentDetail
        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenResidentPermitRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext context)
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

        #region SaveResidentPermitRecommendationCustomerResponseDocumentDetail
        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveResidentPermitRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
            try
            {
                if (request != null)
                {
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetBus(request);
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

        #region OpenResidentPermitApplicationPrimaryApplicantDependentsDetail
        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetails> OpenResidentPermitApplicationPrimaryApplicantDependentsDetail(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                    lblResidentPermitApplicationPrimaryApplicantDependentDetails.OpenResidentPermitApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }
        #endregion

        #region SaveResidentPermitApplicationPrimaryApplicantDependentsDetail

        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetailsList> SaveResidentPermitApplicationPrimaryApplicantDependentsDetail(entResidentPermitApplicationPrimaryApplicantDependentDetails request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                  ApplicationWrapper.SetUserInfo();
                lbusResidentPermitApplicationPrimaryApplicantDependentDetails.userInfo = DBInfo.iDBInfo.iUserInfo;
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = lblResidentPermitApplicationPrimaryApplicantDependentDetails.SaveResidentPermitApplicationPrimaryApplicantDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantDependentDetails, lbusResidentPermitApplicationPrimaryApplicantDependentDetails));
        }
        #endregion

        #region LoadPermitApplicationDependentDetails

        public override async Task<entPermitApplication> LoadResidentPermitApplicationDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadResidentPermitApplicationDependentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region SaveResidentPemritApplicationPrimaryApplicantDetail

        public override Task<entResidentPermitApplicationPrimaryApplicantDetail> SaveResidentPemritApplicationPrimaryApplicantDetail(entResidentPermitApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busResidentPermitApplicationPrimaryApplicantDetail lbusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusResidentPermitApplicationPrimaryApplicantDetail.GetBus(request);
                    lbusResidentPermitApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusResidentPermitApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blResidentPermitApplicationPrimaryApplicantDetail lblVisitorsVisaApplicationPrimaryApplicantDetail = new blResidentPermitApplicationPrimaryApplicantDetail(lbusResidentPermitApplicationPrimaryApplicantDetail);
                    lblVisitorsVisaApplicationPrimaryApplicantDetail.SaveResidentPermitPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        #region LoadResidentPermitApplicationPrimaryApplicantDetails

        public override async Task<entPermitApplication> LoadResidentPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadResidentPermitApplicationPrimaryApplicantDetails();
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
