using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using Azure.Core;
using CommonEntity;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using IBMSIntegrationEntity;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using System;

namespace ExemptionApprovalService
{

    public class ExemptionApprovalService : PermitApplicationEntityService.ExemptionApprovalService.ExemptionApprovalServiceBase
    {
        public ExemptionApprovalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region GetExemptionApplicationInitialData

        public override Task<entDDLData> GetExemptionApplicationInitialData(Empty request, ServerCallContext context)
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
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.external_application_status_id
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Maritl_Status_Spouse
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Relationship_To_Applicant
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.third_party_assistance
                        + "," + PermitApplicationConstants.PermitApplication.Payment_Status
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.current_valid_permit_types
                     + "," + PermitApplicationConstants.PermitApplication.ExternalApplication.Status;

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


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMaritalStatusExemptionSpouse", PermitApplicationConstants.PermitApplication.ExternalApplication.Maritl_Status_Spouse, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForExemption("DDLTypeOfExemption", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionCitizenshipStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Citizenship_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLExemptionRelationToApplicant", PermitApplicationConstants.PermitApplication.ExternalApplication.Exemption_Relationship_To_Applicant, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAssistanceToCompleteThisForm", PermitApplicationConstants.PermitApplication.ExternalApplication.third_party_assistance, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCurrentvalidPermitTypes", PermitApplicationConstants.PermitApplication.ExternalApplication.current_valid_permit_types, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetAllUserDDL("DDLUsers");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentStatus", PermitApplicationConstants.PermitApplication.Payment_Status, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStatus", PermitApplicationConstants.PermitApplication.ExternalApplication.Status, lentconfigValueList);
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

        [AllowAnonymous]
        public override Task<entExemptionApplicationSearch> CreateNewExemptionApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busExemptionApplicationSearch lbusPermitApplicationSearch = new busExemptionApplicationSearch();
            try
            {

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationSearch.GetProto());
        }

        #endregion

        #region SearchPermitApplication

        [AllowAnonymous]
        public override Task<entExemptionApplicationSearchResult> SearchExemptionApplication(entExemptionApplicationSearch aentExemptionApplicationSearch, ServerCallContext aServerCallContext)
        {
            entExemptionApplicationSearchResult lentExemptionApplicationSearchResult = new entExemptionApplicationSearchResult();
            try
            {
                busExemptionApplicationSearch lbusExemptionApplicationSearch = new busExemptionApplicationSearch();
                lbusExemptionApplicationSearch.GetBus(aentExemptionApplicationSearch);

                busExemptionApplicationSearchSet lbusExemptionApplicationSearchSet = new busExemptionApplicationSearchSet();
                busSearchResultSet<busExemptionApplicationSearchSet> result = new busSearchResultSet<busExemptionApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusExemptionApplicationSearch.isortcolumn))
                {
                    lbusExemptionApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusExemptionApplicationSearch.Ascending = false;
                }

                result = blBase.SearchResultSetByPage<busExemptionApplicationSearchSet, busExemptionApplicationSearch>(lbusExemptionApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentExemptionApplicationSearchResult.PlstentExemptionApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentExemptionApplicationSearchResult.TotalCount = result.TotalCount;
                    lentExemptionApplicationSearchResult.PageNumber = result.PageNumber;
                    lentExemptionApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentExemptionApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region CreateNewPermitApplication

        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                InternalBusinessLogics.blExemptionApplication lblExemptionApplication = new InternalBusinessLogics.blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.CreateNewExemptionApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_value = "EXPTY";
                lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;
                lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData5;
                lbusPermitApplication.idoBase.external_status_value = "PENSU";
                lbusPermitApplication.idoBase.status_value = "PENSU";
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_under_18 = request.StrData6;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_child_or_stepchild_of_fiji_citizen = request.StrData7;
                lbusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value = request.StrData8;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_dual_citizenship = request.StrData9;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_direct_descendant = request.StrData10;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_itaukei_person = request.StrData11;
                lbusPermitApplication.ibusExemptionApplication.idoBase.is_registered_in_vkb = request.StrData12;

                lblExemptionApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region OpenPermitApplication
        public override Task<entPermitApplication> OpenExemptionApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                    lblExemptionApplication.OpenExemptionApplication();
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.OpenExemptionWithAllChilds(true);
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

        public override async Task<entPermitApplication>
            LoadExemptionApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationPrimaryApplicantDetails();
                   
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

        public override async Task<entPermitApplication> LoadExemptionApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationPrimaryApplicantDocuments();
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

        public override async Task<entPermitApplication> LoadExemptionApplicationDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationDependentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadExemptionApplicationGuardianDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationGuardianDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationGuardianDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationFijiCitizenFamilyMemberParentDetails

        public override async Task<entPermitApplication> LoadPermitApplicationFijiCitizenFamilyMemberParentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationFijiCitizenFamilyMemberParentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region LoadExemptionApplicationImediadteFamilyMemberDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationImediadteFamilyMemberDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationImediadteFamilyMemberDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadExemptionApplicationEmploymentDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationEmploymentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationEmploymentDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadExemptionApplicationExemptedPersonDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationExemptedPersonDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationExemptedPersonDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadExemptionApplicationAuthorizedPersonDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationAuthorizedPersonDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationAuthorizedPersonDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadExemptionApplicationAssistingPersonDetails

        public override async Task<entPermitApplication> LoadExemptionApplicationAssistingPersonDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationAssistingPersonDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

        #region LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments

        public override async Task<entPermitApplication> LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion


        #region OpenExemptionApplicationDocumentsDetail 

        public override Task<entExemptionApplicationDocumentDetail> OpenExemptionApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id = aentLongData.Data;
                    blExemptionApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                    lblVisitorsVisaApplicationDocumentDetail.OpenExemptionApplicationDocumentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationDocumentDetail.GetProto());
        }

        #endregion

        #region SaveExemptionApplicationDocumentsDetail

        public override Task<entExemptionApplicationDocumentDetailList> SaveExemptionApplicationDocumentsDetail(entExemptionApplicationDocumentDetail aentExemptionApplicationDocumentDetail, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = new List<busExemptionApplicationDocumentDetail>();
            busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
            busExemptionApplicationDocuments lbusExemptionApplicationDocuments=new busExemptionApplicationDocuments();       
            try
            {
                if (aentExemptionApplicationDocumentDetail != null)
                {
                    lbusExemptionApplicationDocumentDetail.GetBus(aentExemptionApplicationDocumentDetail);
                    lbusExemptionApplicationDocumentDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    DBInfo.iDBInfo.BeginTransaction();

                    lbusExemptionApplicationDocuments.idoBase.exemption_application_document_id = lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id;                
                    blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(lbusExemptionApplicationDocuments);
                    lblExemptionApplicationDocuments.OpenExemptionAppDocuments();
                    if(lbusExemptionApplicationDocumentDetail.idoBase.document_status_value== "REJEC")
                    {
                        lblExemptionApplicationDocuments.MailSentToPloicePortalIfDocumentIsRejected();

                    }
                    

                    blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentsDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                    lstbusExemptionApplicationDocumentDetail = lblExemptionApplicationDocumentsDetail.SaveExemptionApplicationDocumentDetail();
                    if (lbusExemptionApplicationDocumentDetail.errorMsgList == null || lbusExemptionApplicationDocumentDetail.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusExemptionApplicationDocumentDetail.GetProto(lstbusExemptionApplicationDocumentDetail));
        }

        #endregion

        #region DownloadExemptionApplicationSearch

        public override Task<entByteData> DownloadExemptionApplicationSearch(entExemptionApplicationSearch aentExemptionApplicationSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busExemptionApplicationSearch lbusExemptionApplicationSearch = new busExemptionApplicationSearch();
                lbusExemptionApplicationSearch.GetBus(aentExemptionApplicationSearch);
                lbusExemptionApplicationSearch.PageNumber = 0;
                lbusExemptionApplicationSearch.PageSize = 0;

                ApplicationWrapper.GenerateExemptionApplicationSearchResultsAsExcel(lbusExemptionApplicationSearch, out string lFileName, out byte[] lbyte);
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

        #region OpenExemptionApplicationPrimaryApplicantDependentsDetail
        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetail> OpenExemptionApplicationPrimaryApplicantDependentsDetail(entLongData request, ServerCallContext context)
        {
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
                if (request.Data > 0)
                {
                    lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id = request.Data;

                    blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new blExemptionApplicationPrimaryApplicantDependentsDetail(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                    lblExemptionApplicationPrimaryApplicantDependentsDetail.OpenExemptionApplicationPrimaryApplicantDependentsDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto());
        }
        #endregion

        #region SaveExemptionApplicationPrimaryApplicantDependentsDetail

        public override Task<entExemptionApplicationPrimaryApplicantDependentsDetailList> SaveExemptionApplicationPrimaryApplicantDependentsDetail(entExemptionApplicationPrimaryApplicantDependentsDetail request, ServerCallContext context)
        {
            List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            try
            {
             
                ApplicationWrapper.SetUserInfo();
                lbusExemptionApplicationPrimaryApplicantDependentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                DBInfo.iDBInfo.BeginTransaction();
                lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetBus(request);
                blExemptionApplicationPrimaryApplicantDependentsDetail lblExemptionApplicationPrimaryApplicantDependentsDetail = new blExemptionApplicationPrimaryApplicantDependentsDetail(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                lstbusExemptionApplicationPrimaryApplicantDependentsDetail = lblExemptionApplicationPrimaryApplicantDependentsDetail.SaveExemptionApplicationPrimaryApplicantDependentsDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto(lstbusExemptionApplicationPrimaryApplicantDependentsDetail, lbusExemptionApplicationPrimaryApplicantDependentsDetail));
        }
        #endregion

        #region PrintexemptionLetter

        public override Task<entByteData> PrintExemptionLetterForExemption(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintPermitLetterForExemption();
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

        public override Task<entByteData> PrintRejectionExemption(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintRejectionExemption();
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

        #region CheckWhetherLoggedinUserisHigherOfficerforExemption
        public override Task<entPermitApplicationAssignedOfficerHistory> CheckWhetherLoggedinUserisHigherOfficerforExemption(entLongData request, ServerCallContext context)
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
                    lbusPermitApplicationAssignedOfficerHistory = lblPermitApplicationAssignedOfficerHistory.CheckWhetherLoggedinUserisHigherOfficerExemption(); //Exemption need to change resident permit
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

        #region SaveExemptionApplicationAssignedOfficerSelfAssign
        public override async Task<entPermitApplication> SaveExemptionApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.OpenExemptionApplication();


                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.LoaExemptionApplicationDetailsAfterOpen(true);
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

        #region SaveExemptionApplicationHigherOfficerManualAssign
        public override async Task<entPermitApplication> SaveExemptionApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(request);
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.OpenExemptionWithAllChilds(true);

                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.SaveExemptionApplicationHigherOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);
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

        #region LoadExemptionApplicationRecommendationDetails
        public override Task<entPermitApplication> LoadExemptionApplicationRecommendationDetails(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    InternalBusinessLogics.blPermitApplication lblPermitApplication = new InternalBusinessLogics.blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.LoadExemptionApplicationRecommendationDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SaveExemptionApplicationRecommendation
        public override Task<entPermitApplication> SaveExemptionApplicationRecommendation(entPermitApplicationRecommendation request, ServerCallContext context)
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

                blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                lblExemptionApplication.OpenExemptionApplication();
                lblPermitApplication.OpenExemptionWithAllChilds(true);

                lblPermitApplication.LoadExemptionApplicationRecommendationDetails(true);
                lblPermitApplication.SaveExemptionApplicationRecommendation(lbusPermitApplicationRecommendation);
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

        #region CreateNewExemptionPermitApplicationRecommendationOnhold
        public override async Task<entPermitApplicationRecommendationOnhold> CreateNewExemptionPermitApplicationRecommendationOnhold(Empty request, ServerCallContext context)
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


        #region SaveExemptionApplicationPrimaryApplicantDetail

        public override Task<entExemptionApplicationPrimaryApplicantDetail> SaveExemptionApplicationPrimaryApplicantDetail(entExemptionApplicationPrimaryApplicantDetail request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busExemptionApplicationPrimaryApplicantDetail lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationPrimaryApplicantDetail();
            try
            {
                if (request != null)
                {
                    lbusExemptionApplicationPrimaryApplicantDetail.GetBus(request);
                    lbusExemptionApplicationPrimaryApplicantDetail.userInfo = new Galaxy.Common.UserInfo();
                    lbusExemptionApplicationPrimaryApplicantDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blExemptionApplicationPrimaryApplicantDetail lblExemptionApplicationPrimaryApplicantDetail = new blExemptionApplicationPrimaryApplicantDetail(lbusExemptionApplicationPrimaryApplicantDetail);
                    lblExemptionApplicationPrimaryApplicantDetail.SaveExemptionPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion



        #region OpenResidentPermitRecommendationCustomerResponseDocumentDetail
        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetail> OpenExemptionRecommendationCustomerResponseDocumentDetail(entLongData aentLongData, ServerCallContext context)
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
        public override Task<entPermitApplicationRecommendationCustomerResponseDocumentDetailList> SaveExemptionRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail request, ServerCallContext context)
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

        public override Task<entExemptionExistingPermitApplication> CancelExemptionExistingPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            busExemptionExistingPermitApplication lbusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request != null)
                {
                    lbusPermitApplication.GetBus(request);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lbusExemptionExistingPermitApplication = lblPermitApplication.UpdateExistingPermitApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusExemptionExistingPermitApplication.GetProto());
        }
        #region AlertPopup

        public override Task<entPermitApplication> AlertPopupForExemptionInternalOfficer(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entStringData lentstringdata = new entStringData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (aentPermitApplication != null)
                {
                    lbusPermitApplication.GetBus(aentPermitApplication);
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.AlertPopupForExemptionInternalOfficer();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        #endregion

    }
}
