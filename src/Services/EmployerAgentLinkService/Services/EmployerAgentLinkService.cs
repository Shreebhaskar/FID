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

namespace EmployerAgentLinkService
{
    [Authorize]
    public class EmployerAgentLinkService : EmployerEntityService.EmployerAgentLinkService.EmployerAgentLinkServiceBase
    {
        public EmployerAgentLinkService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region EmployerAgentLink

        #region GetEmployerAgentLinkInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetEmployerAgentLinkInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerConstants.Employer.active_inactive_status_id.ToString();

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentLinkStatus", EmployerConstants.Employer.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewEmployerAgentLinkSearch


     //   [AllowAnonymous]
        public override Task<entEmployerAgentLinkSearch> CreateNewEmployerAgentLinkSearch(Empty empty, ServerCallContext context)
        {
            busEmployerAgentLinkSearch lbusEmployerAgentLinkSearch = new busEmployerAgentLinkSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerAgentLinkSearch.GetProto());
        }
        #endregion

        #region SearchEmployerAgentLink

     //   [AllowAnonymous]
        public override Task<entEmployerAgentLinkSearchResult> SearchEmployerAgentLink(entEmployerAgentLinkSearch lEmployerAgentLinkSearch, ServerCallContext context)
        {
            entEmployerAgentLinkSearchResult lentEmployerAgentLinkSearchResult = new entEmployerAgentLinkSearchResult();
            try
            {
                busEmployerAgentLinkSearch lbusEmployerAgentLinkSearch = new busEmployerAgentLinkSearch();
                lbusEmployerAgentLinkSearch.GetBus(lEmployerAgentLinkSearch);
                if (string.IsNullOrEmpty(lbusEmployerAgentLinkSearch.isortcolumn))
                {
                    lbusEmployerAgentLinkSearch.OrderByColumnName = "EAL.EMPLOYER_AGENT_LINK_ID";
                    lbusEmployerAgentLinkSearch.Ascending = false;
                }
                busSearchResultSet<busEmployerAgentLinkSearchSet> result = blBase.SearchResultSetByPage<busEmployerAgentLinkSearchSet, busEmployerAgentLinkSearch>(lbusEmployerAgentLinkSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerAgentLinkSearchResult.PlstentEmployerAgentLinkSearchResultset.Add(obj.GetProto());
                    }
                    lentEmployerAgentLinkSearchResult.TotalCount = result.TotalCount;
                    lentEmployerAgentLinkSearchResult.PageNumber = result.PageNumber;
                    lentEmployerAgentLinkSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerAgentLinkSearchResult);
        }
        #endregion

        #region CreateNewEmployerAgentLink

     //   [AllowAnonymous]
        public override Task<entEmployerAgentLink> CreateNewEmployerAgentLink(entLongData aentLongData, ServerCallContext context)
        {
            busEmployerAgentLink lbusEmployerAgentLink = new busEmployerAgentLink();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusEmployerAgentLink.idoBase.linked_by = aentLongData.Data;
                    
                    blEmployerAgentLink lblEmployerAgentLink = new blEmployerAgentLink(lbusEmployerAgentLink);
                    lblEmployerAgentLink.CreateNewEmployerAgentLink();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerAgentLink.GetProto());
        }
        #endregion

        #region GetAgentByAgentRefoNo

     //   [AllowAnonymous]
        public override Task<entAgent> GetAgentByAgentRefNo(entStringData aentStringData, ServerCallContext context)
        {
            busAgent lbusAgent = new busAgent();
            try
            {
                if (aentStringData != null && !string.IsNullOrWhiteSpace(aentStringData.Data))
                {
                    lbusAgent.idoBase.agent_no = aentStringData.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lbusAgent = lblAgent.GetAgentByAgentRefoNo();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region SaveEmployerAgentLink

     //   [AllowAnonymous]
        public override Task<entEmployerAgentLink> SaveEmployerAgentLink(entEmployerAgentLink aentEmployerAgentLink, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerAgentLink lbusEmployerAgentLink = new busEmployerAgentLink();
            try
            {
                lbusEmployerAgentLink.GetBus(aentEmployerAgentLink);
                lbusEmployerAgentLink.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerAgentLink lblEmployerAgentLink = new blEmployerAgentLink(lbusEmployerAgentLink);
                DBInfo.iDBInfo.BeginTransaction();
                lblEmployerAgentLink.SaveEmployerAgentLink();
                if (lbusEmployerAgentLink.errorMsgList == null || lbusEmployerAgentLink.errorMsgList.Count == 0)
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


            return Task.FromResult(lbusEmployerAgentLink.GetProto());
        }
        #endregion

        #region OpenEmployerAgentLink

     //   [AllowAnonymous]
        public override Task<entEmployerAgentLink> OpenEmployerAgentLink(entLongData aentLongData, ServerCallContext context)
        {
            busEmployerAgentLink lbusEmployerAgentLink = new busEmployerAgentLink();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusEmployerAgentLink.idoBase.employer_agent_link_id = aentLongData.Data;
                    blEmployerAgentLink lblEmployerAgentLink = new blEmployerAgentLink(lbusEmployerAgentLink);
                    lblEmployerAgentLink.OpenEmployerAgentLink();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerAgentLink.GetProto());
        }
        #endregion

        #region DeleteEmployerAgentLink

     //   [AllowAnonymous]
        public override Task<entEmployerAgentLink> DeleteEmployerAgentLink(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerAgentLink lbusEmployerAgentLink = new busEmployerAgentLink();
            try
            {
                if (aentLongData != null && aentLongData.Data > 0)
                {
                    lbusEmployerAgentLink.idoBase.employer_agent_link_id = aentLongData.Data;
                    lbusEmployerAgentLink.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerAgentLink lblEmployerAgentLink = new blEmployerAgentLink(lbusEmployerAgentLink);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblEmployerAgentLink.DeleteEmployerAgentLink();
                    if (lbusEmployerAgentLink.errorMsgList == null || lbusEmployerAgentLink.errorMsgList.Count == 0)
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


            return Task.FromResult(lbusEmployerAgentLink.GetProto());
        }
        #endregion

        #region SearchEmployerAgentLink
     //   [AllowAnonymous]
        public override Task<entEmployerAgentSearch> CreateNewEmployerAgentSearch(Empty empty, ServerCallContext context)
        {
            busEmployerAgentSearch lbusEmployerAgentSearch = new busEmployerAgentSearch();
            return Task.FromResult(lbusEmployerAgentSearch.GetProto());
        }
        #endregion

        #region SearchEmployerAgentLink

        //   [AllowAnonymous]
        public override Task<entEmployerAgentSearchResult> SearchEmployerAgent(entEmployerAgentSearch lentEmployerAgentSearch, ServerCallContext context)
        {
            entEmployerAgentSearchResult lentEmployerAgentSearchResult = new entEmployerAgentSearchResult();
            try
            {
                busEmployerAgentSearch lbusEmployerAgentSearch = new busEmployerAgentSearch();
                lbusEmployerAgentSearch.getbus(lentEmployerAgentSearch);
                //if (string.IsNullOrEmpty(lbusEmployerAgentSearch.isortcolumn))
                //{
                //    lbusEmployerAgentSearch.OrderByColumnName = "APA.APPLIED_BY_SOURCE_ID";
                //    lbusEmployerAgentSearch.Ascending = false;
                //}
                // lbusEmployerAgentSearch.agent_id =Convert.ToInt64(lbusEmployerAgentSearch.applied_by_source_id);
                //lbusEmployerAgentSearch.applied_by_source_id = "0";
               //lbusEmployerAgentSearch.agent_id = 62;
                busSearchResultSet<busEmployerAgentSearchResultSet> result = blBase.SearchResultSetByPage<busEmployerAgentSearchResultSet, busEmployerAgentSearch>(lbusEmployerAgentSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerAgentSearchResult.Result.Add(obj.GetProto());
                    }
                    lentEmployerAgentSearchResult.TotalCount = result.TotalCount;
                    lentEmployerAgentSearchResult.PageNumber = result.PageNumber;
                    lentEmployerAgentSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerAgentSearchResult);
        }
        #endregion


        #endregion
    }
}
