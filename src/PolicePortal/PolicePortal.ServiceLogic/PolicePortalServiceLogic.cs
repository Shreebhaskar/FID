using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Master.Entity;
using ITGCommonServiceContract;
using Galaxy.Common;
using ApplicationServiceUtility;
using ITGAdminServiceContract;
using Google.Protobuf.WellKnownTypes;
using Galaxy.BaseObjects;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using System.ServiceModel;
using Grpc.Net.Client;
using Galaxy.APIUtility;
using System.Reflection;
using Type = System.Type;
using Galaxy.DBUtility;
using AdminUtility;
using ApplicationConstants;
using System.Security.Cryptography.X509Certificates;
using Galaxy.SecurityServices;
using Newtonsoft.Json.Linq;
using PolicePortalServiceUtility;

namespace PolicePortalServiceLogics
{
    public class PolicePortalServiceLogic:busBase
    {
        #region Document
        private AdminService.AdminServiceClient? _admin_service_client = null;
        private gRPCMetadata gRPCMetadata;
        public PolicePortalServiceLogic()
        {
            JWTUserData lJWTUserData = new JWTUserData();

            try
            {
                //string token = string.Empty;
                //lJWTUserData.user_login_id = JsonToken.Instance.GetUserLoginID();
                //lJWTUserData.client_code = JsonToken.Instance.GetClientCode();
                //if (lJWTUserData != null && !string.IsNullOrEmpty(lJWTUserData.client_code))
                //{
                //    string jsonuser = JsonUtility.SerializeObject(lJWTUserData);
                //    using var Channel = gRPCChannel.GetChannel("AdminService");
                //    var lAdminServiceClient = new AdminService.AdminServiceClient(Channel);
                //    entStringData lToken = lAdminServiceClient.GenerateJWTTokenForService(new entStringData1 { Data = jsonuser });
                //    gRPCMetadata = new gRPCMetadata(lToken.Data);
                //}
                //else
                //{
                //    lJWTUserData = SetStaticUserInfo();
                //    lJWTUserData.client_code = "";
                //    string jsonuser = JsonUtility.SerializeObject(lJWTUserData);
                //    using var Channel = gRPCChannel.GetChannel("AdminService");
                //    _admin_service_client = new AdminService.AdminServiceClient(Channel);
                //    entStringData lentStringData = _admin_service_client.GenerateJWTTokenForService(new entStringData1 { Data = jsonuser, Data1 = lJWTUserData.client_code });
                //    gRPCMetadata = new gRPCMetadata(lentStringData.Data);
                //}
                if (!string.IsNullOrEmpty(JsonToken.Instance.CurrentUserToken))
                {
                    string token = JsonToken.Instance.CurrentUserToken;
                    gRPCMetadata = new gRPCMetadata(token);
                }
                else if (string.IsNullOrEmpty(JsonToken.Instance.CurrentUserToken))
                {
                    lJWTUserData = GetLoginInfoHardCore();
                    string gtr = JsonUtility.SerializeObject(lJWTUserData);
                    JsonToken.Instance.CurrentUserToken = StorageService.GenerateJWT(gtr, lJWTUserData.user_login_id);
                    gRPCMetadata = new gRPCMetadata(JsonToken.Instance.CurrentUserToken);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static JWTUserData GetLoginInfoHardCore()
        {
            JWTUserData lJWTUserData = new JWTUserData();
            lJWTUserData.user_login_id = "Portal User";
            return lJWTUserData;
        }
        public entDDL LoadAllEnaledDocumentfromConfig(entLongData aConfigId)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL = new ApplicationServiceUtility.srvMasterServiceUtility().LoadAllEnaledDocumentfromConfig(aConfigId);
                return lentDDL;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entDocumentFile SaveDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new ApplicationServiceUtility.srvMasterServiceUtility().SavePortalDocumentFile(aentDocumentFile);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDocumentFile SaveDocumentFilePolicePortal(entDocumentFile aentDocumentFile)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new PolicePortalServiceUtility.PolicePortalServiceUtility().SavePortalDocumentFile(aentDocumentFile);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }


        public entDocumentFile OpenDocumentFile(long adocfileid)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new ApplicationServiceUtility.srvMasterServiceUtility().OpenPortalDocumentFile(adocfileid);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDocumentFile OpenDocumentFileWithContent(long adocfileid)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new ApplicationServiceUtility.srvMasterServiceUtility().OpenDocumentFileWithContent(adocfileid);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entUser AuthenticateUser(entCredential aentCredential)
        {
            try
            {
                var testkeys = aentCredential.Token.ToList(); ;
                //  entCredential lentCredential = new entCredential();
                //  aentCredential.GetProto(lentCredential);
                entUser lentUser = 
                AuthenticateUserAdmin(aentCredential);
                if (lentUser != null)
                {
                    JsonToken.Instance.CurrentUserToken = lentUser.KeyToken;
                    busBase lbusBase = new busProcessLog();

                    GetMessages(lbusBase, lentUser);

                    if (lbusBase.errorMsgList == null || lbusBase.errorMsgList.Count == 0)
                    {
                        ValidateLoggedUserIsValid(lentUser);
                    }
                    //else
                    //{
                    //    throw new System.ServiceModel.FaultException(lbusBase.errorMsgList[0].errorMsg);
                    //}

                }

                return lentUser;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entUser AuthenticateUserAdmin(entCredential lentCredential)
        {
            entUser lentUser = new entUser();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {               
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentUser = _admin_service_client.AuthenticateUser(lentCredential, gRPCMetadata.metadata);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return (lentUser);
        }
        private entUser ValidateLoggedUserIsValid(entUser lentUser)
        {
            if (!CheckLoggedUserIsValid(lentUser))
            {
                lentUser=AddAuthenticateUserErrorMsg(lentUser, 6001);
            }
            return lentUser;
        }
        private bool CheckLoggedUserIsValid(entUser LentUser)
        {
            try
            {
               string userLoginId = LentUser.UserLoginId;
                string metaDataName = string.Empty;            
                metaDataName = PermitApplicationConstants.PpolicePortal.AuthorizedLogionUserMetadataName;
                if (metaDataName != null)
                {
                    gRPCMetadata = new gRPCMetadata(LentUser.KeyToken);
                    entUserList lentUserList =GetUsersBasedOnConfiguredMetaData(
                        PermitApplicationConstants.PpolicePortal.AuthorizedLogionUserGroupId, PermitApplicationConstants.PpolicePortal.AuthorizedLogionUserGroupConst, metaDataName, "");

                    if (lentUserList is not null && lentUserList.IlstUser.Count > 0)
                    {
                        entUser lentUser = lentUserList.IlstUser.Where(X => X.UserLoginId == userLoginId).FirstOrDefault();
                        if (lentUser != null && lentUser.UserSerialId > 0)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw;
            }
            return false;
        }
        public entUserList GetUsersBasedOnConfiguredMetaData(int configId, string configConstant, string metaDataList, string groupList)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entUserList lentUserList = new entUserList();
                    entPassingParam lentPassingParam = new entPassingParam();
                    lentPassingParam.IntData1 = configId;
                    lentPassingParam.StrData1 = configConstant;
                    lentPassingParam.StrData2 = metaDataList;
                    lentPassingParam.StrData3 = groupList;

                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentUserList = _admin_service_client.GetUsersBasedOnConfiguredMetaData(lentPassingParam, gRPCMetadata.metadata);
                    return lentUserList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }


        public entUser  AddAuthenticateUserErrorMsg(entUser lentUser, int aMessageNo, bool aIncludeCode = false)
        {
            try
            {            
                entStringData lentStringData = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(aMessageNo, aIncludeCode);//Entered user name is not found for the selected  Organization.
                entMsgDetail lentMsgDetail = new entMsgDetail();
                lentMsgDetail.MsgDescription = lentStringData.Data;
                lentMsgDetail.MsgType = (entMessageType)messageType.Error;
                lentMsgDetail.MsgID = aMessageNo;
                lentUser.Msg = new entIEMessage();
                lentUser.Msg.HasError = true;
                lentUser.Msg.ErrorMessage.Add(lentMsgDetail);
                return lentUser;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public static void GetMessages(busBase abusBase, dynamic Proto)
        {

            if (HasProperty(Proto, "Msg"))
            {

                if (Proto.Msg != null && Proto.Msg.ErrorMessage != null)
                {
                    if (abusBase.errorMsgList == null)
                        abusBase.errorMsgList = new List<uMessage>();

                    foreach (var obj in Proto.Msg.ErrorMessage)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorID = obj.MsgID;
                        luMessage.errorMsg = obj.MsgDescription;
                        luMessage.errorMsgType = (messageType)obj.MsgType;
                        abusBase.errorMsgList.Add(luMessage);
                    }
                }

                if (Proto.Msg != null && Proto.Msg.InfoMessage != null)
                {
                    abusBase.infoMessge = new uMessage();
                    abusBase.infoMessge.errorID = Proto.Msg.InfoMessage.MsgID;
                    abusBase.infoMessge.errorMsgType = (messageType)Proto.Msg.InfoMessage.MsgType;
                    abusBase.infoMessge.errorMsg = Proto.Msg.InfoMessage.MsgDescription;
                }
            }
        }
        public static bool HasProperty(dynamic obj, string name)
        {
            Type objType = obj.GetType();
            PropertyInfo lpropetyinfo = objType.GetProperty("Msg");
            if (lpropetyinfo != null)
            {
                return true;
            }
            return false;
        }



        #endregion

    }
}
