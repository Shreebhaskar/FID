using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using CommonEntity;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using System.Drawing;

namespace CitizenshipApplicationService
{
    [Authorize]
    public class CitizenshipApplicationService : CitizenshipApplicationEntityService.CitizenshipApplicationService.CitizenshipApplicationServiceBase
    {
        public CitizenshipApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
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
                               + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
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
                ex.ReThrowException();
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
                lbusCitizenshipApplicationSearch.Ascending = false;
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
                ex.ReThrowException();
            }
            return Task.FromResult(lentCitizenshipApplicationSearchResult);
        }


        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.CreateCitizenshipApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_value = "CITZN";
                lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;

                lbusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value = request.StrData5;
                lbusPermitApplication.ibusCitizenshipApplication.idoBase.permit_subtype_value = request.StrData6;
                lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData8;
                lbusPermitApplication.idoBase.external_status_value = "PENSU";

                lblCitizenshipApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SavePermitApplicationBasedOnStepNumber(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.SavePermitApplicationBasedOnStepNumber();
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
                    blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                    lblCitizenshipApplication.OpenCitizenshipPermitApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SubmitCitizenshipApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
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

        public override Task<entByteData> PrintCitizenshipApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintCitizenshipApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entDDLData> LoadCitizenshipDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lentDDLData = lblCitizenshipApplication.LoadCitizenshipDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entDDLData> LoadCitizenshipDiclaimerEligibilityList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lentDDLData = lblCitizenshipApplication.LoadCitizenshipDiclaimerEligibilityList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #region PrimaryApplicantGuardianDetailsInFiji
        public override Task<entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> CreatePrimaryApplicantGuardianDetailsInFiji(Empty request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            try
            {
                lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> OpenPrimaryApplicantGuardianDetailsInFiji(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                    lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.OpenPrimaryApplicantGuardianDetailsInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> SavePrimaryApplicantGuardianDetailsInFiji(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetBus(request);
                blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.SavePrimaryApplicantGuardianDetailsInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist> DeletePrimaryApplicantGuardianDetailsInFiji(entLongData request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                    lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.DeletePrimaryApplicantGuardianDetailsInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto(lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji));
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist> LoadPrimaryApplicantGuardianDetails(entPermitApplication request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(lbusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = lblCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.LoadCitizenshipPrimaryApplicantGuardianDetailsInFiji(lbusPermitApplication);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto(lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji));
        }


        #endregion

        #region CitizenshipApplicantCriminalOffenceDetails
        public override Task<entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> CreateCitizenshipApplicantCriminalOffenceDetails(Empty request, ServerCallContext context)
        {

            busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> OpenCitizenshipApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);
                    lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.OpenCitizenshipApplicantCriminalOffenceDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist> SaveCitizenshipApplicantCriminalOffenceDetails(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(request);
                blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);
                lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.SaveCitizenshipApplicantCriminalOffenceDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails, lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails));
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist> DeleteCitizenshipApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);
                    lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = lblCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.DeleteCitizenshipApplicantCriminalOffenceDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails, lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails));
        }
        #endregion

        #region CitizenshipApplicantLanguageDetails
        public override Task<entCitizenshipApplicationPrimaryApplicantLanguageDetails> CreateCitizenshipApplicantLanguageDetails(Empty request, ServerCallContext context)
        {

            busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
            try
            {
                lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantLanguageDetails> OpenCitizenshipApplicantLanguageDetails(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_language_details_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantLanguageDetails lblCitizenshipApplicationPrimaryApplicantLanguageDetails = new blCitizenshipApplicationPrimaryApplicantLanguageDetails(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails);
                    lblCitizenshipApplicationPrimaryApplicantLanguageDetails.OpenCitizenshipApplicantLanguageDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantLanguageDetailslist> SaveCitizenshipApplicantLanguageDetails(entCitizenshipApplicationPrimaryApplicantLanguageDetails request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetBus(request);
                blCitizenshipApplicationPrimaryApplicantLanguageDetails lblCitizenshipApplicationPrimaryApplicantLanguageDetails = new blCitizenshipApplicationPrimaryApplicantLanguageDetails(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails);
                lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = lblCitizenshipApplicationPrimaryApplicantLanguageDetails.SaveCitizenshipApplicantLanguageDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetProto(lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails, lbusCitizenshipApplicationPrimaryApplicantLanguageDetails));
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantLanguageDetailslist> DeleteCitizenshipApplicantLanguageDetails(entLongData request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_language_details_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantLanguageDetails lblCitizenshipApplicationPrimaryApplicantLanguageDetails = new blCitizenshipApplicationPrimaryApplicantLanguageDetails(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails);
                    lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = lblCitizenshipApplicationPrimaryApplicantLanguageDetails.DeleteCitizenshipApplicantLanguageDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetProto(lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails, lbusCitizenshipApplicationPrimaryApplicantLanguageDetails));
        }
        #endregion

        #region CitizenshipApplicantPermitDetailsOfFiveYears
        public override Task<entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> CreateCitizenshipApplicantPermitDetailsOfFiveYears(Empty request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            try
            {
                lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
                lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> OpenCitizenshipApplicantPermitDetailsOfFiveYears(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            try
            {
                if (request.Data > 0)
                {
                    lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);
                    lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.OpenCitizenshipApplicantPermitDetailsOfFiveYears();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetProto());
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList> SaveCitizenshipApplicantPermitDetailsOfFiveYears(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetBus(request);
                blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);
                lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.SaveCitizenshipApplicantPermitDetailsOfFiveYears();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetProto(lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears));
        }

        public override Task<entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList> DeleteCitizenshipApplicantPermitDetailsOfFiveYears(entLongData request, ServerCallContext context)
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id = request.Data;
                    blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);
                    lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = lblCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.DeleteCitizenshipApplicantPermitDetailsOfFiveYears();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetProto(lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears));
        }
        #endregion

        public override Task<entCitizenshipApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entCitizenshipApplicationDocumentsList lentCitizenshipApplicationDocumentsList = new entCitizenshipApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lentCitizenshipApplicationDocumentsList = lblCitizenshipApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentCitizenshipApplicationDocumentsList);
        }

        public override Task<entCitizenshipApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entCitizenshipApplicationDeclarationList lentCitizenshipApplicationDeclarationList = new entCitizenshipApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lentCitizenshipApplicationDeclarationList = lblCitizenshipApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentCitizenshipApplicationDeclarationList);
        }

        public override Task<entCitizenshipApplicationCharactorDeclarationlist> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entCitizenshipApplicationCharactorDeclarationlist lentCitizenshipApplicationCharactorDeclarationlist = new entCitizenshipApplicationCharactorDeclarationlist();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lentCitizenshipApplicationCharactorDeclarationlist = lblCitizenshipApplication.LoadStudyPermitCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentCitizenshipApplicationCharactorDeclarationlist);
        }

        public override Task<entCitizenshipApplicationDocuments> UploadDocumentusingReferenceType(entCitizenshipApplicationDocuments request, ServerCallContext context)
        {
            busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusCitizenshipApplicationDocuments.GetBus(request);
                lbusCitizenshipApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(lbusCitizenshipApplicationDocuments);
                lblCitizenshipApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationDocuments.GetProto());
        }

        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.SaveApplicationDeclaration();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SaveCharactorDeclarationWithComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                lblCitizenshipApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entCitizenshipApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entCitizenshipDocumentDelete request, ServerCallContext context)
        {
            busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
            entCitizenshipApplicationDocumentsList lentCitizenshipApplicationDocumentsList = new entCitizenshipApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                if (request.DocmentDetailId > 0)
                {
                    lbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id = request.DocmentDetailId;
                    blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(lbusCitizenshipApplicationDocumentDetail);
                    lblCitizenshipApplicationDocumentDetail.OpenCitizenshipAppDocumentDetail();

                    lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id = lbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id;

                    lblCitizenshipApplicationDocumentDetail.DeleteCitizenshipAppDocumentFile();
                    lblCitizenshipApplicationDocumentDetail.DeleteCitizenshipAppDocumentDetail();

                    blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(lbusCitizenshipApplicationDocuments);
                    lblCitizenshipApplicationDocuments.CheckWhetherDocumentIsExists();

                    blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                    lblCitizenshipApplication.LoadPermitApplicationBycitizenshipApplicationId(request.StudyPermitApplicationId);

                    lbusPermitApplication.idoBase.permit_application_id = request.PermitApplicationId;
                    lblCitizenshipApplication.OpenCitizenshipPermitApplication();

                    if (lbusPermitApplication != null)
                    {
                        blCitizenshipApplication llblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);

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
                            lentCitizenshipApplicationDocumentsList = lblCitizenshipApplication.LoadDocumentBasedonReferenceTypeAfterDelete(request.StudyPermitApplicationId, request.SourceId, request.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentCitizenshipApplicationDocumentsList);
        }


        public override Task<entCitizenshipApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationDocumentDetail LbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
            busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                LbusCitizenshipApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                LbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id = request.Data;

                blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(LbusCitizenshipApplicationDocumentDetail);
                lblCitizenshipApplicationDocumentDetail.OpenCitizenshipAppDocumentDetail();
                lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id = LbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id;
                lblCitizenshipApplicationDocumentDetail.DeleteCitizenshipAppDocumentFile();
                lblCitizenshipApplicationDocumentDetail.DeleteCitizenshipAppDocumentDetail();

                blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(lbusCitizenshipApplicationDocuments);
                if(lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id > 0) 
                {
                    lblCitizenshipApplicationDocuments.Open();
                    lblCitizenshipApplicationDocuments.LoadCitizenshipApplicationAdditionalDetails();
                }

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationDocuments.GetProto());
        }


        public override Task<entPermitApplication> SaveInterviewScheduleCustomerResponse(entPermitApplicationRecommendation request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();

            try
            {
                lbusPermitApplicationRecommendation.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                if (lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule != null && lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule.Count > 0)
                {
                    foreach (busPermitApplicationRecommendationInterviewSchedule lbusPermitApplicationRecommendationInterviewSchedule in lbusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationInterviewSchedule)
                    {
                        if (lbusPermitApplicationRecommendationInterviewSchedule.idoBase.is_responded == "N")
                        {
                            blPermitApplicationRecommendationInterviewSchedule lblPermitApplicationRecommendationInterviewSchedule = new blPermitApplicationRecommendationInterviewSchedule(lbusPermitApplicationRecommendationInterviewSchedule);
                            lblPermitApplicationRecommendationInterviewSchedule.SaveInterviewScheduleCustomerResponse(lbusPermitApplicationRecommendation);
                        }
                    }
                }
                if (lbusPermitApplicationRecommendation.errorMsgList == null || lbusPermitApplicationRecommendation.errorMsgList.Count == 0)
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


        public override Task<entPermitApplicationRecommendation> ViewInterviewScheduleCustomerResponses(entLongData request, ServerCallContext context)
        {
            return base.ViewInterviewScheduleCustomerResponses(request, context);
        }

        public override Task<entPermitApplicationRecommendation> LoadInterviewDetails(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                lbusPermitApplicationRecommendation = lblPermitApplication.LoadInterviewScheduleDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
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
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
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


        public override Task<entCitizenshipApplicationPrimaryApplicantDetail> DependentValidationForGuardian(entLongData request, ServerCallContext context)
        {
            busCitizenshipApplicationPrimaryApplicantDetail lbusCitizenshipApplicationPrimaryApplicantDetail = new busCitizenshipApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(lbusPermitApplication);
                    lbusCitizenshipApplicationPrimaryApplicantDetail=lblCitizenshipApplication.ValidateGuardianInfomation();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusCitizenshipApplicationPrimaryApplicantDetail.GetProto());
        }

        [AllowAnonymous]
        public override Task<entByteData> GetService(Empty request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                Thread.Sleep(TimeSpan.FromMinutes(2));
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }
    }
}
