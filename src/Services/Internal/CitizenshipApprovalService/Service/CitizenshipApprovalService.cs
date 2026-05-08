using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using ApplicationEntity;
using blCitizenshipApplicationDocumentDetail = InternalBusinessLogics.blCitizenshipApplicationDocumentDetail;
using blCitizenshipApplicationPrimaryApplicantDetail = InternalBusinessLogics.blCitizenshipApplicationPrimaryApplicantDetail;
using Newtonsoft.Json;
using Galaxy.Common;

namespace CitizenshipApprovalService
{
    public class CitizenshipApprovalService : CitizenshipApplicationEntityService.CitizenshipApprovalService.CitizenshipApprovalServiceBase
    {
        public CitizenshipApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        public override Task<entDDLData> GetCitizenshipApplicationInitialData(Empty request, ServerCallContext context)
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
                       + "," + PermitApplicationConstants.Citizenship.TypeofAssistancetocompleteapplication
                        + "," + PermitApplicationConstants.Citizenship.FormerCitizenthrough
                         + "," + PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship
                          + "," + PermitApplicationConstants.Citizenship.LanguageKnowledge
                           + "," + PermitApplicationConstants.Citizenship.CitizenshipAgeType
                            + "," + PermitApplicationConstants.Citizenship.CitizenshipSubtype
                             + "," + PermitApplicationConstants.Citizenship.Typeofcitizemshiploose
                               + "," + PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson
                                + "," + PermitApplicationConstants.Citizenship.InterviewScheduleSlotPicker
                               + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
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

                lentDDL = new entDDL().GetConfigValuesfromlistForCitizenship("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_TypeofAssistancetocompleteapplication", PermitApplicationConstants.Citizenship.TypeofAssistancetocompleteapplication, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_FormerCitizenthrough", PermitApplicationConstants.Citizenship.FormerCitizenthrough, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Proofofpreviouscitizenship", PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_LanguageKnowledge", PermitApplicationConstants.Citizenship.LanguageKnowledge, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_CitizenshipAgeType", PermitApplicationConstants.Citizenship.CitizenshipAgeType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_CitizenshipSubtype", PermitApplicationConstants.Citizenship.CitizenshipSubtype, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Typeofcitizemshiploose", PermitApplicationConstants.Citizenship.Typeofcitizemshiploose, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_citizemshipAuthorizedPerson", PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCitizenshipStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);



                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInterviewScheduleSlotPicker", PermitApplicationConstants.Citizenship.InterviewScheduleSlotPicker, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        [AllowAnonymous]
        public override Task<entCitizenshipApplicationSearch> CreateNewCitizenshipApplicationSearch(Empty request, ServerCallContext context)
        {
            busCitizenshipApplicationSearch lbusCitizenshipApplicationSearch = new busCitizenshipApplicationSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ApplicationUtility.ApplicationWrapper.ReThrowException(ex);
            }
            return Task.FromResult(lbusCitizenshipApplicationSearch.GetProto());
        }

        [AllowAnonymous]
        public override Task<entCitizenshipApplicationSearchResult> SearchCitizenshipApplication(entCitizenshipApplicationSearch request, ServerCallContext context)
        {
            entCitizenshipApplicationSearchResult lentCitizenshipApplicationSearchResult = new entCitizenshipApplicationSearchResult();
            try
            {
                busCitizenshipApplicationSearch lbusCitizenshipApplicationSearch = new busCitizenshipApplicationSearch();
                lbusCitizenshipApplicationSearch.GetBus(request);

                busCitizenshipApplicationSearchSet lbusCitizenshipApplicationSearchSet = new busCitizenshipApplicationSearchSet();
                busSearchResultSet<busCitizenshipApplicationSearchSet> result = new busSearchResultSet<busCitizenshipApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusCitizenshipApplicationSearch.isortcolumn))
                {
                    lbusCitizenshipApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusCitizenshipApplicationSearch.Ascending = false;
                }

                lbusCitizenshipApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusCitizenshipApplicationSearch.assigned_date_from);
                lbusCitizenshipApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusCitizenshipApplicationSearch.assigned_date_to);
                lbusCitizenshipApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusCitizenshipApplicationSearch.payment_date_from);
                lbusCitizenshipApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusCitizenshipApplicationSearch.payment_date_to);
                lbusCitizenshipApplicationSearch.start_date_from = ApplicationWrapper.setFromDate(lbusCitizenshipApplicationSearch.start_date_from);
                lbusCitizenshipApplicationSearch.start_date_to = ApplicationWrapper.SetToDate(lbusCitizenshipApplicationSearch.start_date_to);

                result = blBase.SearchResultSetByPage<busCitizenshipApplicationSearchSet, busCitizenshipApplicationSearch>(lbusCitizenshipApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentCitizenshipApplicationSearchResult.PlstentCitizenshipApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentCitizenshipApplicationSearchResult.TotalCount = result.TotalCount;
                    lentCitizenshipApplicationSearchResult.PageNumber = result.PageNumber;
                    lentCitizenshipApplicationSearchResult.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                ApplicationUtility.ApplicationWrapper.ReThrowException(ex);
            }
            return Task.FromResult(lentCitizenshipApplicationSearchResult);
        }

        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.SubmitCitizenshipApplication();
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

        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                    lblCitizenshipApplication.OpenCitizenshipPermitApplication();

                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenCitizenshipWithAllChilds(true);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantDetail> SaveCitizenshipApplicationPrimaryApplicantDetail(entCitizenshipApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busCitizenshipApplicationPrimaryApplicantDetail lbusCitizenshipApplicationPrimaryApplicantDetail = new busCitizenshipApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusCitizenshipApplicationPrimaryApplicantDetail.GetBus(request);
                    lbusCitizenshipApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusCitizenshipApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    InternalBusinessLogics.blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new InternalBusinessLogics.blCitizenshipApplicationPrimaryApplicantDetail(lbusCitizenshipApplicationPrimaryApplicantDetail);
                    lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantDetail.GetProto());
        }


        public override Task<entCitizenshipApplicationDocumentDetail> OpenCitizenshipApplicationDocumentsDetail(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id = request.Data;
                    blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(lbusCitizenshipApplicationDocumentDetail);
                    lblCitizenshipApplicationDocumentDetail.OpenCitizenshipAppDocumentDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationDocumentDetail.GetProto());
        }

        public override Task<entCitizenshipApplicationDocumentDetailList> SaveCitizenshipApplicationDocumentsDetail(entCitizenshipApplicationDocumentDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
            busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
            busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            try
            {
                if (request != null)
                {
                    lbusCitizenshipApplicationDocumentDetail.GetBus(request);
                    lbusCitizenshipApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();

                    lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id = lbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id;
                    InternalBusinessLogics.blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new InternalBusinessLogics.blCitizenshipApplicationDocuments(lbusCitizenshipApplicationDocuments);
                    lblCitizenshipApplicationDocuments.OpenCitizenshipAppDocuments();
                    if (lbusCitizenshipApplicationDocumentDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblCitizenshipApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }


                    blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(lbusCitizenshipApplicationDocumentDetail);
                    lstbusCitizenshipApplicationDocumentDetail = lblCitizenshipApplicationDocumentDetail.SaveCitizenshipApplicationDocumentsDetail();
                    if (lbusCitizenshipApplicationDocumentDetail.errorMsgList == null || lbusCitizenshipApplicationDocumentDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusCitizenshipApplicationDocumentDetail.GetProto(lstbusCitizenshipApplicationDocumentDetail, lbusCitizenshipApplicationDocumentDetail));
        }

        public override Task<entPermitApplication> LoadCitizenshipApplicantDocuments(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadcitizenshipApplicantDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entByteData> DownloadCitizenshipApplicationSearch(entCitizenshipApplicationSearch request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busCitizenshipApplicationSearch lbusCitizenshipApplicationSearch = new busCitizenshipApplicationSearch();
                lbusCitizenshipApplicationSearch.GetBus(request);
                lbusCitizenshipApplicationSearch.PageNumber = 0;
                lbusCitizenshipApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateCitizenshipApplicationSearchResultsAsExcel(lbusCitizenshipApplicationSearch, out string lFileName, out byte[] lbyte);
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


        public override Task<entPermitApplication> LoadCitizenshipApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadCitizenshipApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SaveCitizenshipApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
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
                InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                lblPermitApplication.OpenCitizenshipWithAllChilds(true);


                lblPermitApplication.LoadCitizenshipApplicationRecommendationDetails(true);
                lblPermitApplication.SavecitizenshipApplicationRecommendation(lbusPermitApplicationRecommendation);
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

        public override async Task<entPassingParam> LoadNextActionAndOfficerByRecommendationValue(entStringData request, ServerCallContext context)
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                    lbusPermitApplicationRecommendation.idoBase.recommendation_value = request.Data;
                    InternalBusinessLogics.blPermitApplicationRecommendation lblPermitApplicationRecommendation = new InternalBusinessLogics.blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                    lentPassingParam = lblPermitApplicationRecommendation.LoadCitizenshipNextActionAndOfficerByRecommendationValue();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lentPassingParam);
        }

        public override Task<entPermitApplicationRecommendationOnhold> CreateNewCitizenshipApplicationRecommendationOnhold(Empty request, ServerCallContext context)
        {
            busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = new busPermitApplicationRecommendationOnhold();
            try
            {
                InternalBusinessLogics.blPermitApplicationRecommendationOnhold lblPermitApplicationRecommendationOnhold = new InternalBusinessLogics.blPermitApplicationRecommendationOnhold(lbusPermitApplicationRecommendationOnhold);
                lblPermitApplicationRecommendationOnhold.CreateNewPermitApplicationRecommendationOnhold();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendationOnhold.GetProto());
        }

        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforCitizenship(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPermitApplicationAssignedOfficerHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id = request.Data;
                    InternalBusinessLogics.blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new InternalBusinessLogics.blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerCitizenship();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }

        public override Task<entPermitApplication> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                lblPermitApplication.OpenCitizenshipWithAllChilds(true);
                lblPermitApplication.SaveCitizenshipApplicationHigherOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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

        public override Task<entPermitApplication> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;

                InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.OpenCitizenshipPermitApplication();

                InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenCitizenshipWithAllChilds(true);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SaveCitizenshipApplicationAssignedOfficerSelfAssign(lbusPermitApplicationAssignedOfficerHistory);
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenCitizenshipRecommendationCustomerResponseDocumentDetail(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id = request.Data;
                    InternalBusinessLogics.blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new InternalBusinessLogics.blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
                    lblPermitApplicationRecommendationCustomerResponseDocumentDetail.OpenPermitApplicationRecommendationCustomerResponseDocumentDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.GetProto());
        }

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveCitizenshipRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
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
                    InternalBusinessLogics.blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new InternalBusinessLogics.blPermitApplicationRecommendationCustomerResponseDocumentDetail(lbusPermitApplicationRecommendationCustomerResponseDocumentDetail);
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


        public override Task<entByteData> PrintcitizenshipRejectionLetter(entLongData request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();

                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintCitizenshipRejectionLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDDLData> LoadInterviewSlotTimeBasedOnDate(entStringData request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                if (request.Data != null)
                {
                    entDDL lentDDL = new entDDL().LoadInterviewSlotTimeBasedOnDate("LoadInterviewSlotTimeBasedOnDate", request.Data);
                    lentDDLData.Data.Add(lentDDL);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entPermitApplication> UploadCitizenshipCertificate(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.UploadCitizenshipCertificate();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> DeleteCitizenshipCertificate(entCitizenshipCertificateDelete request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null && request.CertificateDocumentId > 0)
                {
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusPermitApplication.idoBase.permit_application_id = request.PermitApplicationId;
                    InternalBusinessLogics.blCitizenshipApplication lblCitizenshipApplication = new InternalBusinessLogics.blCitizenshipApplication(lbusPermitApplication);
                    lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                    lblCitizenshipApplication.DeleteCitizenshipCertificate();
                    lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
    }
}
