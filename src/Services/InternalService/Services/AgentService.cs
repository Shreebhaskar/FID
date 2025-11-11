using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using ApplicationUtility;
using Google.Protobuf;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;

namespace InternalService
{
    public class AgentService : ApplicationEntity.AgentService.AgentServiceBase
    {
        public AgentService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Agent

        #region GetAgentInitialData

        public override Task<entDDLData> GetAgentInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentConstants.Agent.industry_type_id + ","
                + AgentConstants.Agent.organization_type_id + "," + AgentConstants.Agent.active_inactive_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentConstants.Agent.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AgentConstants.Agent.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AgentConstants.Agent.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewAgentSearch

        public override Task<entAgentSearch> CreateNewAgentSearch(Empty empty, ServerCallContext context)
        {
            busAgentSearch lbusAgentSearch = new busAgentSearch();
            return Task.FromResult(lbusAgentSearch.GetProto());
        }
        #endregion

        #region SearchAgent

        public override Task<entAgentSearchResult> SearchAgent(entAgentSearch lAgentSearch, ServerCallContext context)
        {
            entAgentSearchResult lentAgentSearchResult = new entAgentSearchResult();
            try
            {
                busAgentSearch lbusAgentSearch = new busAgentSearch();
                busSearchResultSet<busAgentSearchSet> result = blBase.SearchResultSetByPage<busAgentSearchSet, busAgentSearch>(lbusAgentSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentAgentSearchResult.PlstentAgentSearchResultset.Add(obj.GetProto());
                    }
                    lentAgentSearchResult.TotalCount = result.TotalCount;
                    lentAgentSearchResult.PageNumber = result.PageNumber;
                    lentAgentSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentAgentSearchResult);
        }
        #endregion

        #region OpenAgentWithChilds

        public override Task<entAgent> OpenAgentWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                lbusAgent.idoBase.agent_id = lentlongData.Data;
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.OpenAgentWithChilds();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region LoadAgentWithChildsByRefNo

        public override Task<entAgent> LoadAgentWithChildsByRefNo(entStringData lentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                if (lentStringData != null)
                {
                    lbusAgent.idoBase.agent_no = lentStringData.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lblAgent.LoadAgentWithChildsByRefNo();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region ViewAgentDocument

        public override Task<entByteData> ViewAgentDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                lbusAgentDocuments.idoBase.agent_document_id = aDocumentId.Data;
                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                byte[] ViewResult = lblAgentDocuments.ViewAgentDocument();
                lentByteData.ContentType = lbusAgentDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #endregion

        #region Common

        #region OpenAgentContact

        public override Task<entAgentContact> OpenAgentContact(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busAgentContact lbusAgentContacts = new busAgentContact();
            try
            {
                lbusAgentContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgentContacts.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusAgentContacts.idoBase.agent_contact_id = lentlongData.Data;
                    blAgentContact lblAgentContacts = new blAgentContact(lbusAgentContacts);
                    lblAgentContacts.OpenAgentContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgentContacts.GetProto());
        }

        #endregion

        #endregion

        #region Comments TAB

        #region Create New Agent Comments

        public override Task<entAgentComments> CreateNewAgentComments(Empty empty, ServerCallContext context)
        {
            busAgentComments lbusAgentComments = new busAgentComments();
            return Task.FromResult(lbusAgentComments.GetProto());
        }

        #endregion

        #region Save Agent Comments
        public override async Task<entAgentComments> SaveAgentComments(entAgentComments aentAgentComments, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busAgentComments lbusAgentComments = new busAgentComments();
                lbusAgentComments.GetBus(aentAgentComments);
                lbusAgentComments.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgentComments lblAgentComments = new blAgentComments(lbusAgentComments);
                lblAgentComments.Save();
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusAgentComments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion

    }
}
