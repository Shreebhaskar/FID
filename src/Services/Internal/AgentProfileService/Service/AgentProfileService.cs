using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using ApplicationEntity;
using Galaxy.Common;
using Google.Protobuf;
using Galaxy.BaseModules;
using AdminUtility;
using ApplicationUtility;
using InternalBusinessLogics;

namespace AgentProfileService
{
    public class AgentProfileInternalService :AgentEntityService.AgentProfileInternalService.AgentProfileInternalServiceBase
    {
        public AgentProfileInternalService(IHttpContextAccessor context)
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
                lbusAgentSearch.GetBus(lAgentSearch);
                if (string.IsNullOrEmpty(lbusAgentSearch.isortcolumn))
                {
                    lbusAgentSearch.OrderByColumnName = "AGT.Agent_ID";
                    lbusAgentSearch.Ascending = false;
                }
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

        #region SaveAgentStatus

        public override Task<entAgent> SaveAgentStatus(entLongStringData lentLongStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                if (lentLongStringData?.Data > 0 && !string.IsNullOrWhiteSpace(lentLongStringData.Data1))
                {
                    lbusAgent.idoBase.agent_id = lentLongStringData.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lblAgent.SaveAgentStatus(lentLongStringData.Data1);
                }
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

        #region DownloadViewAgentScreenResultData

        public override Task<entByteData> DownloadViewAgentScreenResultData(entAgentSearch aentAgentSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busAgentSearch lbusAgentSearch = new busAgentSearch();
                lbusAgentSearch.GetBus(aentAgentSearch);
                lbusAgentSearch.PageNumber = 0;
                lbusAgentSearch.PageSize = 0;

                ApplicationWrapper.GenerateViewAgentSearchResultsAsExcel(lbusAgentSearch, out string lFileName, out byte[] lbyte);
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

        #region CreateNewPermitApplicationSearch

        //   [AllowAnonymous]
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

        //   [AllowAnonymous]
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
                    lbusPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                lbusPermitApplicationSearch.Ascending = false;
                lbusPermitApplicationSearch.SetAgentSourceId();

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

    }
}
