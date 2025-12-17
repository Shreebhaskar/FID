using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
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

namespace StudyApplicationService
{
    public class StudyPermitApplicationService : PermitApplicationEntityService.StudyPermitApplicationService.StudyPermitApplicationServiceBase
    {
        public StudyPermitApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }


        #region GetPermitApplicationInitialData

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
                    + "," + PermitApplicationConstants.PermitApplication.StudyPermitInstituteType
                     + "," + PermitApplicationConstants.PermitApplication.Type_Of_Business_id
                      + "," + PermitApplicationConstants.PermitApplication.StudyPermitSponsershipsType
                       + "," + PermitApplicationConstants.PermitApplication.studyPermitInstitutionName
                        + "," + PermitApplicationConstants.PermitApplication.StudyPermitSecondarySchoolType
                         + "," + PermitApplicationConstants.PermitApplication.StudyPermitSponsershiptype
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

                lentDDL = new entDDL().GetConfigValuesfromlistForstudyPermit("DDLTypeOfPermit", PermitApplicationConstants.PermitApplication.type_of_permit_id, lentconfigValueList);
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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStudyPermitInstituteType", PermitApplicationConstants.PermitApplication.StudyPermitInstituteType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStudyPermitSponsershipType", PermitApplicationConstants.PermitApplication.StudyPermitSponsershipsType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLstudyPermitInstitutionName", PermitApplicationConstants.PermitApplication.studyPermitInstitutionName, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);


                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStudyPermitSecondarySchoolType", PermitApplicationConstants.PermitApplication.StudyPermitSecondarySchoolType, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLStudyPermitSponsershiptype", PermitApplicationConstants.PermitApplication.StudyPermitSponsershiptype, lentconfigValueList);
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
        public override Task<entStudyPermitApplicationSearch> CreateNewStudyPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            busStudyPermitApplicationSearch lbusPermitApplicationSearch = new busStudyPermitApplicationSearch();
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
                lbusStudyPermitApplicationSearch.Ascending = false;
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
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationSearchResult);
        }
        #endregion

        #region CreateNewPermitApplication

        public override Task<entPermitApplication> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.CreateNewStudyPermitApplication();
                lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                lbusPermitApplication.idoBase.application_category_value = request.StrData3;
                lbusPermitApplication.idoBase.permit_category_value = "STUPR";
                if (lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value||
                    lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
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
                lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                lbusPermitApplication.idoBase.permit_type_value = request.StrData4;

                lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value = request.StrData5;
                lbusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value = request.StrData6;
                lbusPermitApplication.idoBase.exisiting_permit_number = request.StrData8;
                lbusPermitApplication.idoBase.external_status_value = "PENSU";
                lbusPermitApplication.idoBase.is_appeal_submit_validation_required = "Y";

                lblStudyPermitApplication.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }
        #endregion

        #region OpenPermitApplication
        public override Task<entPermitApplication> OpenPermitApplication(entLongData request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {   
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                    lblStudyPermitApplication.OpenStudyPermitApplication();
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

                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.SaveStudyPermitApplication();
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

        #region StudyPermitApplicationPrimaryApplicantPreviousVisitToFiji
        public override Task<entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> CreatePrimaryApplicantPreviousVisitToFijiDetails(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList> SavePrimaryApplicantPreviousVisitToFijiDetails(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji=lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.SavePrimaryApplicantPreviousVisitToFijiDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto(lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji,lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> OpenPrimaryApplicantPreviousVisitToFijiDetails(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_previous_visit_to_fiji_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.OpenPrimaryApplicantPreviousVisitToFijiDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList> DeletePrimaryApplicantPreviousVisitToFijiDetails(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_previous_visit_to_fiji_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = lblStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.DeletePrimaryApplicantPreviousVisitToFijiDetails();               
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetProto(lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji, lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji));
        }

        #endregion

        #region StudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade
        public override Task<entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> CreatePrimaryApplicantResidentialAddressOfDecade(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new Master.Entity.entAddress();
                lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new Master.Entity.entAddress();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist> SavePrimaryApplicantResidentialAddressOfDecade(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.SaveStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto(lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> OpenPrimaryApplicantResidentialAddressOfDecade(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_residential_address_of_decade_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.OpenStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist> DeletePrimaryApplicantResidentialAddressOfDecade(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_residential_address_of_decade_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade=lblStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.DeleteStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto(lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
        }

        #endregion

        #region StudyPermitApplicationPrimaryApplicantContactDetailInFiji

        public override Task<entStudyPermitApplicationPrimaryApplicantContactDetailInFiji> CreatePrimaryApplicantContactDetailInFiji(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
                lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = new Master.Entity.entAddress();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList> SavePrimaryApplicantContactDetailInFiji(entStudyPermitApplicationPrimaryApplicantContactDetailInFiji request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantContactDetailInFiji lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new blStudyPermitApplicationPrimaryApplicantContactDetailInFiji(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
                lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji=lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji.SaveStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji, lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantContactDetailInFiji> OpenPrimaryApplicantContactDetailInFiji(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantContactDetailInFiji lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new blStudyPermitApplicationPrimaryApplicantContactDetailInFiji(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
                    lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji.OpenStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList> DeletePrimaryApplicantContactDetailInFiji(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_contact_detail_in_fiji_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantContactDetailInFiji lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new blStudyPermitApplicationPrimaryApplicantContactDetailInFiji(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
                    lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji=lblStudyPermitApplicationPrimaryApplicantContactDetailInFiji.DeleteStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetProto(lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji, lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji));
        }

        #endregion

        #region StudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication

        public override Task<entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> CreatePrimaryApplicantDetailsToCompleteApplication(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList> SavePrimaryApplicantDetailsToCompleteApplication(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication=lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.SaveStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> OpenPrimaryApplicantDetailsToCompleteApplication(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_details_to_complete_application_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                    lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.OpenStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList> DeletePrimaryApplicantDetailsToCompleteApplication(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_details_to_complete_application_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                    lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication=lblStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.DeleteStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication, lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
        }

        #endregion

        #region StudyPermitApplicationPrimaryApplicantDependentDetails
        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetails> CreatePrimaryApplicantDependentDetails(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetailsList> SavePrimaryApplicantDependentDetails(entStudyPermitApplicationPrimaryApplicantDependentDetails request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                lstbusStudyPermitApplicationPrimaryApplicantDependentDetails=lblStudyPermitApplicationPrimaryApplicantDependentDetails.SaveStudyPermitApplicationPrimaryApplicantDetail();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDependentDetails, lbusStudyPermitApplicationPrimaryApplicantDependentDetails));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetails> OpenPrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                    lblStudyPermitApplicationPrimaryApplicantDependentDetails.OpenStudyPermitApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetailsList> DeletePrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                    lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = lblStudyPermitApplicationPrimaryApplicantDependentDetails.DeleteStudyPermitApplicationPrimaryApplicantDependentDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDependentDetails, lbusStudyPermitApplicationPrimaryApplicantDependentDetails));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantDependentDetailsList> LoadPrimaryApplicantDependentDetails(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails1 = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
            try
            {
                if (request.Data > 0)
                {
                    blStudyPermitApplicationPrimaryApplicantDependentDetails lblStudyPermitApplicationPrimaryApplicantDependentDetails = new blStudyPermitApplicationPrimaryApplicantDependentDetails(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                    lstbusStudyPermitApplicationPrimaryApplicantDependentDetails1=lblStudyPermitApplicationPrimaryApplicantDependentDetails.LoadStudyPermitApplicationPrimaryApplicantDependentDetails(request.Data);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantDependentDetails1, lbusStudyPermitApplicationPrimaryApplicantDependentDetails));
        }

        #endregion

        #region StudyPermitApplicationPrimaryApplicantCriminalOffenceDetails
        public override Task<entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> CreatePrimaryApplicantCriminalOffenceDetails(Empty request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList> SavePrimaryApplicantCriminalOffenceDetails(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(request);
                blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails=lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.SaveStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails));
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> OpenPrimaryApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.OpenStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto());
        }

        public override Task<entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList> DeletePrimaryApplicantCriminalOffenceDetails(entLongData request, ServerCallContext context)
        {
            List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
            try
            {
                if (request.Data > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    DBInfo.iDBInfo.BeginTransaction();
                    lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_criminal_offence_details_id = request.Data;
                    blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails=lblStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.DeleteStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetProto(lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails));
        }

        #endregion


        public override Task<entStudyPermitApplicationDeclarationList> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entStudyPermitApplicationDeclarationList lentStudyPermitApplicationDeclarationList = new entStudyPermitApplicationDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentStudyPermitApplicationDeclarationList=lblStudyPermitApplication.LoadApplicationDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationDeclarationList);
        }

        public override Task<entStudyPermitApplicationCharactorDeclarationList> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entStudyPermitApplicationCharactorDeclarationList lentStudyPermitApplicationCharactorDeclarationList = new entStudyPermitApplicationCharactorDeclarationList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentStudyPermitApplicationCharactorDeclarationList=lblStudyPermitApplication.LoadStudyPermitCharactorDeclarationBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationCharactorDeclarationList);
        }

        public override Task<entPermitApplication> LoadCharactorDeclarationComments(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.LoadCharactorDeclarationComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entStudyPermitApplicationDocumentsList> LoadDocumentBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = new entStudyPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentStudyPermitApplicationDocumentsList = lblStudyPermitApplication.LoadDocumentBasedonReferenceType(lbusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationDocumentsList);
        }

        public override Task<entStudyPermitApplicationTermsAndConditionsList> LoadTermsAndConditionsBasedonReferenceType(entPermitApplication request, ServerCallContext context)
        {
            entStudyPermitApplicationTermsAndConditionsList lentStudyPermitApplicationTermsAndConditionsList = new entStudyPermitApplicationTermsAndConditionsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentStudyPermitApplicationTermsAndConditionsList = lblStudyPermitApplication.LoadTermsAndConditionsBasedonReferenceType();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationTermsAndConditionsList);
        }


        public override Task<entPermitApplication> SaveApplicationDeclaration(entPermitApplication request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.SaveApplicationDeclaration();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entByteData> PrintStudyPermitApplication(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request != null && request.Data > 0)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    byte[] larray = lblPermitApplication.PrintStudyPermitApplication();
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
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.SaveApplicationTermsAndConditions();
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
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.SaveCharactorDeclarationWithComments();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
        }

        public override Task<entPermitApplication> SubmitStudyPermitApplication(entPermitApplication request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.SubmitStudyPermitApplication();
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

        public override Task<entStudyPermitApplicationDocuments> UploadDocumentusingReferenceType(entStudyPermitApplicationDocuments request, ServerCallContext context)
        {
            busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusStudyPermitApplicationDocuments.GetBus(request);
                lbusStudyPermitApplicationDocuments.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(lbusStudyPermitApplicationDocuments);
                lblStudyPermitApplicationDocuments.UploadDocumentusingReferenceType();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationDocuments.GetProto());
        }


        public override Task<entDDLData> LoadstudyPermitDiclaimerEligibilityList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentDDLData=lblStudyPermitApplication.LoadstudyPermitDiclaimerEligibilityList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entDDLData> LoadstudyPermitDiclaimerDocumentList(entPermitApplication request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.GetBus(request);
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lentDDLData=lblStudyPermitApplication.LoadstudyPermitDiclaimerDocumentsList();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }


        public override Task<entStudyPermitApplicationDocumentsList> DeleteApplicationDocumentBasedOnParameter(entStudyPermitDocumentDelete request, ServerCallContext context)
        {
            busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
            entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = new entStudyPermitApplicationDocumentsList();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                if (request.DocmentDetailId > 0)
                {
                    lbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id = request.DocmentDetailId;
                    blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(lbusStudyPermitApplicationDocumentsDetail);
                    lblStudyPermitApplicationDocumentsDetail.OpenStudyPermitAppDocumentDetail();
                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentFile();
                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentDetail();

                    blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                    lblStudyPermitApplication.LoadPermitApplicationBystudyPermitApplicationId(request.StudyPermitApplicationId);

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
                            lentStudyPermitApplicationDocumentsList = lblStudyPermitApplication.LoadDocumentBasedonReferenceTypeAfterDelete(request.StudyPermitApplicationId, request.SourceId, request.SourceValue);
                        }
                    }

                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStudyPermitApplicationDocumentsList);
        }


        public override Task<entByteData> PrintCharacterDeclarationPDF(entPermitApplication request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.GetBus(request);
                blWorkPermitApplication lblPermitApplication = new blWorkPermitApplication(lbusPermitApplication);
                byte[] larray = lblPermitApplication.PrintStudyPermitCharacterDeclaration();
                lentByteData.ByteData = ByteString.CopyFrom(larray.ToArray());
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }


        public override Task<entStudyPermitApplicationDocuments> DeleteApplicationAdditonalInfoDocument(entLongData request, ServerCallContext context)
        {
            busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
            busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
            try
            {
                ApplicationWrapper.SetUserInfo();
                DBInfo.iDBInfo.BeginTransaction();
                busWorkPermitApplication lbusWorkPermitApplication = new busWorkPermitApplication();
                lbusStudyPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();
                lbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id = request.Data;
                blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(lbusStudyPermitApplicationDocumentsDetail);
                lblStudyPermitApplicationDocumentsDetail.OpenStudyPermitApplicationDocumentsDetail();
                lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id = lbusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_id;
                lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentFile();
                lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentDetail();

                blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(lbusStudyPermitApplicationDocuments);
                if (lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id > 0)
                {
                    lblStudyPermitApplicationDocuments.Open();
                    lblStudyPermitApplicationDocuments.LoadStudyPermitApplicationAdditionalDetails();
                }


                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusStudyPermitApplicationDocuments.GetProto());
        }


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
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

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
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                lbusPermitApplication.idoBase.permit_application_id = request.Data;
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                lblStudyPermitApplication.OpenStudyPermitApplication();
                lblStudyPermitApplication.SetRejectedApplicationNUmber();
                lblStudyPermitApplication.CalculateTATFromaWorkFlow();
                
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplication.GetProto());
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


        public override Task<entStringData> GetEmailIdfromMetadataBasedOnConfiguration(entString2Int1 request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                lentStringData.Data = AdminWrapper.GetMetadataValueUsingConfigIdAndConfigConstandMetaDataName(request.Data1, request.Data2,"mail_id");
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

    }
}
