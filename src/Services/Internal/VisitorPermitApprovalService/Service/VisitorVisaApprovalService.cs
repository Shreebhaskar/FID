using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;

using InternalBusinessLogics;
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

namespace VisitorPermitApprovalService
{
    [Authorize]
    public class VisitorsVisaApprovalService  : VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceBase
    {
        public VisitorsVisaApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
        #region  InitialData
        [AllowAnonymous]
        public override Task<entDDLData> GetVisitorVisaApplicationInitialData(Empty request, ServerCallContext context)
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
                  + "," + PermitApplicationConstants.PermitApplication.Applicant_type_id
                  + "," + PermitApplicationConstants.PermitApplication.remuneration_id
                  + "," + PermitApplicationConstants.PermitApplication.allowance_id
                  + "," + EmployerConstants.Employer.industry_type_id
                  + "," + MasterConstants.Address.Province_Id
                  + "," + MasterConstants.Address.Island_Id
                  + "," + MasterConstants.Address.Tikina_Id
                  + "," + MasterConstants.Address.City_or_Village_Id
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaEntryType
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsHolidayVisaSubType
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.ReasonsforVisitorVisaPermitExtension
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaPermitExtensionFinancialSupport
                  + "," + PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaExtensionFinancialSupporttype
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.natureofvisitorsvisagroup
                   + "," + PermitApplicationConstants.VisitorsVisaApplication.ResultofPreviousAppliedVisitorVisa
                       + "," + PermitApplicationConstants.PermitApplication.permit_status_id
                       + "," + PermitApplicationConstants.VisitorsVisaApplication.Staytypeinfiji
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

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisa("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesForVisitorsVisaExtensionPermitType("DDLVisitorsVisaExtensionPermitType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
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

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorsVisaEntryType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaEntryType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisaHoliday("DDLVisitorsHolidayVisaType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLHolidayVisaSubType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsHolidayVisaSubType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForVisitorsVisaBussiness("DDLVisitorsBusinessVisaType", PermitApplicationConstants.VisitorsVisaApplication.VisitorsVisaType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicantType", PermitApplicationConstants.PermitApplication.Applicant_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLResultofPreviousAppliedVisitorVisaType", PermitApplicationConstants.VisitorsVisaApplication.ResultofPreviousAppliedVisitorVisa, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLReasonsforVisitorVisaPermitExtension", PermitApplicationConstants.VisitorsVisaApplication.ReasonsforVisitorVisaPermitExtension, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorVisaPermitExtensionFinancialSupport", PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaPermitExtensionFinancialSupport, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLVisitorVisaExtensionFinancialSupporttype", PermitApplicationConstants.VisitorsVisaApplication.VisitorVisaExtensionFinancialSupporttype, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLnatureofvisitorsvisagroup", PermitApplicationConstants.VisitorsVisaApplication.natureofvisitorsvisagroup, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitStatus", PermitApplicationConstants.PermitApplication.permit_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStaytypeinfiji", PermitApplicationConstants.VisitorsVisaApplication.Staytypeinfiji, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion

        public override Task<entVisitorsVisaApplicationSearch> CreateNewVisitorVisaApplicationSearch(Empty request, ServerCallContext context)
        {
            busVisitorsVisaApplicationSearch lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
            try
            {
                lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationSearch.GetProto());
        }

        public override Task<entVisitorsVisaApplicationSearchResult> SearchVisitorVisaApplication(entVisitorsVisaApplicationSearch aentVisitorsVisaApplicationSearch, ServerCallContext context)
        {
            entVisitorsVisaApplicationSearchResult lentVisitorsVisaApplicationSearchResult = new entVisitorsVisaApplicationSearchResult();
            try
            {
                busVisitorsVisaApplicationSearch lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
                lbusVisitorsVisaApplicationSearch.GetBus(aentVisitorsVisaApplicationSearch);

                busVisitorsVisaApplicationSearchSet lbusVisitorsVisaApplicationSearchSet = new busVisitorsVisaApplicationSearchSet();
                busSearchResultSet<busVisitorsVisaApplicationSearchSet> result = new busSearchResultSet<busVisitorsVisaApplicationSearchSet>();

                if (lbusVisitorsVisaApplicationSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusVisitorsVisaApplicationSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusVisitorsVisaApplicationSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusVisitorsVisaApplicationSearch.permit_type_value = string.Empty;
                }

                if (string.IsNullOrEmpty(lbusVisitorsVisaApplicationSearch.isortcolumn))
                {
                    lbusVisitorsVisaApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
                    lbusVisitorsVisaApplicationSearch.Ascending = false;
                }

                lbusVisitorsVisaApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusVisitorsVisaApplicationSearch.assigned_date_from);

                lbusVisitorsVisaApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusVisitorsVisaApplicationSearch.assigned_date_to);

                lbusVisitorsVisaApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusVisitorsVisaApplicationSearch.payment_date_from);

                lbusVisitorsVisaApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusVisitorsVisaApplicationSearch.payment_date_to);

                result = blBase.SearchResultSetByPage<busVisitorsVisaApplicationSearchSet, busVisitorsVisaApplicationSearch>(lbusVisitorsVisaApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentVisitorsVisaApplicationSearchResult.PlstentVisitorsVisaApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentVisitorsVisaApplicationSearchResult.TotalCount = result.TotalCount;
                    lentVisitorsVisaApplicationSearchResult.PageNumber = result.PageNumber;
                    lentVisitorsVisaApplicationSearchResult.PageSize = result.PageSize;
                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentVisitorsVisaApplicationSearchResult);
        }

        public override Task<entPermitApplication> OpenVisitorVisaApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                    lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadVisitorsVisaDetailsAfterOpen(true);
                    lblPermitApplication.SetRejectedApplicationNUmber();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> LoadVisitorsVisaApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadVisitorsVisaPermitApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SaveVisitorsVisaApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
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
                lblVisitorsVisaApplication.OpenVisitorVisaApplication();

                lblPermitApplication.OpenVisitorsVisaApplicationWithAllChilds(true);


                lblPermitApplication.LoadVisitorsVisaPermitApplicationRecommendationDetails(true);
                lblPermitApplication.SavePermitApplicationRecommendations(lbusPermitApplicationRecommendation);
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

        #region OpenVisitorsVisaApplicationDocumentsDetail 

        public override Task<entVisitorsVisaApplicationDocumentDetail> OpenVisitorsVisaApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id = aentLongData.Data;
                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(lbusVisitorsVisaApplicationDocumentDetail);
                    lblVisitorsVisaApplicationDocumentDetail.OpenVisitorsVisaApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationDocumentDetail.GetProto());
        }

        #endregion


        #region SaveVisitorsVisaApplicationDocumentsDetail

        public override Task<entVisitorsVisaApplicationDocumentDetailList> SaveVisitorsVisaApplicationDocumentsDetail(entVisitorsVisaApplicationDocumentDetail aentVisitorsVisaApplicationDocumentDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail = new List<busVisitorsVisaApplicationDocumentDetail>();
            busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
            busVisitorsVisaApplicationDocuments lbusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            try
            {
                if (aentVisitorsVisaApplicationDocumentDetail != null)
                {
                    lbusVisitorsVisaApplicationDocumentDetail.GetBus(aentVisitorsVisaApplicationDocumentDetail);
                    lbusVisitorsVisaApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();


                    lbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id = lbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id;
                    blVisitorsVisaApplicationDocuments lblVisitorsVisaApplicationDocuments = new blVisitorsVisaApplicationDocuments(lbusVisitorsVisaApplicationDocuments);
                    lblVisitorsVisaApplicationDocuments.OpenVisitorsVisaAppDocuments();
                    if (lbusVisitorsVisaApplicationDocumentDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblVisitorsVisaApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }
                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(lbusVisitorsVisaApplicationDocumentDetail);
                    lstbusVisitorsVisaApplicationDocumentDetail = lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentsDetail();
                    if (lbusVisitorsVisaApplicationDocumentDetail.errorMsgList == null || lbusVisitorsVisaApplicationDocumentDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusVisitorsVisaApplicationDocumentDetail.GetProto(lstbusVisitorsVisaApplicationDocumentDetail));
        }

        #endregion


        #region LoadVisitorsVisaApplicantDocuments

        public override async Task<entPermitApplication> LoadVisitorsVisaApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadVisitorsVisaApplicantDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region DownloadVisitorsVisaApplicationSearch

        public override Task<entByteData> DownloadVisitorsVisaApplicationSearch(entVisitorsVisaApplicationSearch aentVisitorsVisaApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busVisitorsVisaApplicationSearch lbusVisitorsVisaApplicationSearch = new busVisitorsVisaApplicationSearch();
                lbusVisitorsVisaApplicationSearch.GetBus(aentVisitorsVisaApplicationSearch);
                lbusVisitorsVisaApplicationSearch.PageNumber = 0;
                lbusVisitorsVisaApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateVisitorVisaApplicationSearchResultsAsExcel(lbusVisitorsVisaApplicationSearch, out string lFileName, out byte[] lbyte);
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

        #region PrintPermitLetter

        public override Task<entByteData> PrintPermitLetterForVisitorsVisa(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetterForVisitorsVisa();
                    if(larray != null)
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

        public override Task<entByteData> PrintRejectionVisitorsVisa(entLongData request, ServerCallContext context) //inter
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionVisitorsVisa();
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


        public override Task<entVisitorsVisaApplicationPrimaryApplicantDependentsDetail> OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData request, ServerCallContext context)
        {
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request.Data > 0)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id = request.Data;
                    blVisitorsVisaApplicationPrimaryApplicantDependentsDetail lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                    lblVisitorsVisaApplicationPrimaryApplicantDependentsDetail.OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetProto());
        }


        #region SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail

        public override Task<entPermitApplication> SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busVisitorsVisaApplicationPrimaryApplicantDependentsDetail lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request != null)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.GetBus(request);
                    //lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail(lbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion


        #region SaveVisitorsVisaApplicationPrimaryApplicantDetail

        public override Task<entVisitorsVisaApplicationPrimaryApplicantDetail> SaveVisitorsVisaApplicationPrimaryApplicantDetail(entVisitorsVisaApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busVisitorsVisaApplicationPrimaryApplicantDetail lbusVisitorsVisaApplicationPrimaryApplicantDetail = new busVisitorsVisaApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusVisitorsVisaApplicationPrimaryApplicantDetail.GetBus(request);
                    //lbusVisitorsVisaApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusVisitorsVisaApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blVisitorsVisaApplicationPrimaryApplicantDetail lblVisitorsVisaApplicationPrimaryApplicantDetail = new blVisitorsVisaApplicationPrimaryApplicantDetail(lbusVisitorsVisaApplicationPrimaryApplicantDetail);
                    lblVisitorsVisaApplicationPrimaryApplicantDetail.SaveVisitorsVisaPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisitorsVisaApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion




        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewVisitorsPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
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


        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforVisitorsVisa(entLongData aentLongData, ServerCallContext context)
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
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerVisitorsVisa();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }


        public override async Task<entPermitApplication> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext context)
        {

            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblVisitorsVisaApplication.LoadVisitorsVisaDetailsAfterOpen(true);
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

        public override async Task<entPermitApplication> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenVisitorsVisaApplicationWithAllChilds(true);
                //lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext context)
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

        #region Visa Change In Details

        public override Task<entVisaSearch> CreateNewVisaSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entVisaSearch());
        }

        public override Task<entVisaSearchResult> SearchVisa(entVisaSearch request, ServerCallContext context)
        {
            busVisaSearch lbusVisaSearch = new busVisaSearch();
            busSearchResultSet<busVisaSearchResultSet> SearchResult = new busSearchResultSet<busVisaSearchResultSet>();
            try
            {
                lbusVisaSearch.GetBus(request);
                SearchResult = blBase.SearchResultSetByPage<busVisaSearchResultSet, busVisaSearch>(lbusVisaSearch);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busVisaSearchResult().GetProto(SearchResult));
        }

        public override Task<entVisa> OpenVisa(entLongData request, ServerCallContext context)
        {
            busVisa lbusVisa = new busVisa();
            try
            {
                lbusVisa.idoBase.visa_id = request.Data;
                blVisa lblVisa = new blVisa(lbusVisa);
                lblVisa.LoadPermitAndChild();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusVisa.GetProto());
        }


        public override Task<entByteData> DownloadVisaSearchResultAsExcel(entVisaSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            busVisaSearch lbusVisaSearch = new busVisaSearch();

            try
            {
                lbusVisaSearch.GetBus(request);
                ApplicationWrapper.GenerateVisitorsVisaSearchResultAsExcel(lbusVisaSearch, out string lFileName, out byte[] lbyte);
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

        public override Task<entVisaChangeRequest> CreateNewVisaChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busVisaChangeRequest lbusVisaChangeRequest = new busVisaChangeRequest();
            try
            {
                lbusVisaChangeRequest.idoBase.visa_id = request.Data;
                new blVisaChangeRequest(lbusVisaChangeRequest).CreateNewVisaChangeRequest();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisaChangeRequest.GetProto());
        }

        public override Task<entVisaChangeRequest> OpenVisaChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busVisaChangeRequest lbusVisaChangeRequest = new busVisaChangeRequest();
            try
            {
                if(request.Data > 0)
                {
                    lbusVisaChangeRequest.idoBase.visa_change_request_id = request.Data;
                    new blVisaChangeRequest(lbusVisaChangeRequest).OpenVisaChangeRequest();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisaChangeRequest.GetProto());
        }

        public override Task<entVisaChangeRequest> SaveVisaChangeRequest(entVisaChangeRequest request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busVisaChangeRequest lbusVisaChangeRequest = new busVisaChangeRequest();
            try
            {
                lbusVisaChangeRequest.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                new blVisaChangeRequest(lbusVisaChangeRequest).SaveVisaChangeRequest();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusVisaChangeRequest.GetProto());
        }

        public override Task<entByteData> PrintPermitLetterForVisitorsVisaChangeInDetails(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetterForVisitorsVisaChangeInDetails();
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

        public override Task<entByteData> PrintRejectedLetterForVisitorsVisaChangeInDetails(entLongData request, ServerCallContext context)
        {

            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectedLetterForVisitorsVisaChangeInDetails();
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

        #endregion

    }
}
