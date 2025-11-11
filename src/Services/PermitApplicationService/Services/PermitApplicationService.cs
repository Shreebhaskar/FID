using AdminUtility;
using ApplicationConstants;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using ApplicationEntity;
using ApplicationObjects;
using ExternalBusinessLogics;
using Galaxy.DBUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace PermitApplicationService
{
    [Authorize]
    public class PermitApplicationService : ApplicationEntity.PermitApplicationService.PermitApplicationServiceBase
    {
        public PermitApplicationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Permit Application

        #region Common

        #region GetPermitApplicationInitialData

        [AllowAnonymous]
        public override Task<entDDLData> GetPermitApplicationInitialData(Empty request, ServerCallContext context)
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
                    + "," + MasterConstants.Address.City_or_Village_Id;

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

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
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
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        #endregion

        #region CreateNewPermitApplicationSearch
        public override Task<entPermitApplicationSearch> CreateNewPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                return Task.FromResult(lbusPermitApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region SearchPermitApplication
        public override Task<entPermitApplicationSearchResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

                busPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busPermitApplicationSearchSet();
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearch.isortcolumn))
                {
                    lbusPermitApplicationSearch.OrderByColumnName = "AR.APPEAL_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                lbusPermitApplicationSearch.Ascending = false;
                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(lbusPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region CreateNewPermitApplication

        [AllowAnonymous]
        public override Task<entPermitApplication> CreateNewPermitApplication(entPassingParam request, ServerCallContext context)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.StrData1) && !string.IsNullOrWhiteSpace(request.StrData2) && !string.IsNullOrWhiteSpace(request.StrData3) && !string.IsNullOrWhiteSpace(request.StrData4) && request.LongData1 > 0 && request.LongData2 > 0)
                {
                    lbusPermitApplication.idoBase.applied_by_value = request.StrData1;
                    lbusPermitApplication.idoBase.application_type_value = request.StrData2;
                    lbusPermitApplication.idoBase.permit_type_value = request.StrData3;
                    lbusPermitApplication.idoBase.permit_category_value = request.StrData4;
                    lbusPermitApplication.idoBase.applied_for_employer_id = request.LongData1;
                    lbusPermitApplication.idoBase.applied_by_source_id = request.LongData2;
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.CreateNewPermitApplication();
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
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.SaveWorkPermitApplicationBasedOnStepNumber();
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

        #endregion

        #endregion
    }
}
