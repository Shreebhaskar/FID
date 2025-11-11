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
using AdminUtility;
using ApplicationUtility;
using InternalBusinessLogics;
using Galaxy.Workflow.Runtime;

namespace EmbassyRegistrationApprovalService
{
    [Authorize]
    public class EmbassyRegistrationApprovalService : RegistrationApprovalEntity.EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceBase 
    {
        public EmbassyRegistrationApprovalService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region JWT Token

        
        public override Task<entStringData> GetJwt(entCredential aentCredentials, ServerCallContext context)
        {
            //Authorize and then set the JWT and sent it across.
            JWTUserData userdata = new JWTUserData
            {
                user_login_id = aentCredentials.UserLoginId,
                user_serial_id = aentCredentials.UserSerialId,
                user_code = aentCredentials.Clientcode
            };
            string gtr = JsonUtility.SerializeObject(userdata);
            entStringData lStringData = new entStringData();
            lStringData.Data = StorageService.GenerateJWT(gtr, aentCredentials.UserLoginId);
            return Task.FromResult(lStringData);
        }
        #endregion

        #region Embassy Registration Search

        #region Get Initial Detail For Embassy Registration Search
        
        public override Task<entDDLData> GetEmbassyRegistrationSearchInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmbassyRegistrationConstants.EmbassyRegistration.industry_type_id + ","
     + EmbassyRegistrationConstants.EmbassyRegistration.organization_type_id + "," + EmbassyRegistrationConstants.EmbassyRegistration.status_id + "," +
     EmbassyRegistrationConstants.EmbassyRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id + "," + EmbassyRegistrationConstants.EmbassyRegistration.embassy_type;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyIndustryType", EmbassyRegistrationConstants.EmbassyRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyOrganizationType", EmbassyRegistrationConstants.EmbassyRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyStatus", EmbassyRegistrationConstants.EmbassyRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassySearchStatus", EmbassyRegistrationConstants.EmbassyRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyType", EmbassyRegistrationConstants.EmbassyRegistration.embassy_type, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region Get Embassy Registration Search
        
        public override Task<entEmbassyRegistrationSearchscreen> GetEmbassyRegistrationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busEmbassyRegistrationSearchScreen lbusEmbassyRegistrationSearchScreen = new busEmbassyRegistrationSearchScreen();
                return Task.FromResult(lbusEmbassyRegistrationSearchScreen.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Embassy Registration
        
        public override Task<entEmbassyRegistrationSearchResults> SearchEmbassyRegistration(entEmbassyRegistrationSearchscreen aentEmbassyRegistrationSearchscreen, ServerCallContext aServerCallContext)
        {
            entEmbassyRegistrationSearchResults lentEmbassyRegistrationSearchResults = new entEmbassyRegistrationSearchResults();
            try
            {
                busEmbassyRegistrationSearchScreen lbusEmbassyRegistrationSearchScreen = new busEmbassyRegistrationSearchScreen();
                lbusEmbassyRegistrationSearchScreen.GetBus(aentEmbassyRegistrationSearchscreen);

                busEmbassyRegistrationSearchScreenSet lbusEmbassyRegistrationSearchScreenSet = new busEmbassyRegistrationSearchScreenSet();
                busSearchResultSet<busEmbassyRegistrationSearchScreenSet> result = new busSearchResultSet<busEmbassyRegistrationSearchScreenSet>();

                if (string.IsNullOrEmpty(lbusEmbassyRegistrationSearchScreen.isortcolumn))
                {
                    lbusEmbassyRegistrationSearchScreen.OrderByColumnName = "EB.EMBASSY_REGISTRATION_ID";
                    lbusEmbassyRegistrationSearchScreen.Ascending = false;
                }
                //lbusEmbassyRegistrationSearchScreen.Ascending = false;
                result = blBase.SearchResultSetByPage<busEmbassyRegistrationSearchScreenSet, busEmbassyRegistrationSearchScreen>(lbusEmbassyRegistrationSearchScreen);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        obj.color_code = blWorkflow.GetColorCodeBasedOnTAT(obj.total_tat_minutes, obj.completed_tat_minutes);
                        lentEmbassyRegistrationSearchResults.PlstentEmbassyRegistrationSearchResultset.Add(obj.GetProto());
                    }
                    lentEmbassyRegistrationSearchResults.TotalCount = result.TotalCount;
                    lentEmbassyRegistrationSearchResults.PageNumber = result.PageNumber;
                    lentEmbassyRegistrationSearchResults.PageSize = result.PageSize;
                }
                return  Task.FromResult(lentEmbassyRegistrationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Embassy Registration Detail

        #region Save Embassy Registration

        public override async Task<entEmbassyRegistration> SaveEmbassyRegistration(entEmbassyRegistration aentEmbassyRegistration, ServerCallContext aServerCallContext)
        {
            busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
            ApplicationWrapper.SetUserInfo();
            try
            {
                lbusEmbassyRegistration.GetBus(aentEmbassyRegistration);
                lbusEmbassyRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                DBInfo.iDBInfo.BeginTransaction();
                lblEmbassyRegistration.SaveEmbassyRegistrationBasicInfo();
                if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusEmbassyRegistration.GetProto());
        }

        #endregion

        #region Load Embassy Registration And Childs

        public override async Task<entEmbassyRegistration> LoadEmbassyRegistrationWithAllChilds(entLongData alngEmbassyRegistrationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                lbusEmbassyRegistration.idoBase.embassy_registration_id = alngEmbassyRegistrationId.Data;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                lblEmbassyRegistration.LoadEmbassyRegistrationWithAllChilds();
                return await Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #endregion

        #region Embassy Registration Document

        #region Save Embassy Registration Document
        public override Task<entEmbassyRegistrationDocumentList> SaveEmbassyRegistrationDocument(entEmbassyRegistrationDocument aentEmbassyRegistrationDocument, ServerCallContext aServerCallContext)
        {
            busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
            List<busEmbassyRegistrationDocument> lstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();
            ApplicationWrapper.SetUserInfo();
            try
            {
                lbusEmbassyRegistrationDocument.GetBus(aentEmbassyRegistrationDocument);
                if (lbusEmbassyRegistrationDocument.userInfo == null)
                {
                    lbusEmbassyRegistrationDocument.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                DBInfo.iDBInfo.BeginTransaction();
                blEmbassyRegistrationDocument lblEmbassyRegistrationDocument = new blEmbassyRegistrationDocument(lbusEmbassyRegistrationDocument);
                lstbusEmbassyRegistrationDocument = lblEmbassyRegistrationDocument.SaveEmbassyRegistrationDocument();
                if (lbusEmbassyRegistrationDocument.errorMsgList == null || lbusEmbassyRegistrationDocument.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusEmbassyRegistrationDocument.GetProto(lstbusEmbassyRegistrationDocument));
        }
        #endregion

        #region OpenEmbassyRegistrationDocument

        public override Task<entEmbassyRegistrationDocument> OpenEmbassyRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
            ApplicationWrapper.SetUserInfo();
            try
            {

                lbusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id = aDocumentId.Data;
                blEmbassyRegistrationDocument lblEmbassyRegistrationDocument = new blEmbassyRegistrationDocument(lbusEmbassyRegistrationDocument);
                lblEmbassyRegistrationDocument.OpenEmbassyRegistrationDocument();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyRegistrationDocument.GetProto());
        }

        #endregion

        #region View Embassy Registration Document
        public override Task<entByteData> ViewEmbassyRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {

                busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
                lbusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id = aDocumentId.Data;
                blEmbassyRegistrationDocument lblEmbassyRegistrationDocument = new blEmbassyRegistrationDocument(lbusEmbassyRegistrationDocument);
                //lblEmbassyRegistrationDocument.ViewEmbassyRegistrationDocument();

                byte[] ViewResult = lblEmbassyRegistrationDocument.ViewEmbassyRegistrationDocument();
                lentByteData.ContentType = lbusEmbassyRegistrationDocument.ientDocumentFile.DocumentType;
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

        #region Embassy Registration Notes

        #region Create New Embassy Registration Notes
        public override Task<entEmbassyRegistrationNotes> CreateNewEmbassyRegistrationNotes(entLongStringData astrApplicationStatus, ServerCallContext aServerCallContext)
        {
            busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = new busEmbassyRegistrationNotes();
            ApplicationWrapper.SetUserInfo();
            try
            {
                blEmbassyRegistrationNotes lblEmbassyRegistrationNotes = new blEmbassyRegistrationNotes(lbusEmbassyRegistrationNotes);
                lblEmbassyRegistrationNotes.CreateNewEmbassyRegistrationNotes(astrApplicationStatus);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyRegistrationNotes.GetProto());
        }

        #endregion

        #region Save Embassy Registration Notes
        public override async Task<entEmbassyRegistration> SaveEmbassyRegistrationNotes(entEmbassyRegistrationNotes aentEmbassyRegistrationNotes, ServerCallContext aServerCallContext)
        {
            busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmbassyRegistrationNotes lbusEmbassyRegistrationNotes = new busEmbassyRegistrationNotes();
                lbusEmbassyRegistrationNotes.GetBus(aentEmbassyRegistrationNotes);
                lbusEmbassyRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassyRegistration.idoBase.embassy_registration_id = lbusEmbassyRegistrationNotes.idoBase.embassy_registration_id;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                DBInfo.iDBInfo.BeginTransaction();
                lblEmbassyRegistration.LoadEmbassyRegistrationWithAllChilds();
                lblEmbassyRegistration.SaveEmbassyRegistrationNotes(lbusEmbassyRegistrationNotes);
                if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusEmbassyRegistration.GetProto());
        }

        #endregion

        #endregion

        #region Embassy Registration Assigned Officer

        #region Create Embassy Registration Assigned Officer History
        public override Task<entEmbassyRegistrationAssignedOfficerHistory> CreateEmbassyRegistrationAssignedOfficerHistory(entEmbassyRegistrationAssignedOfficerHistory aentEmbassyRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
                lbusEmbassyRegistrationAssignedOfficerHistory.GetBus(aentEmbassyRegistrationAssignedOfficerHistory);
                blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);
                lbusEmbassyRegistrationAssignedOfficerHistory.ilstentUserList = lblEmbassyRegistrationAssignedOfficerHistory.LoadUserListBasedonStatusFlowandGroup();
                return Task.FromResult(lbusEmbassyRegistrationAssignedOfficerHistory.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Embassy Registration Assigned Officer Manual Assign
        public override async Task<entEmbassyRegistration> SaveEmbassyRegistrationAssignedOfficerManualAssign(entEmbassyRegistrationAssignedOfficerHistory aentEmbassyRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entEmbassyRegistrationAssignedOfficerHistoryList lentEmbassyRegistrationAssignedOfficerHistoryList = new entEmbassyRegistrationAssignedOfficerHistoryList();
            busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
            busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusEmbassyRegistrationAssignedOfficerHistory.GetBus(aentEmbassyRegistrationAssignedOfficerHistory);
                lbusEmbassyRegistration.idoBase.embassy_registration_id = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                lblEmbassyRegistration.LoadEmbassyRegistrationWithAllChilds();
                if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    lblEmbassyRegistration.SaveEmbassyRegistrationAssignedOfficerManualAssign(lbusEmbassyRegistrationAssignedOfficerHistory);

                    blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);

                    if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        lentEmbassyRegistrationAssignedOfficerHistoryList = lblEmbassyRegistrationAssignedOfficerHistory.GetAllEmbassyRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusEmbassyRegistrationAssignedOfficerHistory, aentEmbassyRegistrationAssignedOfficerHistory);
                        lentEmbassyRegistrationAssignedOfficerHistoryList.Msg = aentEmbassyRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region Save Embassy Registration Assigned Officer Self Assign
        public override async Task<entEmbassyRegistration> SaveEmbassyRegistrationAssignedOfficerSelfAssign(entEmbassyRegistrationAssignedOfficerHistory aentEmbassyRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entEmbassyRegistrationAssignedOfficerHistoryList lentEmbassyRegistrationAssignedOfficerHistoryList = new entEmbassyRegistrationAssignedOfficerHistoryList();
            busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
            busEmbassyRegistrationAssignedOfficerHistory lbusEmbassyRegistrationAssignedOfficerHistory = new busEmbassyRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusEmbassyRegistrationAssignedOfficerHistory.GetBus(aentEmbassyRegistrationAssignedOfficerHistory);
                lbusEmbassyRegistration.idoBase.embassy_registration_id = lbusEmbassyRegistrationAssignedOfficerHistory.idoBase.embassy_registration_id;
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                lblEmbassyRegistration.LoadEmbassyRegistrationWithAllChilds();
                if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                {
                    lblEmbassyRegistration.SaveEmbassyRegistrationAssignedOfficerSelfAssign(lbusEmbassyRegistrationAssignedOfficerHistory);

                    blEmbassyRegistrationAssignedOfficerHistory lblEmbassyRegistrationAssignedOfficerHistory = new blEmbassyRegistrationAssignedOfficerHistory(lbusEmbassyRegistrationAssignedOfficerHistory);

                    if (lbusEmbassyRegistration.errorMsgList == null || lbusEmbassyRegistration.errorMsgList.Count == 0)
                    {
                        lentEmbassyRegistrationAssignedOfficerHistoryList = lblEmbassyRegistrationAssignedOfficerHistory.GetAllEmbassyRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusEmbassyRegistrationAssignedOfficerHistory, aentEmbassyRegistrationAssignedOfficerHistory);
                        lentEmbassyRegistrationAssignedOfficerHistoryList.Msg = aentEmbassyRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusEmbassyRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        #region Embassy Registration Email History

        #region Load Embassy Registration EmailHistoryByEmailHistoryId
        public override Task<entEmbassyRegistrationEmailHistory> LoadEmbassyRegistrationEmailHistoryByEmailHistoryId(entLongData alngEmbassyRegistrationEmailHistoryId, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassyRegistrationEmailHistory lbusEmbassyRegistrationEmailHistory = new busEmbassyRegistrationEmailHistory();
            try
            {
                if (alngEmbassyRegistrationEmailHistoryId.Data > 0)
                {
                    lbusEmbassyRegistrationEmailHistory.idoBase.embassy_registration_email_history_id = alngEmbassyRegistrationEmailHistoryId.Data;
                    blEmbassyRegistrationEmailHistory lblEmbassyRegistrationEmailHistory = new blEmbassyRegistrationEmailHistory(lbusEmbassyRegistrationEmailHistory);
                    lblEmbassyRegistrationEmailHistory.OpenEmbassyRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusEmbassyRegistrationEmailHistory.GetProto());
        }
        #endregion

        #endregion

        #region DownloadEmbassyregistrationSearchScreenResultData

        public override Task<entByteData> DownloadEmbassyregistrationSearchScreenResultData(entEmbassyRegistrationSearchscreen aentEmbassyRegistrationSearchscreen, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busEmbassyRegistrationSearchScreen lbusEmbassyRegistrationSearchscreen = new busEmbassyRegistrationSearchScreen();
                blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(new busEmbassyRegistration());
                lbusEmbassyRegistrationSearchscreen.GetBus(aentEmbassyRegistrationSearchscreen);
                lbusEmbassyRegistrationSearchscreen.PageNumber = 0;
                lbusEmbassyRegistrationSearchscreen.PageSize = 0;

                ApplicationWrapper.GenerateEmbassyRegistrationSearchResultsAsExcel(lbusEmbassyRegistrationSearchscreen, out string lFileName, out byte[] lbyte);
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
