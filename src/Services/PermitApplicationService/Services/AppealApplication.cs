using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using System;
using ApplicationUtility;
using Galaxy.BaseObjects;
using ExternalBusinessLogics;

namespace PermitApplicationService
{
    [Authorize]
    public class AppealApplicationService : ApplicationEntity.AppealApplicationService.AppealApplicationServiceBase
    {
        public AppealApplicationService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region Appeal Application Search

        #region Get Initial Detail For Agent Registration Search
        public override Task<entDDLData> GetInitialDataAppealApplication(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AppealApplicationConstants.AppealApplication.industry_type_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AppealApplicationConstants.AppealApplication.organization_type_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AppealApplicationConstants.AppealApplication.status_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentSearchStatus", AppealApplicationConstants.AppealApplication.search_status_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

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
        #endregion

        #region Get Appeal Application Search
        public override Task<entAppealApplicationSearch> CreateNewAppealApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busAppealApplicationSearch lbusAppealApplicationSearch = new busAppealApplicationSearch();
                return Task.FromResult(lbusAppealApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Appeal Application
        public override Task<entAppealApplicationSearchResults> SearchAppealApplication(entAppealApplicationSearch aentAppealApplicationSearch, ServerCallContext aServerCallContext)
        {
            entAppealApplicationSearchResults lentAppealApplicationSearchResults = new entAppealApplicationSearchResults();
            try
            {
                busAppealApplicationSearch lbusAppealApplicationSearch = new busAppealApplicationSearch();
                lbusAppealApplicationSearch.GetBus(aentAppealApplicationSearch);

                busAppealApplicationSearchSet lbusAppealApplicationSearchSet = new busAppealApplicationSearchSet();
                busSearchResultSet<busAppealApplicationSearchSet> result = new busSearchResultSet<busAppealApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusAppealApplicationSearch.isortcolumn))
                {
                    lbusAppealApplicationSearch.OrderByColumnName = "AR.APPEAL_APPLICATION_ID";
                    lbusAppealApplicationSearch.Ascending = false;
                }
                lbusAppealApplicationSearch.Ascending = false;
                result = blBase.SearchResultSetByPage<busAppealApplicationSearchSet, busAppealApplicationSearch>(lbusAppealApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentAppealApplicationSearchResults.PlstentAppealApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentAppealApplicationSearchResults.TotalCount = result.TotalCount;
                    lentAppealApplicationSearchResults.PageNumber = result.PageNumber;
                    lentAppealApplicationSearchResults.PageSize = result.PageSize;
                }
                return Task.FromResult(lentAppealApplicationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Appeal Application

        #region Create New Appeal Application 
        public override Task<entAppealApplication> CreateNewAppealApplication(entLongData aPermitApplicationID, ServerCallContext aServerCallContext)
        {
            try
            {
                busAppealApplication lbusAppealApplication = new busAppealApplication();
                lbusAppealApplication.idoBase.peremit_application_id = aPermitApplicationID.Data;
                blAppealApplication lblAppealApplication = new blAppealApplication(lbusAppealApplication);
                lblAppealApplication.SetDefaultValuesForAppealApplication();
                lblAppealApplication.LoadAllRejectedDocumentsFromRejectLetter();

                return Task.FromResult(lbusAppealApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Submit Appeal Application 
        public override Task<entAppealApplication> SubmitAppealApplication(entAppealApplication aentAppealApplication, ServerCallContext aServerCallContext)
        {
            try
            {
                busAppealApplication lbusAppealApplication = new busAppealApplication();
                lbusAppealApplication.GetBus(aentAppealApplication);
                blAppealApplication lblAppealApplication = new blAppealApplication(lbusAppealApplication);
                //lblAppealApplication.SubmitAppealApplication();
                return Task.FromResult(lbusAppealApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Load Appeal Application 
        public override Task<entAppealApplication> LoadAppealApplication(entLongData aPermitApplicationID, ServerCallContext aServerCallContext)
        {
            try
            {
                busAppealApplication lbusAppealApplication = new busAppealApplication();
                lbusAppealApplication.idoBase.peremit_application_id = aPermitApplicationID.Data;
                blAppealApplication lblAppealApplication = new blAppealApplication(lbusAppealApplication);
                lblAppealApplication.LoadAppealApplication();

                return Task.FromResult(lbusAppealApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #endregion

    }
}
