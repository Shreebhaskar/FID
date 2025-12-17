
using AdminUtility;
using ApplicationConstants;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using ApplicationEntity;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Google.Protobuf;
using ApplicationObjects;
using ExternalBusinessLogics;
using ApplicationUtility;
using CommonEntity;
using ApplicationServiceUtility;




namespace ResidencePermitService
{

    public class ResidencePermitService : ResidencePermitEntityService.ResidentPermitApplicationService.ResidentPermitApplicationServiceBase
    {
        public ResidencePermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region GetPermitApplicationInitialData

        [AllowAnonymous]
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
                      + "," + PermitApplicationConstants.ResidentPermit.Special_purpose
                      + "," + PermitApplicationConstants.ResidentPermit.Purpose_Reside_Relationship;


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

                lentDDL = new entDDL().GetConfigValuesfromlistForrResidentPermit("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPurposeResideRelationship", PermitApplicationConstants.ResidentPermit.Purpose_Reside_Relationship, lentconfigValueList);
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
        public override Task<entResidentPermitApplicationSearch> CreateNewResidentPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busResidentPermitApplicationSearch lbusPermitApplicationSearch = new busResidentPermitApplicationSearch();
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
        public override Task<entResidentPermitApplicationSearchResult> SearchResidentPermitApplication(entResidentPermitApplicationSearch aentResidentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entResidentPermitApplicationSearchResult lentResidentPermitApplicationSearchResult = new entResidentPermitApplicationSearchResult();
            try
            {
                busResidentPermitApplicationSearch lbusResidentPermitApplicationSearch = new busResidentPermitApplicationSearch();
                lbusResidentPermitApplicationSearch.GetBus(aentResidentPermitApplicationSearch);

                busResidentPermitApplicationSearchSet lbusResidentPermitApplicationSearchSet = new busResidentPermitApplicationSearchSet();
                busSearchResultSet<busResidentPermitApplicationSearchSet> result = new busSearchResultSet<busResidentPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusResidentPermitApplicationSearch.isortcolumn))
                {
                    lbusResidentPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusResidentPermitApplicationSearch.Ascending = false;
                }
                lbusResidentPermitApplicationSearch.Ascending = false;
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
                return Task.FromResult(lentResidentPermitApplicationSearchResult);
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
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lblResidentPermitApplication.CreateNewResidentPermitApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_value = "RESPR";

                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                }
                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    lbusPermitApplication.idoBase.applied_for_embassy_id = request.LongData1;
                }
                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    lbusPermitApplication.idoBase.applied_for_institution_id = request.LongData1;
                }
                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                }

                lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;
                lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData5;
                lbusPermitApplication.idoBase.external_status_value = "PENSU";
                lbusPermitApplication.idoBase.status_value = "PENSU";
                lbusPermitApplication.ibusResidentPermitApplication.idoBase.special_purpose_value = request.StrData6;
                lbusPermitApplication.idoBase.is_appeal_submit_validation_required = "Y";

                lblResidentPermitApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region OpenPermitApplication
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
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region SavePermitApplicationBasedOnStepNumber

        [AllowAnonymous]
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

        #region ResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji
        public override Task<entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> CreatePrimaryApplicantPreviousVisitToFijiDetails(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
             return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList> SavePrimaryApplicantPreviousVisitToFijiDetails(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.SavePrimaryApplicantPreviousVisitToFijiDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> OpenPrimaryApplicantPreviousVisitToFijiDetails(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_previous_visit_to_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.OpenPrimaryApplicantPreviousVisitToFijiDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList> DeletePrimaryApplicantPreviousVisitToFijiDetails(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_previous_visit_to_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = lblResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.DeletePrimaryApplicantPreviousVisitToFijiDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji));
        }

        #endregion

        #region ResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade
        public override Task<entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> CreatePrimaryApplicantResidentialAddressOfDecade(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
               lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist> SavePrimaryApplicantResidentialAddressOfDecade(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.SaveResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto(lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> OpenPrimaryApplicantResidentialAddressOfDecade(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_residential_address_of_decade_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.OpenResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist> DeletePrimaryApplicantResidentialAddressOfDecade(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.resident_permit_application_primary_applicant_residential_address_of_decade_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = lblResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.DeleteResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto(lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
        }

        #endregion

        #region ResidentPermitApplicationPrimaryApplicantContactDetailInFiji

        public override Task<entResidentPermitApplicationPrimaryApplicantContactDetailInFiji> CreatePrimaryApplicantContactDetailInFiji(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
                lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList> SavePrimaryApplicantContactDetailInFiji(entResidentPermitApplicationPrimaryApplicantContactDetailInFiji request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantContactDetailInFiji lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new blResidentPermitApplicationPrimaryApplicantContactDetailInFiji(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
                lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji.SaveResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji, lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantContactDetailInFiji> OpenPrimaryApplicantContactDetailInFiji(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if (request.Data > 0)
                {
                   lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantContactDetailInFiji lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new blResidentPermitApplicationPrimaryApplicantContactDetailInFiji(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
                   lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji.OpenResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList> DeletePrimaryApplicantContactDetailInFiji(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantContactDetailInFiji lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new blResidentPermitApplicationPrimaryApplicantContactDetailInFiji(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
                    lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = lblResidentPermitApplicationPrimaryApplicantContactDetailInFiji.DeleteResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji, lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji));
        }

        #endregion

        #region ResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication

        public override Task<entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> CreatePrimaryApplicantDetailsToCompleteApplication(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList> SavePrimaryApplicantDetailsToCompleteApplication(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.SaveResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto(lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> OpenPrimaryApplicantDetailsToCompleteApplication(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                if (request.Data > 0)
                {
                  lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_details_to_complete_application_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                  lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.OpenResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList> DeletePrimaryApplicantDetailsToCompleteApplication(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_details_to_complete_application_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                    lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = lblResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.DeleteResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto(lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
        }

        #endregion

        #region ResidentPermitApplicationPrimaryApplicantDependentDetails
        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetails> CreatePrimaryApplicantDependentDetails(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetails> SavePrimaryApplicantDependentDetails(entResidentPermitApplicationPrimaryApplicantDependentDetails request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                lblResidentPermitApplicationPrimaryApplicantDependentDetails.SaveResidentPermitApplicationPrimaryApplicantDependentDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetails> OpenPrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                    lblResidentPermitApplicationPrimaryApplicantDependentDetails.OpenResidentPermitApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetailsList> DeletePrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                    lstbusResidentPermitApplicationPrimaryApplicantDependentDetails = lblResidentPermitApplicationPrimaryApplicantDependentDetails.DeleteResidentPermitApplicationPrimaryApplicantDependentsDetail();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantDependentDetails));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantDependentDetailsList> LoadPrimaryApplicantDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            List<busResidentPermitApplicationPrimaryApplicantDependentDetails> lstbusResidentPermitApplicationPrimaryApplicantDependentDetails1 = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                lbusPermitApplication.GetBus(aentPermitApplication);
                blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new 
                    blResidentPermitApplicationPrimaryApplicantDependentDetails(lbusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDependentDetails);
                lstbusResidentPermitApplicationPrimaryApplicantDependentDetails1 = lblResidentPermitApplicationPrimaryApplicantDependentDetails.LoadResidentPermitApplicationPrimaryApplicantDependentDetails(lbusPermitApplication);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantDependentDetails1, lbusResidentPermitApplicationPrimaryApplicantDependentDetails));
        }


        public override Task<entResidentPermitApplicationPrimaryApplicantDetail> DependentValidation(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantDetail lbusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();

                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                    lbusResidentPermitApplicationPrimaryApplicantDetail=lblResidentPermitApplication.ValidateResidentDependantInfomation();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantDetail.GetProto());
        }

        #endregion

        #region CriminalOffenceDetails
        public override Task<entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> CreatePrimaryApplicantCriminalOffenceDetails(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> OpenPrimaryApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.OpenResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist> SavePrimaryApplicantCriminalOffenceDetails(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails=lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.SaveResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist> DeletePrimaryApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails=lblResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.DeleteResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails));
        }
        #endregion

        #region AssuredIncomeDetails
        public override Task<entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> CreatePrimaryApplicantAssuredIncomeDetails(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            try
            {
                lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> OpenPrimaryApplicantAssuredIncomeDetails(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_assured_income_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
                    lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.OpenResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList> SavePrimaryApplicantAssuredIncomeDetails(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
                lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails=lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.SaveResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList> DeletePrimaryApplicantAssuredIncomeDetails(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_assured_income_details_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
                    lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails=lblResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.DeleteResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetProto(lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails));
        }

        #endregion

        #region ApplicantPurposeToResideInFiji

        public override Task<entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> CreatePrimaryApplicantPurposeToResideInFijiDetails(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();

            try
            {
                lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetProto());


        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList> SavePrimaryApplicantPurposeToResideInFijiDetails(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
                lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.SaveResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji, lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> OpenPrimaryApplicantPurposeToResideInFijiDetails(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_purpose_to_reside_in_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
                    lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.OpenResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList> DeletePrimaryApplicantPurposeToResideInFijiDetails(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_purpose_to_reside_in_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
                    lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = lblResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.DeleteResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji, lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji));
        }

        #endregion

        #region ResidentApplicantFamilyDetailsOutsideFiji
        public override Task<entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> CreatePrimaryApplicantFamilyDetailsOutsideFiji(Empty request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();

            try
            {
                lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> OpenPrimaryApplicantFamilyDetailsOutsideFiji(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_family_details_outside_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
                    lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.OpenResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetProto());
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList> DeletePrimaryApplicantFamilyDetailsOutsideFiji(entLongData request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_family_details_outside_fiji_id = request.Data;
                    blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
                    lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.DeleteResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji));
        }

        public override Task<entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList> SavePrimaryApplicantFamilyDetailsOutsideFiji(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji request, ServerCallContext context)
        {
            List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetBus(request);
                blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
                lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = lblResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.SaveResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetProto(lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji));
        }

        #endregion

        public override Task<entResidentPermitApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entResidentPermitApplicationDeclarationList lentResidentPermitApplicationDeclarationList = new entResidentPermitApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lentResidentPermitApplicationDeclarationList = lblResidentPermitApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentResidentPermitApplicationDeclarationList);
        }

        public override Task<entResidentPermitApplicationCharactorDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entResidentPermitApplicationCharactorDeclarationList lentResidentPermitApplicationCharactorDeclarationList = new entResidentPermitApplicationCharactorDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lentResidentPermitApplicationCharactorDeclarationList = lblResidentPermitApplication.LoadResidentPermitCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentResidentPermitApplicationCharactorDeclarationList);
        }

        public override Task<entPermitApplication> LoadCharactorDeclarationComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
              lblResidentPermitApplication.LoadCharactorDeclarationComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entResidentPermitApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = new entResidentPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lentResidentPermitApplicationDocumentsList = lblResidentPermitApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentResidentPermitApplicationDocumentsList);
        }

        public override Task<entResidentPermitApplicationTermsAndConditionsList> LoadTermsAndConditionsBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entResidentPermitApplicationTermsAndConditionsList lentResidentPermitApplicationTermsAndConditionsList = new entResidentPermitApplicationTermsAndConditionsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
              lentResidentPermitApplicationTermsAndConditionsList = lblResidentPermitApplication.LoadTermsAndConditionsBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentResidentPermitApplicationTermsAndConditionsList);
        }


        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
              lblResidentPermitApplication.SaveApplicationDeclaration();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entByteData> PrintResidentPermitApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintResidentPermitApplication();
                    lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entPermitApplication> SaveApplicationTermsAndConditions(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lblResidentPermitApplication.SaveApplicationTermsAndConditions();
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
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lblResidentPermitApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SubmitResidentPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                lblResidentPermitApplication.SubmitResidentPermitApplication();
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

        public override Task<entResidentPermitApplicationDocuments> UploadDocumentusingReferenceType(entResidentPermitApplicationDocuments request, ServerCallContext context)
        {
            busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusResidentPermitApplicationDocuments.GetBus(request);
                lbusResidentPermitApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(lbusResidentPermitApplicationDocuments);
                 lblResidentPermitApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationDocuments.GetProto());
        }


        public override Task<entDDLData> LoadResidentPermitDiclaimerEligibilityList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
              lentDDLData = lblResidentPermitApplication.LoadResidentPermitDiclaimerEligibilityList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entDDLData> LoadResidentPermitDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
               lentDDLData = lblResidentPermitApplication.LoadDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entResidentPermitApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entResidentPermitDocumentDelete request, ServerCallContext context)
        {
            busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
            entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = new entResidentPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                if (request.DocmentDetailId > 0)
                {
                    lbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id = request.DocmentDetailId;
                    blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(lbusResidentPermitApplicationDocumentDetail);
                   lblResidentPermitApplicationDocumentDetail.OpenResidentPermitAppDocumentDetail();
                   lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentFile();
                   lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentDetail();

                    blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                  lblResidentPermitApplication.LoadPermitApplicationByResidentPermitApplicationId(request.ResidentPermitApplicationId);

                    if (lbusPermitApplication != null)
                    {
                        if (request.ResidentPermitApplicationId > 0 && request.SourceId > 0 && request.SourceValue != null)
                        {
                            if (!string.IsNullOrWhiteSpace(request.DateOfBirth))
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = Convert.ToDateTime(request.DateOfBirth);

                            }
                            else
                            {
                                lbusPermitApplication.idoBase.ReferenceDOB = null;
                            }
                         lentResidentPermitApplicationDocumentsList = lblResidentPermitApplication.LoadDocumentBasedonReferenceTypeAfterDelete(request.ResidentPermitApplicationId, request.SourceId, request.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentResidentPermitApplicationDocumentsList);
        }


        public override Task<entByteData> PrintCharacterDeclarationPDF(entPermitApplication request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
               byte[] larray = lblPermitApplication.PrintResidentPermitCharacterDeclaration();
               lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(new entByteData());
        }


        public override Task<entResidentPermitApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
        {
            busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail = new busResidentPermitApplicationDocumentDetail();
            busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                lbusResidentPermitApplicationDocumentDetail.errorMsgList = new List<uMessage>();
                lbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id = request.Data;

                blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(lbusResidentPermitApplicationDocumentDetail);
               lblResidentPermitApplicationDocumentDetail.OpenResidentPermitApplicationDocumentsDetail();
                lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id = lbusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_id;
                lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentFile();
             lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentDetail();

                blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(lbusResidentPermitApplicationDocuments);

                if(lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id > 0)
                {
                    lblResidentPermitApplicationDocuments.Open();
                    lblResidentPermitApplicationDocuments.LoadResidentPermitApplicationAdditionalDetails();
                }

                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusResidentPermitApplicationDocuments.GetProto());
        }

        #region Appeal 
        public override Task<entPermitApplication> ApplyAppealApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            lbusPermitApplication.GetBus(request);
            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lblPermitApplication.ApplyAppealApplication();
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
            return Task.FromResult(lblPermitApplication.ibusPermitApplication.GetProto());
        }
        public override Task<entPermitApplication> LoadAppealApplication(entLongData request, ServerCallContext context)
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = request.Data;
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                lblResidentPermitApplication.OpenResidentPermitApplication();
                lblResidentPermitApplication.SetRejectedApplicationNUmber();
                lblResidentPermitApplication.CalculateTATFromaWorkFlow();
                return Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        public override Task<entListString> LoadRejectionReason(entLongData request, ServerCallContext context)
        {
            entListString lentStringData = new entListString();
            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
            try
            {
                if (request.Data > 0)
                {
                    long Permit_Application_ID = request.Data;
                    blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(new busPermitApplication());
                    lentStringData = lblPermitApplication.LoadRejectionReason(Permit_Application_ID);
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
        #endregion

       
    }
}
