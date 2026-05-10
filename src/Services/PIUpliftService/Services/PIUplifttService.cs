using ApplicationEntity;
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
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using CommonEntity;
using DocumentFormat.OpenXml.Wordprocessing;

namespace PIUplifttService
{
    [Authorize]
    public class PIUplifttService : PermitApplicationEntityService.PIUpliftService.PIUpliftServiceBase
    {
        public PIUplifttService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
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
                                + "," + PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory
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

                lentDDL = new entDDL().GetConfigValuesfromlistForPIUpliftResidentPurposeoutsideFiji("DDLPIUpliftPurposeforResidentPurposeOutsideFiji", PermitApplicationConstants.PI_Uplift.PIUpliftPermitCategory, lentconfigValueList);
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
                lbusPermitApplication.ibusPiUpliftApplication.idoBase.outside_fiji_resident_purpose_value = request.StrData6;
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
        public override Task<entDDLData> LoadPIUpliftDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lentDDLData = lblPIUpliftApplication.LoadPIUpliftDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        [AllowAnonymous]
        public override Task<entPiUpliftApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entPiUpliftApplicationDocumentsList lentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lentPiUpliftApplicationDocumentsList = lblPIUpliftApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPiUpliftApplicationDocumentsList);
        }

        [AllowAnonymous]
        public override Task<entByteData> PrintPIUpliftApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPIUpliftApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        [AllowAnonymous]
        public override Task<entPermitApplication> SubmitPIUpliftApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.SubmitPIUpliftApplication();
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
        public override Task<entPiUpliftApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entPiUpliftApplicationDeclarationList lentPiUpliftApplicationDeclarationList = new entPiUpliftApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lentPiUpliftApplicationDeclarationList = lblPIUpliftApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPiUpliftApplicationDeclarationList);
        }

        [AllowAnonymous]
        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                lblPIUpliftApplication.SaveApplicationDeclaration();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        [AllowAnonymous]
        public override Task<entPiUpliftApplicationDocuments> UploadDocumentusingReferenceType(entPiUpliftApplicationDocuments request, ServerCallContext context)
        {
            busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPiUpliftApplicationDocuments.GetBus(request);
                lbusPiUpliftApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blPiUpliftApplicationDocuments lblPiUpliftApplicationDocuments = new blPiUpliftApplicationDocuments(lbusPiUpliftApplicationDocuments);
                lblPiUpliftApplicationDocuments.SavePIUpliftApplicationDocuments();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPiUpliftApplicationDocuments.GetProto());
        }

        [AllowAnonymous]
        public override Task<entPiUpliftApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entCitizenshipDocumentDelete request, ServerCallContext context)
        {
            busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail = new busPiUpliftApplicationDocumentDetail();
            entPiUpliftApplicationDocumentsList lentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                if (request.DocmentDetailId > 0)
                {
                    lbusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id = request.DocmentDetailId;
                    blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(lbusPiUpliftApplicationDocumentDetail);
                    lblPiUpliftApplicationDocumentDetail.OpenPIUpliftAppDocumentDetail();

                    lblPiUpliftApplicationDocumentDetail.DeletePIUpliftAppDocumentFile();
                    lblPiUpliftApplicationDocumentDetail.DeletePIUpliftAppDocumentDetail();

                    blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(lbusPermitApplication);
                    lblPIUpliftApplication.LoadPermitApplicationByPIUpliftApplicationId(request.DocmentDetailId);

                    if (lbusPermitApplication != null)
                    {
                        if (request.StudyPermitApplicationId > 0 && request.SourceId > 0 && request.SourceValue != null)
                        {
                            if (!string.IsNullOrWhiteSpace(request.DateOfBirth))
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(request.DateOfBirth);

                            }
                            else
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = null;
                            }
                            lentPiUpliftApplicationDocumentsList = lblPIUpliftApplication.LoadDocumentBasedonReferenceTypeAfterDelete(request.StudyPermitApplicationId, request.SourceId, request.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentPiUpliftApplicationDocumentsList);
        }

        [AllowAnonymous]
        public override Task<entPiUpliftApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
        {
            busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail = new busPiUpliftApplicationDocumentDetail();
            busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                lbusPiUpliftApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                lbusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id = request.Data;

                blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(lbusPiUpliftApplicationDocumentDetail);
                lblPiUpliftApplicationDocumentDetail.OpenPIUpliftApplicationDocumentsDetail();
                lblPiUpliftApplicationDocumentDetail.DeletePIUpliftAppDocumentFile();
                lblPiUpliftApplicationDocumentDetail.DeletePIUpliftAppDocumentDetail();


                blPiUpliftApplicationDocuments lblPiUpliftApplicationDocuments = new blPiUpliftApplicationDocuments(lbusPiUpliftApplicationDocuments);
                lblPiUpliftApplicationDocuments.Open();
                lblPiUpliftApplicationDocuments.LoadPIUpliftApplicationAdditionalDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPiUpliftApplicationDocuments.GetProto());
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

        [AllowAnonymous]
        public override Task<entStringData> checktheApplicantIsFromRegionalCountry(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.Data))
                {
                    blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(new busPermitApplication());
                    lentStringData = lblPIUpliftApplication.checktheApplicantIsFromRegionalCountry(request);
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
