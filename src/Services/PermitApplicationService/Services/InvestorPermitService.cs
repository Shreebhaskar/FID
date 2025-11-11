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

namespace PermitApplicationService
{
    [Authorize]
    public class InvestorPermitService : ApplicationEntity.InvestorPermitService.InvestorPermitServiceBase
    {
        public InvestorPermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Permit Application

        #region Common

        [AllowAnonymous]
        public override Task<entDDLData> GetInvestorPermitApplicationInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = string.Empty;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentRegistrationConstants.AgentRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AgentRegistrationConstants.AgentRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AgentRegistrationConstants.AgentRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentSearchStatus", AgentRegistrationConstants.AgentRegistration.search_status_id, lentconfigValueList);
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
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        [AllowAnonymous]
        public override Task<entPermitApplicationSearch> CreateNewInvestorPermitApplicationSearch(Empty request, ServerCallContext context)
        {
            busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
            try
            {
              
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusInvestorPermitApplicationSearch.GetProto());

        }

        #endregion

        #endregion
    }
}
