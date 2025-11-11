using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;

using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using Galaxy.Common;
using InternalBusinessLogics;
using ApplicationUtility;

using CommonEntity;
using Microsoft.Identity.Client;

namespace StudyPermitApprovalService
{
    [Authorize]
    public class StudyPermitApprovalService : PermitApplicationEntityService.StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceBase
    {
        public StudyPermitApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region GetStudyPermitApplicationInitialData

        [AllowAnonymous]
        public override Task<entDDLData> GetStudyPermitApplicationInitialData(Empty request, ServerCallContext context)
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
                      + "," + PermitApplicationConstants.PermitApplication.Payment_Status
                     + "," + PermitApplicationConstants.PermitApplication.Nature_Of_Business_id;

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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfStudyPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlistForstudyPermit("DDLTypeOfStudyPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion

        #region CreateNewStudyPermitApplicationSearch


        [AllowAnonymous]
        public override Task<entStudyPermitApplicationSearch> CreateNewStudyPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {

            busStudyPermitApplicationSearch lbusStudyPermitApplicationSearch = new busStudyPermitApplicationSearch();
            try
            {
                lbusStudyPermitApplicationSearch = new busStudyPermitApplicationSearch();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusStudyPermitApplicationSearch.GetProto());

        }

        #endregion

        #region SearchStudyPermitApplication

        [AllowAnonymous]
        public override Task<entStudyPermitApplicationSearchResult> SearchStudyPermitApplication(entStudyPermitApplicationSearch aentStudyPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entStudyPermitApplicationSearchResult lentStudyPermitApplicationSearchResult = new entStudyPermitApplicationSearchResult();
            try
            {
                busStudyPermitApplicationSearch lbusStudyPermitApplicationSearch = new busStudyPermitApplicationSearch();
                lbusStudyPermitApplicationSearch.GetBus(aentStudyPermitApplicationSearch);

                busStudyPermitApplicationSearchSet lbusStudyPermitApplicationSearchSet = new busStudyPermitApplicationSearchSet();
                busSearchResultSet<busStudyPermitApplicationSearchSet> result = new busSearchResultSet<busStudyPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusStudyPermitApplicationSearch.isortcolumn))
                {
                    lbusStudyPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusStudyPermitApplicationSearch.Ascending = false;
                }

                lbusStudyPermitApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusStudyPermitApplicationSearch.assigned_date_from);

                lbusStudyPermitApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusStudyPermitApplicationSearch.assigned_date_to);

                lbusStudyPermitApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusStudyPermitApplicationSearch.payment_date_from);

                lbusStudyPermitApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusStudyPermitApplicationSearch.payment_date_to);

                result = blBase.SearchResultSetByPage<busStudyPermitApplicationSearchSet, busStudyPermitApplicationSearch>(lbusStudyPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentStudyPermitApplicationSearchResult.PlstentStudyPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentStudyPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentStudyPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentStudyPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentStudyPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region OpenStudyPermitApplication
        public override Task<entPermitApplication> OpenStudyPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                   lblStudyPermitApplication.OpenStudyPermitApplication();   
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenStudyPermitWithAllChilds(true);
                    lblPermitApplication.SetRejectedApplicationNUmber();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion  OpenStudyPermitApplication

        #region OpenStudyPermitApplicationDocumentsDetail 

        public override Task<entStudyPermitApplicationDocumentDetail> OpenStudyPermitApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id = aentLongData.Data;
                    blStudyPermitApplicationDocumentsDetail lblVisitorsVisaApplicationDocumentDetail = new blStudyPermitApplicationDocumentsDetail(lbusStudyPermitApplicationDocumentsDetail);
                    lblVisitorsVisaApplicationDocumentDetail.OpenStudyPermitApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationDocumentsDetail.GetProto());
        }

        #endregion

        #region SaveStudyPermitApplicationDocumentsDetail

        public override Task<entStudyPermitApplicationDocumentDetailList> SaveStudyPermitApplicationDocumentsDetail(entStudyPermitApplicationDocumentDetail aentStudyPermitApplicationDocumentDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();
            busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
            busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
            try
            {
                if (aentStudyPermitApplicationDocumentDetail != null)
                {
                    lbusStudyPermitApplicationDocumentsDetail.GetBus(aentStudyPermitApplicationDocumentDetail);
                    lbusStudyPermitApplicationDocumentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();


                    lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id = lbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_id;
                    blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(lbusStudyPermitApplicationDocuments);
                    lblStudyPermitApplicationDocuments.OpenStudyPermitAppDocuments();
                    if (lbusStudyPermitApplicationDocumentsDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblStudyPermitApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }

                    blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(lbusStudyPermitApplicationDocumentsDetail);
                    lstbusStudyPermitApplicationDocumentsDetail = lblStudyPermitApplicationDocumentsDetail.SaveStudyPermitApplicationDocumentsDetail();
                    if (lbusStudyPermitApplicationDocumentsDetail.errorMsgList == null || lbusStudyPermitApplicationDocumentsDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusStudyPermitApplicationDocumentsDetail.GetProto(lstbusStudyPermitApplicationDocumentsDetail));
        }

        #endregion

        #region LoadStudyPermitApplicantDocuments

        public override async Task<entPermitApplication> LoadStudyPermitApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadStudyPermitApplicantDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region DownloadStudyPermitApplicationSearch

        public override Task<entByteData> DownloadStudyPermitApplicationSearch(entStudyPermitApplicationSearch aentStudyPermitApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busStudyPermitApplicationSearch lbusStudyPermitApplicationSearch = new busStudyPermitApplicationSearch();
                lbusStudyPermitApplicationSearch.GetBus(aentStudyPermitApplicationSearch);
                lbusStudyPermitApplicationSearch.PageNumber = 0;
                lbusStudyPermitApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateStudyPermitApplicationSearchResultsAsExcel(lbusStudyPermitApplicationSearch, out string lFileName, out byte[] lbyte);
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

        #region PrintPermitLetter

        public override Task<entByteData> PrintPermitLetterForStudyPermit(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                   byte[] larray = lblPermitApplication.PrintPermitLetterForStudyPermit();
                    if (larray != null)
                    {
                        lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entByteData> PrintRejectionStudyPermit(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionStudyPermit();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }


            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region OpenStudyPermitApplicationPrimaryApplicantDependentsDetail
        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetails> OpenStudyPermitApplicationPrimaryApplicantDependentsDetail(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                    lblStudyPermitApplicationPrimaryApplicantDependentDetails.OpenStudyPermitApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }
        #endregion

        #region SaveStudyPermitApplicationPrimaryApplicantDependentsDetail

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetailsList> SaveStudyPermitApplicationPrimaryApplicantDependentsDetail(entStudyPermitApplicationPrimaryApplicantDependentDetails request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = lblStudyPermitApplicationPrimaryApplicantDependentDetails.SaveStudyPermitApplicationPrimaryApplicantDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDependentDetails, lbusStudyPermitApplicationPrimaryApplicantDependentDetails));
        }
        #endregion

        #region SaveStudyPemritApplicationPrimaryApplicantDetail

        public override Task<entStudyPermitApplicationPrimaryApplicantDetail> SaveStudyPemritApplicationPrimaryApplicantDetail(entStudyPermitApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busStudyPermitApplicationPrimaryApplicantDetail lbusStudyPermitApplicationPrimaryApplicantDetail = new busStudyPermitApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusStudyPermitApplicationPrimaryApplicantDetail.GetBus(request);
                    lbusStudyPermitApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusStudyPermitApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blStudyPermitApplicationPrimaryApplicantDetail lblVisitorsVisaApplicationPrimaryApplicantDetail = new blStudyPermitApplicationPrimaryApplicantDetail(lbusStudyPermitApplicationPrimaryApplicantDetail);
                   lblVisitorsVisaApplicationPrimaryApplicantDetail.SaveStudyPermitPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetails> LoadPrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            return base.LoadPrimaryApplicantDependentDetails(request, context);
        }

        public override Task<entPermitApplication> LoadStudyPermitApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadStudyPermitApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }


        public override Task<entPermitApplication> SaveStudyPermitApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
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

                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.OpenStudyPermitApplication();
                lblPermitApplication.OpenStudyPermitWithAllChilds(true);

                lblPermitApplication.LoadStudyPermitApplicationRecommendationDetails(true);
                lblPermitApplication.SaveStudyPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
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

        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforStudyPermit(entLongData request, ServerCallContext context)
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
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerstudyPermit();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }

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

        public override async Task<entPermitApplication> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.OpenStudyPermitApplication();


                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.LoadVisitorsVisaDetailsAfterOpen(true);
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
                lblPermitApplication.OpenStudyPermitApplicationWithAllChilds(true);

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

        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewStudyPermitPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenStudyPermitRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext context)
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveStudyPermitRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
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


       
    }
}
