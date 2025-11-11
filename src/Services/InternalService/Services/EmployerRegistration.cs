using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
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
using InternalBusinessLogics;
using Galaxy.BaseModules;

namespace PortalRegistrationInternalService
{
    [Authorize]
    public class EmployerRegistrationService :ApplicationEntity.EmployerRegistrationService.EmployerRegistrationServiceBase
    {
        public EmployerRegistrationService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region JWT Token

        [AllowAnonymous]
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

        #region Employer Registration Search

        #region Get Initial Detail For Employer Registration Search
        public override Task<entDDLData> GetEmployerRegistrationSearchInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerRegistrationConstants.EmployerRegistration.industry_type_id + ","
     + EmployerRegistrationConstants.EmployerRegistration.organization_type_id + "," + EmployerRegistrationConstants.EmployerRegistration.status_id + "," +
     EmployerRegistrationConstants.EmployerRegistration.search_status_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustryType", EmployerRegistrationConstants.EmployerRegistration.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerOrganizationType", EmployerRegistrationConstants.EmployerRegistration.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerStatus", EmployerRegistrationConstants.EmployerRegistration.status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerSearchStatus", EmployerRegistrationConstants.EmployerRegistration.search_status_id, lentconfigValueList);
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

        #region Get Employer Registration Search
        public override Task<entEmployerRegistrationSearchscreen> GetEmployerRegistrationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busEmployerRegistrationSearchScreen lbusEmployerRegistrationSearchScreen = new busEmployerRegistrationSearchScreen();
                return Task.FromResult(lbusEmployerRegistrationSearchScreen.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Employer Registration
        public override Task<entEmployerRegistrationSearchResults> SearchEmployerRegistration(entEmployerRegistrationSearchscreen aentEmployerRegistrationSearchscreen, ServerCallContext aServerCallContext)
        {
            entEmployerRegistrationSearchResults lentEmployerRegistrationSearchResults = new entEmployerRegistrationSearchResults();
            try
            {
                busEmployerRegistrationSearchScreen lbusEmployerRegistrationSearchScreen = new busEmployerRegistrationSearchScreen();
                lbusEmployerRegistrationSearchScreen.GetBus(aentEmployerRegistrationSearchscreen);

                busEmployerRegistrationSearchScreenSet lbusEmployerRegistrationSearchScreenSet = new busEmployerRegistrationSearchScreenSet();
                busSearchResultSet<busEmployerRegistrationSearchScreenSet> result = new busSearchResultSet<busEmployerRegistrationSearchScreenSet>();

                if (string.IsNullOrEmpty(lbusEmployerRegistrationSearchScreen.isortcolumn))
                {
                    lbusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.EMPLOYER_REGISTRATION_ID";
                    lbusEmployerRegistrationSearchScreen.Ascending = false;
                }
                lbusEmployerRegistrationSearchScreen.Ascending = false;
                result = blBase.SearchResultSetByPage<busEmployerRegistrationSearchScreenSet, busEmployerRegistrationSearchScreen>(lbusEmployerRegistrationSearchScreen);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerRegistrationSearchResults.PlstentEmployerRegistrationSearchResultset.Add(obj.GetProto());
                    }
                    lentEmployerRegistrationSearchResults.TotalCount = result.TotalCount;
                    lentEmployerRegistrationSearchResults.PageNumber = result.PageNumber;
                    lentEmployerRegistrationSearchResults.PageSize = result.PageSize;
                }
                return Task.FromResult(lentEmployerRegistrationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Employer Registration Detail

        #region Load Employer Registration And Childs
        public override async Task<entEmployerRegistration> LoadEmployerRegistrationWithAllChilds(entLongData alngEmployerRegistrationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                lbusEmployerRegistration.idoBase.employer_registration_id = alngEmployerRegistrationId.Data;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.LoadEmployerRegistrationWithAllChilds();
                return await Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
               throw ex;
            }
        }

        #endregion

        #region Save Employer Registration Basic Info
        public override Task<entEmployerRegistration> SaveEmployerRegistrationBasicInformation(entEmployerRegistration request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerRegistration.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.SaveEmployerRegistrationBasicInfo();
                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region Save Employer Registration Contact Info

        public override Task<entEmployerRegistration> SaveEmployerRegistrationPrimaryContact(entEmployerRegistrationContacts request, ServerCallContext context)
        {
            try
            {
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();

                if (request != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                    lbusEmployerRegistrationContacts.GetBus(request);
                    DBInfo.iDBInfo.BeginTransaction();
                    if (lbusEmployerRegistrationContacts.idoBase.employer_registration_id > 0)
                    {
                        lbusEmployerRegistration.idoBase.employer_registration_id = lbusEmployerRegistrationContacts.idoBase.employer_registration_id;
                        blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                        lblEmployerRegistration.SaveEmployerRegistrationPrimaryContact(lbusEmployerRegistrationContacts);
                        if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                        {
                            DBInfo.iDBInfo.EndTransaction();
                        }
                        else
                        {
                            DBInfo.iDBInfo.RollbackTransaction();
                        }
                    }
                }
                return Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        #endregion

        #endregion

        #region Employer Registration Document

        #region Save Employer Registration Document
        public override Task<entEmployerRegistrationDocument> SaveEmployerRegistrationDocument(entEmployerRegistrationDocument aentEmployerRegistrationDocument, ServerCallContext aServerCallContext)
        {
            try
            {
                busEmployerRegistrationDocument lbusEmployerRegistrationDocument = new busEmployerRegistrationDocument();
                lbusEmployerRegistrationDocument.GetBus(aentEmployerRegistrationDocument);
                blEmployerRegistrationDocument lblEmployerRegistrationDocument = new blEmployerRegistrationDocument(lbusEmployerRegistrationDocument);
                lblEmployerRegistrationDocument.SaveEmployerRegistrationDocument();
                return Task.FromResult(lbusEmployerRegistrationDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region View Employer Registration Document
        public override Task<entByteData> ViewEmployerRegistrationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
               
                busEmployerRegistrationDocument lbusEmployerRegistrationDocument = new busEmployerRegistrationDocument();
                lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id = aDocumentId.Data;
                blEmployerRegistrationDocument lblEmployerRegistrationDocument = new blEmployerRegistrationDocument(lbusEmployerRegistrationDocument);
                //lblEmployerRegistrationDocument.ViewEmployerRegistrationDocument();

                byte[] ViewResult = lblEmployerRegistrationDocument.ViewEmployerRegistrationDocument();
                lentByteData.ContentType = lbusEmployerRegistrationDocument.ientDocumentFile.DocumentType;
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

        #region Employer Registration Notes

        #region Create New Employer Registration Notes

        public override Task<entEmployerRegistrationNotes> CreateNewEmployerRegistrationNotes(entStringData astrApplicationStatus, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmployerRegistrationNotes lbusEmployerRegistrationNotes = new busEmployerRegistrationNotes();
                blEmployerRegistrationNotes lblEmployerRegistrationNotes = new blEmployerRegistrationNotes(lbusEmployerRegistrationNotes);
                lblEmployerRegistrationNotes.CreateNewEmployerRegistrationNotes(astrApplicationStatus);
                return Task.FromResult(lbusEmployerRegistrationNotes.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Employer Registration Notes
        public override async Task<entEmployerRegistration> SaveEmployerRegistrationNotes(entEmployerRegistrationNotes aentEmployerRegistrationNotes, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                busEmployerRegistrationNotes lbusEmployerRegistrationNotes = new busEmployerRegistrationNotes();
                lbusEmployerRegistrationNotes.GetBus(aentEmployerRegistrationNotes);
                lbusEmployerRegistration.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployerRegistration.idoBase.employer_registration_id = lbusEmployerRegistrationNotes.idoBase.employer_registration_id;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.LoadEmployerRegistrationWithAllChilds();
                if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                {
                    lblEmployerRegistration.SaveEmployerRegistrationNotes(lbusEmployerRegistrationNotes);
                }
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusEmployerRegistration.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion

        #region Employer Registration Assigned Officer

        #region Create Employer Registration Assigned Officer History
        public override Task<entEmployerRegistrationAssignedOfficerHistory> CreateEmployerRegistrationAssignedOfficerHistory(entEmployerRegistrationAssignedOfficerHistory aentEmployerRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
                lbusEmployerRegistrationAssignedOfficerHistory.GetBus(aentEmployerRegistrationAssignedOfficerHistory);
                blEmployerRegistrationAssignedOfficerHistory lblEmployerRegistrationAssignedOfficerHistory = new blEmployerRegistrationAssignedOfficerHistory(lbusEmployerRegistrationAssignedOfficerHistory);
               lbusEmployerRegistrationAssignedOfficerHistory.ilstentUserList= lblEmployerRegistrationAssignedOfficerHistory.LoadUserListBasedonStatusFlowandGroup();
                return Task.FromResult(lbusEmployerRegistrationAssignedOfficerHistory.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Employer Registration Assigned Officer Manual Assign
        public override async Task<entEmployerRegistrationAssignedOfficerHistoryList> SaveEmployerRegistrationAssignedOfficerManualAssign(entEmployerRegistrationAssignedOfficerHistory aentEmployerRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entEmployerRegistrationAssignedOfficerHistoryList lentEmployerRegistrationAssignedOfficerHistoryList = new entEmployerRegistrationAssignedOfficerHistoryList();
            busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
            busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusEmployerRegistrationAssignedOfficerHistory.GetBus(aentEmployerRegistrationAssignedOfficerHistory);
                lbusEmployerRegistration.idoBase.employer_registration_id = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.LoadEmployerRegistrationWithAllChilds();
                if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                {
                    lblEmployerRegistration.SaveEmployerRegistrationAssignedOfficerManualAssign(lbusEmployerRegistrationAssignedOfficerHistory);

                    blEmployerRegistrationAssignedOfficerHistory lblEmployerRegistrationAssignedOfficerHistory = new blEmployerRegistrationAssignedOfficerHistory(lbusEmployerRegistrationAssignedOfficerHistory);

                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        lentEmployerRegistrationAssignedOfficerHistoryList = lblEmployerRegistrationAssignedOfficerHistory.GetAllEmployerRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusEmployerRegistrationAssignedOfficerHistory, aentEmployerRegistrationAssignedOfficerHistory);
                        lentEmployerRegistrationAssignedOfficerHistoryList.Msg = aentEmployerRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lentEmployerRegistrationAssignedOfficerHistoryList);
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        #endregion

        #region Save Employer Registration Assigned Officer Self Assign
        public override async Task<entEmployerRegistrationAssignedOfficerHistoryList> SaveEmployerRegistrationAssignedOfficerSelfAssign(entEmployerRegistrationAssignedOfficerHistory aentEmployerRegistrationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            entEmployerRegistrationAssignedOfficerHistoryList lentEmployerRegistrationAssignedOfficerHistoryList = new entEmployerRegistrationAssignedOfficerHistoryList();
            busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
            busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                lbusEmployerRegistrationAssignedOfficerHistory.GetBus(aentEmployerRegistrationAssignedOfficerHistory);
                lbusEmployerRegistration.idoBase.employer_registration_id = lbusEmployerRegistrationAssignedOfficerHistory.idoBase.employer_registration_id;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                lblEmployerRegistration.LoadEmployerRegistrationWithAllChilds();
                if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                {
                    lblEmployerRegistration.SaveEmployerRegistrationAssignedOfficerSelfAssign(lbusEmployerRegistrationAssignedOfficerHistory);

                    blEmployerRegistrationAssignedOfficerHistory lblEmployerRegistrationAssignedOfficerHistory = new blEmployerRegistrationAssignedOfficerHistory(lbusEmployerRegistrationAssignedOfficerHistory);

                    if (lbusEmployerRegistration.errorMsgList == null || lbusEmployerRegistration.errorMsgList.Count == 0)
                    {
                        lentEmployerRegistrationAssignedOfficerHistoryList = lblEmployerRegistrationAssignedOfficerHistory.GetAllEmployerRegistrationAssignOfficerHistory();
                    }
                    else
                    {
                        ApplicationWrapper.Messages.SetMessages(lbusEmployerRegistrationAssignedOfficerHistory, aentEmployerRegistrationAssignedOfficerHistory);
                        lentEmployerRegistrationAssignedOfficerHistoryList.Msg = aentEmployerRegistrationAssignedOfficerHistory.Msg;
                    }
                }

                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lentEmployerRegistrationAssignedOfficerHistoryList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        #region Employer Registration Email History

        #region Load Employer Registration EmailHistoryByEmailHistoryId
        public override Task<entEmployerRegistrationEmailHistory> LoadEmployerRegistrationEmailHistoryByEmailHistoryId(entLongData alngEmployerRegistrationEmailHistoryId, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployerRegistrationEmailHistory lbusEmployerRegistrationEmailHistory = new busEmployerRegistrationEmailHistory();
            try
            {
                if (alngEmployerRegistrationEmailHistoryId.Data > 0)
                {
                    lbusEmployerRegistrationEmailHistory.idoBase.employer_registration_email_history_id = alngEmployerRegistrationEmailHistoryId.Data;
                    blEmployerRegistrationEmailHistory lblEmployerRegistrationEmailHistory = new blEmployerRegistrationEmailHistory(lbusEmployerRegistrationEmailHistory);
                    lblEmployerRegistrationEmailHistory.OpenEmployerRegistrationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusEmployerRegistrationEmailHistory.GetProto());
        }
        #endregion

        #endregion


   
    }
}
