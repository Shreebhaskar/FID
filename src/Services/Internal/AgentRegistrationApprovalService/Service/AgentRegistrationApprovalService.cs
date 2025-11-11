using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.Workflow.Runtime;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;

namespace AgentRegistrationApprovalService
{
    public class AgentRegistrationApprovalService : RegistrationApprovalEntity.AgentRegistrationApprovalService.AgentRegistrationApprovalServiceBase
    {
        public AgentRegistrationApprovalService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region Agent Registration Search

        #region Get Initial Detail For Agent Registration Search
        
        public override Task<entDDLData> GetAgentRegistrationSearchInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentRegistrationConstants.AgentRegistration.industry_type_id + ","
     + AgentRegistrationConstants.AgentRegistration.organization_type_id + "," + AgentRegistrationConstants.AgentRegistration.status_id + "," +
     AgentRegistrationConstants.AgentRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentRegistrationConstants.AgentRegistration.industry_type_id, lentconfigValueList);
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
        #endregion

        #region Get Agent Registration Search
        public override Task<entAgentRegistrationSearchscreen> GetAgentRegistrationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busAgentRegistrationSearchScreen lbusAgentRegistrationSearchScreen = new busAgentRegistrationSearchScreen();
                return Task.FromResult(lbusAgentRegistrationSearchScreen.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Agent Registration
        public override Task<entAgentRegistrationSearchResults> SearchAgentRegistration(entAgentRegistrationSearchscreen aentAgentRegistrationSearchscreen, ServerCallContext aServerCallContext)
        {
            entAgentRegistrationSearchResults lentAgentRegistrationSearchResults = new entAgentRegistrationSearchResults();
            try
            {
                busAgentRegistrationSearchScreen lbusAgentRegistrationSearchScreen = new busAgentRegistrationSearchScreen();
                lbusAgentRegistrationSearchScreen.GetBus(aentAgentRegistrationSearchscreen);

                busAgentRegistrationSearchScreenSet lbusAgentRegistrationSearchScreenSet = new busAgentRegistrationSearchScreenSet();
                busSearchResultSet<busAgentRegistrationSearchScreenSet> result = new busSearchResultSet<busAgentRegistrationSearchScreenSet>();

                if (string.IsNullOrEmpty(lbusAgentRegistrationSearchScreen.isortcolumn))
                {
                    lbusAgentRegistrationSearchScreen.OrderByColumnName = "AR.AGENT_REGISTRATION_ID";
                    lbusAgentRegistrationSearchScreen.Ascending = false;
                }
                //lbusAgentRegistrationSearchScreen.Ascending = false;
                result = blBase.SearchResultSetByPage<busAgentRegistrationSearchScreenSet, busAgentRegistrationSearchScreen>(lbusAgentRegistrationSearchScreen);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        obj.color_code = blWorkflow.GetColorCodeBasedOnTAT(obj.total_tat_minutes, obj.completed_tat_minutes);
                        lentAgentRegistrationSearchResults.PlstentAgentRegistrationSearchResultset.Add(obj.GetProto());
                    }
                    lentAgentRegistrationSearchResults.TotalCount = result.TotalCount;
                    lentAgentRegistrationSearchResults.PageNumber = result.PageNumber;
                    lentAgentRegistrationSearchResults.PageSize = result.PageSize;
                }
                return Task.FromResult(lentAgentRegistrationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Agent Registration Detail

        #region Load Agent Registration And Childs

        public override async Task<entAgentRegistration> LoadAgentRegistrationWithAllChilds(entLongData alngAgentRegistrationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                lbusAgentRegistration.idoBase.agent_registration_id = alngAgentRegistrationId.Data;
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.LoadAgentRegistrationWithAllChilds();
                return await Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Agent Registration
        public override Task<entAgentRegistration> SaveAgentRegistration(entAgentRegistration aentAgentRegistration, ServerCallContext aServerCallContext)
        {
            try
            {
                busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                lbusAgentRegistration.GetBus(aentAgentRegistration);
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.SaveAgentRegistration();
                return Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        #region Agent Registration Document

        #region Save Agent Registration Document
        public override Task<entAgentRegistrationDocumentList> SaveAgentRegistrationDocument(entAgentRegistrationDocument aentAgentRegistrationDocument, ServerCallContext aServerCallContext)
        {
            busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
            List<busAgentRegistrationDocument> lstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();
            ApplicationWrapper.SetUserInfo();
            try
            {
                lbusAgentRegistrationDocument.GetBus(aentAgentRegistrationDocument);
                if (lbusAgentRegistrationDocument.userInfo == null)
                {
                    lbusAgentRegistrationDocument.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                DBInfo.iDBInfo.BeginTransaction();
                blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(lbusAgentRegistrationDocument);
                lstbusAgentRegistrationDocument = lblAgentRegistrationDocument.SaveAgentRegistrationDocument();
                if (lbusAgentRegistrationDocument.errorMsgList == null || lbusAgentRegistrationDocument.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusAgentRegistrationDocument.GetProto(lstbusAgentRegistrationDocument));
        }
        #endregion

        #region OpenAgentRegistrationDocument

        public override Task<entAgentRegistrationDocument> OpenAgentRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
            ApplicationWrapper.SetUserInfo();
            try
            {

                lbusAgentRegistrationDocument.idoBase.agent_registration_document_id = aDocumentId.Data;
                blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(lbusAgentRegistrationDocument);
                lblAgentRegistrationDocument.OpenAgentRegistrationDocument();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentRegistrationDocument.GetProto());
        }

        #endregion

        #region View Agent Registration Document

        public override Task<entByteData> ViewAgentRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {

                busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
                lbusAgentRegistrationDocument.idoBase.agent_registration_document_id = aDocumentId.Data;
                blAgentRegistrationDocument lblAgentRegistrationDocument = new blAgentRegistrationDocument(lbusAgentRegistrationDocument);
                //lblAgentRegistrationDocument.ViewAgentRegistrationDocument();

                byte[] ViewResult = lblAgentRegistrationDocument.ViewAgentRegistrationDocument();
                lentByteData.ContentType = lbusAgentRegistrationDocument.ientDocumentFile.DocumentType;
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

        #region Agent Registration Notes

        #region Create New Agent Registration Notes

        public override Task<entAgentRegistrationNotes> CreateNewAgentRegistrationNotes(entLongStringData astrApplicationStatus, ServerCallContext aServerCallContext)
        {
            busAgentRegistrationNotes lbusAgentRegistrationNotes = new busAgentRegistrationNotes();
            ApplicationWrapper.SetUserInfo();
            try
            {
                blAgentRegistrationNotes lblAgentRegistrationNotes = new blAgentRegistrationNotes(lbusAgentRegistrationNotes);
                lblAgentRegistrationNotes.CreateNewAgentRegistrationNotes(astrApplicationStatus);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentRegistrationNotes.GetProto());
        }

        #endregion

        #region Save Agent Registration Notes
        public override async Task<entAgentRegistration> SaveAgentRegistrationNotes(entAgentRegistrationNotes aentAgentRegistrationNotes, ServerCallContext aServerCallContext)
        {
            busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busAgentRegistrationNotes lbusAgentRegistrationNotes = new busAgentRegistrationNotes();
                lbusAgentRegistrationNotes.GetBus(aentAgentRegistrationNotes);
                lbusAgentRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgentRegistration.idoBase.agent_registration_id = lbusAgentRegistrationNotes.idoBase.agent_registration_id;
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                DBInfo.iDBInfo.BeginTransaction();
                lblAgentRegistration.LoadAgentRegistrationWithAllChilds();
                lblAgentRegistration.SaveAgentRegistrationNotes(lbusAgentRegistrationNotes);
                if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusAgentRegistration.GetProto());
        }

        #endregion

        #endregion

        #region Agent Registration Assigned Officer

        #region Create Agent Registration Assigned Officer History
        public override Task<entAgentRegistrationAssignedOfficerHistory> CreateAgentRegistrationAssignedOfficerHistory(entAgentRegistrationAssignedOfficerHistory aentAgentRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            try
            {
                busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
                lbusAgentRegistrationAssignedOfficerHistory.GetBus(aentAgentRegistrationAssignedOfficerHistory);
                blAgentRegistrationAssignedOfficerHistory lblAgentRegistrationAssignedOfficerHistory = new blAgentRegistrationAssignedOfficerHistory(lbusAgentRegistrationAssignedOfficerHistory);
                lbusAgentRegistrationAssignedOfficerHistory.ilstentUserList = lblAgentRegistrationAssignedOfficerHistory.LoadUserListBasedonStatusFlowandGroup();
                return Task.FromResult(lbusAgentRegistrationAssignedOfficerHistory.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Agent Registration Assigned Officer Manual Assign
        public override async Task<entAgentRegistration> SaveAgentRegistrationAssignedOfficerManualAssign(entAgentRegistrationAssignedOfficerHistory aentAgentRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            entAgentRegistrationAssignedOfficerHistoryList lentAgentRegistrationAssignedOfficerHistoryList = new entAgentRegistrationAssignedOfficerHistoryList();
            busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
            busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction(); 

                lbusAgentRegistrationAssignedOfficerHistory.GetBus(aentAgentRegistrationAssignedOfficerHistory);
                lbusAgentRegistration.idoBase.agent_registration_id = lbusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id;
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.LoadAgentRegistrationWithAllChilds();
                if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                {
                    lblAgentRegistration.SaveAgentRegistrationAssignedOfficerManualAssign(lbusAgentRegistrationAssignedOfficerHistory);

                    //blAgentRegistrationAssignedOfficerHistory lblAgentRegistrationAssignedOfficerHistory = new blAgentRegistrationAssignedOfficerHistory(lbusAgentRegistrationAssignedOfficerHistory);

                    //if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                    //{
                    //    lentAgentRegistrationAssignedOfficerHistoryList = lblAgentRegistrationAssignedOfficerHistory.GetAllAgentRegistrationAssignOfficerHistory();
                    //}
                    //else
                    //{
                    //    ApplicationWrapper.Messages.SetMessages(lbusAgentRegistrationAssignedOfficerHistory, aentAgentRegistrationAssignedOfficerHistory);
                    //    lentAgentRegistrationAssignedOfficerHistoryList.Msg = aentAgentRegistrationAssignedOfficerHistory.Msg;
                    //}
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Save Agent Registration Assigned Officer Self Assign
        public override async Task<entAgentRegistration> SaveAgentRegistrationAssignedOfficerSelfAssign(entAgentRegistrationAssignedOfficerHistory aentAgentRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            entAgentRegistrationAssignedOfficerHistoryList lentAgentRegistrationAssignedOfficerHistoryList = new entAgentRegistrationAssignedOfficerHistoryList();
            busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
            busAgentRegistrationAssignedOfficerHistory lbusAgentRegistrationAssignedOfficerHistory = new busAgentRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusAgentRegistrationAssignedOfficerHistory.GetBus(aentAgentRegistrationAssignedOfficerHistory);
                lbusAgentRegistration.idoBase.agent_registration_id = lbusAgentRegistrationAssignedOfficerHistory.idoBase.agent_registration_id;
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                lblAgentRegistration.LoadAgentRegistrationWithAllChilds();
                if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                {
                    lblAgentRegistration.SaveAgentRegistrationAssignedOfficerSelfAssign(lbusAgentRegistrationAssignedOfficerHistory);

                    //blAgentRegistrationAssignedOfficerHistory lblAgentRegistrationAssignedOfficerHistory = new blAgentRegistrationAssignedOfficerHistory(lbusAgentRegistrationAssignedOfficerHistory);

                    //if (lbusAgentRegistration.errorMsgList == null || lbusAgentRegistration.errorMsgList.Count == 0)
                    //{
                    //    lentAgentRegistrationAssignedOfficerHistoryList = lblAgentRegistrationAssignedOfficerHistory.GetAllAgentRegistrationAssignOfficerHistory();
                    //}
                    //else
                    //{
                    //    ApplicationWrapper.Messages.SetMessages(lbusAgentRegistrationAssignedOfficerHistory, aentAgentRegistrationAssignedOfficerHistory);
                    //    lentAgentRegistrationAssignedOfficerHistoryList.Msg = aentAgentRegistrationAssignedOfficerHistory.Msg;
                    //}
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusAgentRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        #region Agent Registration Email History

        #region Load Agent Registration EmailHistoryByEmailHistoryId
        public override Task<entAgentRegistrationEmailHistory> LoadAgentRegistrationEmailHistoryByEmailHistoryId(entLongData alngAgentRegistrationEmailHistoryId, ServerCallContext context)
        {
            busAgentRegistrationEmailHistory lbusAgentRegistrationEmailHistory = new busAgentRegistrationEmailHistory();
            try
            {
                if (alngAgentRegistrationEmailHistoryId.Data > 0)
                {
                    lbusAgentRegistrationEmailHistory.idoBase.agent_registration_email_history_id = alngAgentRegistrationEmailHistoryId.Data;
                    blAgentRegistrationEmailHistory lblAgentRegistrationEmailHistory = new blAgentRegistrationEmailHistory(lbusAgentRegistrationEmailHistory);
                    lblAgentRegistrationEmailHistory.OpenAgentRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusAgentRegistrationEmailHistory.GetProto());
        }
        #endregion

        #endregion

        #region DownloadAgentregistrationSearchScreenResultData

        public override Task<entByteData> DownloadAgentregistrationSearchScreenResultData(entAgentRegistrationSearchscreen aentAgentRegistrationSearchscreen, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busAgentRegistrationSearchScreen lbusAgentRegistrationSearchScreen = new busAgentRegistrationSearchScreen();
                blAgentRegistration lblAgentRegistration = new blAgentRegistration(new busAgentRegistration());
                lbusAgentRegistrationSearchScreen.GetBus(aentAgentRegistrationSearchscreen);
                lbusAgentRegistrationSearchScreen.PageNumber = 0;
                lbusAgentRegistrationSearchScreen.PageSize = 0;

                ApplicationWrapper.GenerateAgentRegistrationSearchResultsAsExcel(lbusAgentRegistrationSearchScreen, out string lFileName, out byte[] lbyte);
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
    }
}
