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

namespace UpliftPIService
{
    [Authorize]
    public class UpliftPIService : PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceBase
    {
        public UpliftPIService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        public override Task<entDDLData> GetPIUpliftInitialData(Empty request, ServerCallContext context)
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
                        + "," + PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship
                            + "," + PermitApplicationConstants.Citizenship.Typeofcitizemshiploose
                              + "," + PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson
                              + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
                                + "," + PermitApplicationConstants.PI_Uplift.ReasonforapplyingPIUplift
                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftcurrentlocation
                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftPurpose
                                + ","+ PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory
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

                lentDDL = new entDDL().GetConfigValuesfromlistForPermitCategoryPI("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForPIUpliftPermitCategory("DDLPIUpliftOutsideFijiCategory", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForPIUpliftPermitstep2("DDLPIUpliftPurposeforVisitors", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForPIUpliftStudyPermitPurpose("DDLPIUpliftPurposeforStudyPermit", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForPIUpliftResidentPurpose("DDLPIUpliftPurposeforResidentPurpose", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Proofofpreviouscitizenship", PermitApplicationConstants.Citizenship.Proofofpreviouscitizenship, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_citizemshipAuthorizedPerson", PermitApplicationConstants.Citizenship.citizemshipAuthorizedPerson, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCitizenshipStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLReasonforapplyingPIUplift", PermitApplicationConstants.PI_Uplift.ReasonforapplyingPIUplift, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitTypePI", PermitApplicationConstants.PI_Uplift.PermitCategoryPI, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPIPermitBreached", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_Special_Purpose_Types", PermitApplicationConstants.ResidentPermit.Special_purpose, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDL_current_location", PermitApplicationConstants.PI_Uplift.PIUpliftcurrentlocation, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return Task.FromResult(lentDDLData);
        }

        [AllowAnonymous]
        public override Task<entPIUpliftApplicationSearch> CreatePIUpliftApplicationSearch(Empty request, ServerCallContext context)
        {
            busPIUpliftApplicationSearch lbusPIUpliftApplicationSearch = new busPIUpliftApplicationSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPIUpliftApplicationSearch.GetProto());
        }

        [AllowAnonymous]
        public override Task<entPIUpliftApplicationSearchResult> SearchPIUpliftApplication(entPIUpliftApplicationSearch request, ServerCallContext context)
        {
            entPIUpliftApplicationSearchResult lentPIUpliftApplicationSearchResult = new entPIUpliftApplicationSearchResult();
            try
            {
                busPIUpliftApplicationSearch lbusPIUpliftApplicationSearch = new busPIUpliftApplicationSearch();
                lbusPIUpliftApplicationSearch.GetBus(request);

                busPIUpliftApplicationSearchSet lbusPIUpliftApplicationSearchSet = new busPIUpliftApplicationSearchSet();
                busSearchResultSet<busPIUpliftApplicationSearchSet> result = new busSearchResultSet<busPIUpliftApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPIUpliftApplicationSearch.isortcolumn))
                {
                    lbusPIUpliftApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusPIUpliftApplicationSearch.Ascending = false;
                }

                lbusPIUpliftApplicationSearch.assigned_date_from = ApplicationWrapper.setFromDate(lbusPIUpliftApplicationSearch.assigned_date_from);

                lbusPIUpliftApplicationSearch.assigned_date_to = ApplicationWrapper.SetToDate(lbusPIUpliftApplicationSearch.assigned_date_to);

                lbusPIUpliftApplicationSearch.payment_date_from = ApplicationWrapper.setFromDate(lbusPIUpliftApplicationSearch.payment_date_from);

                lbusPIUpliftApplicationSearch.payment_date_to = ApplicationWrapper.SetToDate(lbusPIUpliftApplicationSearch.payment_date_to);

                result = blBase.SearchResultSetByPage<busPIUpliftApplicationSearchSet, busPIUpliftApplicationSearch>(lbusPIUpliftApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPIUpliftApplicationSearchResult.PlstentPIUpliftApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPIUpliftApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPIUpliftApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPIUpliftApplicationSearchResult.PageSize = result.PageSize;
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPIUpliftApplicationSearchResult);
        }

        [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.CreateNewPIUpliftPermitApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_id = 4086;
                lbusPermitApplication.idoBase.permit_category_value = "PIUPL";
                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData1;
                }
                lbusPermitApplication.idoBase.permit_type_value = "PIUPL";
                lbusPermitApplication.idoBase.external_status_value = "PENSU";
                lbusPermitApplication.idoBase.status_value = "PENSU";
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.reason_for_pi_uplift_value = request.StrData6;
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.breached_permit_value = request.StrData7;
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.granted_pi_uplift_status_value = request.StrData8;
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.current_location_value = request.StrData4;
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.applicant_nationality_value = request.StrData9;
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.is_applicant_from_regional_country = request.StrData5;
                lblPIUpliftApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        [AllowAnonymous]
        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                    lblPIUpliftApplication.OpenPIUpliftApplication();

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenStudyPermitWithAllChilds(true);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        [AllowAnonymous]
        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.SavePermitApplicationBasedOnStepNumber();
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

        

        

        [AllowAnonymous]
        public override Task<entByteData> PrintPIUpliftApplication(entLongData request, ServerCallContext context)
        {
            return base.PrintPIUpliftApplication(request, context);
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintPIUpliftApprovalLetter(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] lbytes = lblPermitApplication.PrintPermitLetterForPIUplift();
                    lentByteData.ByteData = ByteString.CopyFrom(lbytes.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintPIUpliftRejectionLetter(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] lbytes = lblPermitApplication.PrintPIUpliftRejectionLetter();
                    lentByteData.ByteData = ByteString.CopyFrom(lbytes.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }


        public override Task<entPiUpliftApplicationPrimaryApplicantDetail> SavePIUpliftApplicationPrimaryApplicantDetail(entPiUpliftApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPiUpliftApplicationPrimaryApplicantDetail lbusPiUpliftApplicationPrimaryApplicantDetail = new busPiUpliftApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusPiUpliftApplicationPrimaryApplicantDetail.GetBus(request);
                    lbusPiUpliftApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusPiUpliftApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blPiUpliftApplicationPrimaryApplicantDetail lblPiUpliftApplicationPrimaryApplicantDetail = new blPiUpliftApplicationPrimaryApplicantDetail(lbusPiUpliftApplicationPrimaryApplicantDetail);
                    lblPiUpliftApplicationPrimaryApplicantDetail.SavePrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPiUpliftApplicationPrimaryApplicantDetail.GetProto());
        }

        public override Task<entPiUpliftApplicationDocumentDetail> OpenPIUpliftApplicationDocumentsDetail(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail = new busPiUpliftApplicationDocumentDetail();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id = request.Data;
                    blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(lbusPiUpliftApplicationDocumentDetail);
                    lblPiUpliftApplicationDocumentDetail.OpenPIUpliftApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPiUpliftApplicationDocumentDetail.GetProto());
        }


        public override Task<entPiUpliftApplicationDocumentDetailList> SavePIUpliftApplicationDocumentsDetail(entPiUpliftApplicationDocumentDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail = new List<busPiUpliftApplicationDocumentDetail>();
            busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail = new busPiUpliftApplicationDocumentDetail();
            busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
            try
            {
                if (request != null)
                {
                    lbusPiUpliftApplicationDocumentDetail.GetBus(request);
                    lbusPiUpliftApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id = lbusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_documents_id;
                    blPiUpliftApplicationDocuments lblPiUpliftApplicationDocuments = new blPiUpliftApplicationDocuments(lbusPiUpliftApplicationDocuments);
                    lblPiUpliftApplicationDocuments.OpenPiUpliftApplicationDocuments();
                    if (lbusPiUpliftApplicationDocumentDetail.idoBase.document_status_value == "REJEC")
                    {
                        lblPiUpliftApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();
                    }
                    blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(lbusPiUpliftApplicationDocumentDetail);
                    lstbusPiUpliftApplicationDocumentDetail=lblPiUpliftApplicationDocumentDetail.SavePiUpliftApplicationDocumentDetail();

                    if (lbusPiUpliftApplicationDocumentDetail.errorMsgList == null || lbusPiUpliftApplicationDocumentDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusPiUpliftApplicationDocumentDetail.GetProto(lstbusPiUpliftApplicationDocumentDetail));
        }

        public override async Task<entPermitApplication> LoadPIUpliftApplicantDocuments(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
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

        public override Task<entByteData> DownloadPIUpliftApplicationSearch(entPIUpliftApplicationSearch request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPIUpliftApplicationSearch lbusPIUpliftApplicationSearch = new busPIUpliftApplicationSearch();
                lbusPIUpliftApplicationSearch.GetBus(request);
                lbusPIUpliftApplicationSearch.PageNumber = 0;
                lbusPIUpliftApplicationSearch.PageSize = 0;

                ApplicationWrapper.GeneratePIUpliftApplicationSearchResultsAsExcel(lbusPIUpliftApplicationSearch, out string lFileName, out byte[] lbyte);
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


        public override Task<entPermitApplication> LoadPIUpliftApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPIUpliftApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SavePIUpliftApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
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

                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.OpenPIUpliftApplication();
                lblPermitApplication.OpenStudyPermitWithAllChilds(true);


                lblPermitApplication.LoadPIUpliftApplicationRecommendationDetails(true);
                lblPermitApplication.SavePIUpliftApplicationRecommendation(lbusPermitApplicationRecommendation);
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

        public override async Task<entPassingParam> LoadPIUpliftNextActionAndOfficerByRecommendationValue(entStringData request, ServerCallContext context)
        {
            entPassingParam lentPassingParam = new entPassingParam();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                    lbusPermitApplicationRecommendation.idoBase.recommendation_value = request.Data;
                    blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                    lentPassingParam = lblPermitApplicationRecommendation.LoadPIUpliftpNextActionAndOfficerByRecommendationValue();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lentPassingParam);
        }

        public override async Task<entPermitApplicationRecommendationOnhold> CreatePIUpliftPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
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

        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforPIUplift(entLongData request, ServerCallContext context)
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
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerPIUplift();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
        }

        public override async Task<entPermitApplication> SavePIUpliftApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.OpenPIUpliftApplication();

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

        public override Task<entPermitApplication> SavePIUpliftApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;      
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.OpenPIUpliftApplication();
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.LoadVisitorsVisaDetailsAfterOpen(true);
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
            return  Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenPIUpliftRecommendationCustomerResponseDocumentDetail(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplicationRecommendationCustomerResponseDocumentDetail lbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new busPermitApplicationRecommendationCustomerResponseDocumentDetail();
            try
            {
                if (request != null && request.Data > 0)
                {
                    lbusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id = request.Data;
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

        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SavePIUpliftRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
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
