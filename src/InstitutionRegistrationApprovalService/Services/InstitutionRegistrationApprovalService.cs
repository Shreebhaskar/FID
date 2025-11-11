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

namespace InstitutionRegistrationApprovalService
{
    [Authorize]
    public class InstitutionRegistrationApprovalService : RegistrationApprovalEntity.InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceBase 
    {
        public InstitutionRegistrationApprovalService(IHttpContextAccessor Context)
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

        #region Institution Registration Search

        #region Get Initial Detail For Institution Registration Search
        
        public override Task<entDDLData> GetInstitutionRegistrationSearchInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = InstitutionRegistrationConstants.InstitutionRegistration.industry_type_id + ","
     + InstitutionRegistrationConstants.InstitutionRegistration.organization_type_id + "," + InstitutionRegistrationConstants.InstitutionRegistration.status_id + "," +
     InstitutionRegistrationConstants.InstitutionRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id + "," + InstitutionRegistrationConstants.InstitutionRegistration.institution_type;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionIndustryType", InstitutionRegistrationConstants.InstitutionRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionOrganizationType", InstitutionRegistrationConstants.InstitutionRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionStatus", InstitutionRegistrationConstants.InstitutionRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionSearchStatus", InstitutionRegistrationConstants.InstitutionRegistration.search_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionType", InstitutionRegistrationConstants.InstitutionRegistration.institution_type, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region Get Institution Registration Search
        
        public override Task<entInstitutionRegistrationSearchscreen> GetInstitutionRegistrationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busInstitutionRegistrationSearchScreen lbusInstitutionRegistrationSearchScreen = new busInstitutionRegistrationSearchScreen();
                return Task.FromResult(lbusInstitutionRegistrationSearchScreen.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Institution Registration
        
        public override Task<entInstitutionRegistrationSearchResults> SearchInstitutionRegistration(entInstitutionRegistrationSearchscreen aentInstitutionRegistrationSearchscreen, ServerCallContext aServerCallContext)
        {
            entInstitutionRegistrationSearchResults lentInstitutionRegistrationSearchResults = new entInstitutionRegistrationSearchResults();
            try
            {
                busInstitutionRegistrationSearchScreen lbusInstitutionRegistrationSearchScreen = new busInstitutionRegistrationSearchScreen();
                lbusInstitutionRegistrationSearchScreen.GetBus(aentInstitutionRegistrationSearchscreen);

                busInstitutionRegistrationSearchScreenSet lbusInstitutionRegistrationSearchScreenSet = new busInstitutionRegistrationSearchScreenSet();
                busSearchResultSet<busInstitutionRegistrationSearchScreenSet> result = new busSearchResultSet<busInstitutionRegistrationSearchScreenSet>();

                if (string.IsNullOrEmpty(lbusInstitutionRegistrationSearchScreen.isortcolumn))
                {
                    lbusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.INSTITUTION_REGISTRATION_ID";
                    lbusInstitutionRegistrationSearchScreen.Ascending = false;
                }
                //lbusInstitutionRegistrationSearchScreen.Ascending = false;
                result = blBase.SearchResultSetByPage<busInstitutionRegistrationSearchScreenSet, busInstitutionRegistrationSearchScreen>(lbusInstitutionRegistrationSearchScreen);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        obj.color_code = blWorkflow.GetColorCodeBasedOnTAT(obj.total_tat_minutes, obj.completed_tat_minutes);
                        lentInstitutionRegistrationSearchResults.PlstentInstitutionRegistrationSearchResultset.Add(obj.GetProto());
                    }
                    lentInstitutionRegistrationSearchResults.TotalCount = result.TotalCount;
                    lentInstitutionRegistrationSearchResults.PageNumber = result.PageNumber;
                    lentInstitutionRegistrationSearchResults.PageSize = result.PageSize;
                }
                return  Task.FromResult(lentInstitutionRegistrationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Institution Registration Detail

        #region Save Institution Registration

        public override async Task<entInstitutionRegistration> SaveInstitutionRegistration(entInstitutionRegistration aentInstitutionRegistration, ServerCallContext aServerCallContext)
        {
            busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
            ApplicationWrapper.SetUserInfo();
            try
            {
                lbusInstitutionRegistration.GetBus(aentInstitutionRegistration);
                lbusInstitutionRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                DBInfo.iDBInfo.BeginTransaction();
                lblInstitutionRegistration.SaveInstitutionRegistrationBasicInfo();
                if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusInstitutionRegistration.GetProto());
        }

        #endregion

        #region Load Institution Registration And Childs

        public override async Task<entInstitutionRegistration> LoadInstitutionRegistrationWithAllChilds(entLongData alngInstitutionRegistrationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                lbusInstitutionRegistration.idoBase.institution_registration_id = alngInstitutionRegistrationId.Data;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                lblInstitutionRegistration.LoadInstitutionRegistrationWithAllChilds();
                return await Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #endregion

        #region Institution Registration Document

        #region Save Institution Registration Document
        public override Task<entInstitutionRegistrationDocumentList> SaveInstitutionRegistrationDocument(entInstitutionRegistrationDocument aentInstitutionRegistrationDocument, ServerCallContext aServerCallContext)
        {
            busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
            List<busInstitutionRegistrationDocument> lstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();
            ApplicationWrapper.SetUserInfo();
            try
            {
                lbusInstitutionRegistrationDocument.GetBus(aentInstitutionRegistrationDocument);
                if (lbusInstitutionRegistrationDocument.userInfo == null)
                {
                    lbusInstitutionRegistrationDocument.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                DBInfo.iDBInfo.BeginTransaction();
                blInstitutionRegistrationDocument lblInstitutionRegistrationDocument = new blInstitutionRegistrationDocument(lbusInstitutionRegistrationDocument);
                lstbusInstitutionRegistrationDocument = lblInstitutionRegistrationDocument.SaveInstitutionRegistrationDocument();
                if (lbusInstitutionRegistrationDocument.errorMsgList == null || lbusInstitutionRegistrationDocument.errorMsgList.Count == 0)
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
            return Task.FromResult(lbusInstitutionRegistrationDocument.GetProto(lstbusInstitutionRegistrationDocument));
        }
        #endregion

        #region OpenInstitutionRegistrationDocument

        public override Task<entInstitutionRegistrationDocument> OpenInstitutionRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
            ApplicationWrapper.SetUserInfo();
            try
            {

                lbusInstitutionRegistrationDocument.idoBase.institution_registration_document_id = aDocumentId.Data;
                blInstitutionRegistrationDocument lblInstitutionRegistrationDocument = new blInstitutionRegistrationDocument(lbusInstitutionRegistrationDocument);
                lblInstitutionRegistrationDocument.OpenInstitutionRegistrationDocument();

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionRegistrationDocument.GetProto());
        }

        #endregion

        #region View Institution Registration Document
        public override Task<entByteData> ViewInstitutionRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {

                busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
                lbusInstitutionRegistrationDocument.idoBase.institution_registration_document_id = aDocumentId.Data;
                blInstitutionRegistrationDocument lblInstitutionRegistrationDocument = new blInstitutionRegistrationDocument(lbusInstitutionRegistrationDocument);
                //lblInstitutionRegistrationDocument.ViewInstitutionRegistrationDocument();

                byte[] ViewResult = lblInstitutionRegistrationDocument.ViewInstitutionRegistrationDocument();
                lentByteData.ContentType = lbusInstitutionRegistrationDocument.ientDocumentFile.DocumentType;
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

        #region Institution Registration Notes

        #region Create New Institution Registration Notes
        public override Task<entInstitutionRegistrationNotes> CreateNewInstitutionRegistrationNotes(entLongStringData astrApplicationStatus, ServerCallContext aServerCallContext)
        {
            busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = new busInstitutionRegistrationNotes();
            ApplicationWrapper.SetUserInfo();
            try
            {
                blInstitutionRegistrationNotes lblInstitutionRegistrationNotes = new blInstitutionRegistrationNotes(lbusInstitutionRegistrationNotes);
                lblInstitutionRegistrationNotes.CreateNewInstitutionRegistrationNotes(astrApplicationStatus);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionRegistrationNotes.GetProto());
        }

        #endregion

        #region Save Institution Registration Notes
        public override async Task<entInstitutionRegistration> SaveInstitutionRegistrationNotes(entInstitutionRegistrationNotes aentInstitutionRegistrationNotes, ServerCallContext aServerCallContext)
        {
            busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = new busInstitutionRegistrationNotes();
                lbusInstitutionRegistrationNotes.GetBus(aentInstitutionRegistrationNotes);
                lbusInstitutionRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitutionRegistration.idoBase.institution_registration_id = lbusInstitutionRegistrationNotes.idoBase.institution_registration_id;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                DBInfo.iDBInfo.BeginTransaction();
                lblInstitutionRegistration.LoadInstitutionRegistrationWithAllChilds();
                lblInstitutionRegistration.SaveInstitutionRegistrationNotes(lbusInstitutionRegistrationNotes);
                if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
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
            return await Task.FromResult(lbusInstitutionRegistration.GetProto());
        }

        #endregion

        #endregion

        #region Institution Registration Assigned Officer

        #region Create Institution Registration Assigned Officer History
        public override Task<entInstitutionRegistrationAssignedOfficerHistory> CreateInstitutionRegistrationAssignedOfficerHistory(entInstitutionRegistrationAssignedOfficerHistory aentInstitutionRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
                lbusInstitutionRegistrationAssignedOfficerHistory.GetBus(aentInstitutionRegistrationAssignedOfficerHistory);
                blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);
                lbusInstitutionRegistrationAssignedOfficerHistory.ilstentUserList = lblInstitutionRegistrationAssignedOfficerHistory.LoadUserListBasedonStatusFlowandGroup();
                return Task.FromResult(lbusInstitutionRegistrationAssignedOfficerHistory.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Institution Registration Assigned Officer Manual Assign
        public override async Task<entInstitutionRegistration> SaveInstitutionRegistrationAssignedOfficerManualAssign(entInstitutionRegistrationAssignedOfficerHistory aentInstitutionRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entInstitutionRegistrationAssignedOfficerHistoryList lentInstitutionRegistrationAssignedOfficerHistoryList = new entInstitutionRegistrationAssignedOfficerHistoryList();
            busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
            busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusInstitutionRegistrationAssignedOfficerHistory.GetBus(aentInstitutionRegistrationAssignedOfficerHistory);
                lbusInstitutionRegistration.idoBase.institution_registration_id = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                lblInstitutionRegistration.LoadInstitutionRegistrationWithAllChilds();
                if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    lblInstitutionRegistration.SaveInstitutionRegistrationAssignedOfficerManualAssign(lbusInstitutionRegistrationAssignedOfficerHistory);

                    blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);

                    if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        lentInstitutionRegistrationAssignedOfficerHistoryList = lblInstitutionRegistrationAssignedOfficerHistory.GetAllInstitutionRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusInstitutionRegistrationAssignedOfficerHistory, aentInstitutionRegistrationAssignedOfficerHistory);
                        lentInstitutionRegistrationAssignedOfficerHistoryList.Msg = aentInstitutionRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region Save Institution Registration Assigned Officer Self Assign
        public override async Task<entInstitutionRegistration> SaveInstitutionRegistrationAssignedOfficerSelfAssign(entInstitutionRegistrationAssignedOfficerHistory aentInstitutionRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entInstitutionRegistrationAssignedOfficerHistoryList lentInstitutionRegistrationAssignedOfficerHistoryList = new entInstitutionRegistrationAssignedOfficerHistoryList();
            busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
            busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusInstitutionRegistrationAssignedOfficerHistory.GetBus(aentInstitutionRegistrationAssignedOfficerHistory);
                lbusInstitutionRegistration.idoBase.institution_registration_id = lbusInstitutionRegistrationAssignedOfficerHistory.idoBase.institution_registration_id;
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                lblInstitutionRegistration.LoadInstitutionRegistrationWithAllChilds();
                if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                {
                    lblInstitutionRegistration.SaveInstitutionRegistrationAssignedOfficerSelfAssign(lbusInstitutionRegistrationAssignedOfficerHistory);

                    blInstitutionRegistrationAssignedOfficerHistory lblInstitutionRegistrationAssignedOfficerHistory = new blInstitutionRegistrationAssignedOfficerHistory(lbusInstitutionRegistrationAssignedOfficerHistory);

                    if (lbusInstitutionRegistration.errorMsgList == null || lbusInstitutionRegistration.errorMsgList.Count == 0)
                    {
                        lentInstitutionRegistrationAssignedOfficerHistoryList = lblInstitutionRegistrationAssignedOfficerHistory.GetAllInstitutionRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusInstitutionRegistrationAssignedOfficerHistory, aentInstitutionRegistrationAssignedOfficerHistory);
                        lentInstitutionRegistrationAssignedOfficerHistoryList.Msg = aentInstitutionRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusInstitutionRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        #region Institution Registration Email History

        #region Load Institution Registration EmailHistoryByEmailHistoryId
        public override Task<entInstitutionRegistrationEmailHistory> LoadInstitutionRegistrationEmailHistoryByEmailHistoryId(entLongData alngInstitutionRegistrationEmailHistoryId, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory = new busInstitutionRegistrationEmailHistory();
            try
            {
                if (alngInstitutionRegistrationEmailHistoryId.Data > 0)
                {
                    lbusInstitutionRegistrationEmailHistory.idoBase.institution_registration_email_history_id = alngInstitutionRegistrationEmailHistoryId.Data;
                    blInstitutionRegistrationEmailHistory lblInstitutionRegistrationEmailHistory = new blInstitutionRegistrationEmailHistory(lbusInstitutionRegistrationEmailHistory);
                    lblInstitutionRegistrationEmailHistory.OpenInstitutionRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusInstitutionRegistrationEmailHistory.GetProto());
        }
        #endregion

        #endregion

        #region DownloadInstitutionregistrationSearchScreenResultData

        public override Task<entByteData> DownloadInstitutionregistrationSearchScreenResultData(entInstitutionRegistrationSearchscreen aentInstitutionRegistrationSearchscreen, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busInstitutionRegistrationSearchScreen lbusInstitutionRegistrationSearchscreen = new busInstitutionRegistrationSearchScreen();
                blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(new busInstitutionRegistration());
                lbusInstitutionRegistrationSearchscreen.GetBus(aentInstitutionRegistrationSearchscreen);
                lbusInstitutionRegistrationSearchscreen.PageNumber = 0;
                lbusInstitutionRegistrationSearchscreen.PageSize = 0;

                //ApplicationWrapper.GenerateInstitutionRegistrationSearchResultsAsExcel(lbusInstitutionRegistrationSearchscreen, out string lFileName, out byte[] lbyte);
                //if (lbyte?.Length > 0)
                //{
                //    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                //    lentByteData.ContentType = FileWrapper.file_type_excel;
                //    lentByteData.FileName = lFileName;
                //}
                //else
                //{
                //    // Failed to download the CS Code Report. Please try again in a while.
                //    lentByteData.Msg = ApplicationWrapper.Messages.SetentErrorMessages(2461);
                //}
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
