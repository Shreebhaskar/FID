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
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;

namespace EmployerAgentConatctService
{
    [Authorize]
    public class AgentContactService : AgentEntityService.AgentContactService.AgentContactServiceBase
    {
        public AgentContactService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region AgentContact

        #region GetAgentContactInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetAgentContactInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentConstants.Agent.active_inactive_status_id + "," +
                    AgentConstants.Agent.contact_type_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id + "," +
                    MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentContactStatus", AgentConstants.Agent.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentContactType", AgentConstants.Agent.contact_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCityVillage", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewAgentContactSearch

     //   [AllowAnonymous]
        public override Task<entAgentContactSearch> CreateNewAgentContactSearch(Empty empty, ServerCallContext context)
        {
            busAgentContactSearch lbusAgentContactSearch = new busAgentContactSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusAgentContactSearch.GetProto());
        }
        #endregion

        #region SearchAgentContact

     //   [AllowAnonymous]
        public override Task<entAgentContactSearchResult> SearchAgentContact(entAgentContactSearch lAgentContactSearch, ServerCallContext context)
        {
            entAgentContactSearchResult lentAgentContactSearchResult = new entAgentContactSearchResult();
            try
            {
                busAgentContactSearch lbusAgentContactSearch = new busAgentContactSearch();
                lbusAgentContactSearch.GetBus(lAgentContactSearch);
                if (string.IsNullOrEmpty(lbusAgentContactSearch.isortcolumn))
                {
                    lbusAgentContactSearch.OrderByColumnName = "AAC.AGENT_CONTACT_ID";
                    lbusAgentContactSearch.Ascending = false;
                }
                busSearchResultSet<busAgentContactSearchSet> result = blBase.SearchResultSetByPage<busAgentContactSearchSet, busAgentContactSearch>(lbusAgentContactSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentAgentContactSearchResult.PlstentAgentContactSearchResultset.Add(obj.GetProto());
                    }
                    lentAgentContactSearchResult.TotalCount = result.TotalCount;
                    lentAgentContactSearchResult.PageNumber = result.PageNumber;
                    lentAgentContactSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentAgentContactSearchResult);
        }
        #endregion

        #region CreateNewAgentContact

     //   [AllowAnonymous]
        public override Task<entAgentContact> CreateNewAgentContact(Empty empty, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                lblAgentContact.CreateNewAgentContact();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #endregion

        #region SaveAgentContact

     //   [AllowAnonymous]
        public override Task<entAgentContact> SaveAgentContact(entAgentContact aentAgentContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (aentAgentContact != null)
                {
                    lbusAgentContact.GetBus(aentAgentContact);
                    lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblAgentContact.SaveAgentContact();
                    if (lbusAgentContact.errorMsgList == null || lbusAgentContact.errorMsgList.Count == 0)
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


            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #endregion

        #region SaveAgentContactProfile

     //   [AllowAnonymous]
        public override Task<entAgentContact> SaveAgentContactProfile(entAgentContact aentAgentContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                lbusAgentContact.GetBus(aentAgentContact);
                lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                lblAgentContact.UploadContactPhoto();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #endregion

        #region OpenAgentContact

     //   [AllowAnonymous]
        public override Task<entAgentContact> OpenAgentContact(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                lbusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgentContact.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {
                    lbusAgentContact.idoBase.agent_contact_id = aentLongData.Data;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.OpenAgentContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #endregion

        #region DeleteAgentContact

     //   [AllowAnonymous]
        public override Task<entAgentContact> DeleteAgentContact(entLongData aentLongData, ServerCallContext context)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusAgentContact.GetProto());
        }
        #endregion

        #endregion
    }
}
