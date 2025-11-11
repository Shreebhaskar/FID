using ApplicationConstants;
using Galaxy.APIUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;


namespace AdminUtility
{
    public class srvAdminServiceUtility
    {
        private gRPCMetadata gRPCMetadata;
        private AdminService.AdminServiceClient? _admin_service_client = null;
        private WorkflowRuntimeService.WorkflowRuntimeServiceClient? _Workflow_Runtime_Service_client = null;

        public srvAdminServiceUtility()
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

        public static JWTUserData SetStaticUserInfo()
        {
            string userid = JsonToken.Instance.GetUserLoginID();
            string userloginid = JsonToken.Instance.GetUserData();

            JWTUserData lJWTUserData = new JWTUserData();
            DBInfo.iDBInfo.iUserInfo = new UserInfo();
            if (DBInfo.iDBInfo.iUserInfo.userLoginID == null)
            {
                if (!string.IsNullOrEmpty(userloginid))
                {
                    JWTUserData jsonuser = JsonUtility.DeserializeObject<JWTUserData>(userloginid);
                    if (string.IsNullOrEmpty(jsonuser.user_login_id))
                        lJWTUserData.user_login_id = "service call";
                    else
                        lJWTUserData.user_login_id = jsonuser.user_login_id;
                }
                else
                {
                    lJWTUserData.user_login_id = "service call";
                    lJWTUserData.client_code = "FID";
                }
            }

            return lJWTUserData;
        }
        #region Admin Service EndPoints


        #region Config   

        #region GetConfigDescByConfigIdandConfigConst

        public entStringData GetConfigDescByConfigIdandConfigConst(entIntStringData aentIntStringData)
        {
            entStringData lentStringData = new entStringData();

            try
            {
                if (aentIntStringData != null)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentStringData = _admin_service_client.GetConfigDescByConfigIdandConfigConst(aentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentStringData;
        }

        #endregion

        #region GetMetadataValueBasedOnMetadataName
        public entStringData GetMetadataValueBasedOnMetadataName(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entString2Int1 lentString2Int1 = new entString2Int1();
                    lentString2Int1.Data1 = aintConfigId;
                    lentString2Int1.Data2 = astrConfigConst;
                    lentString2Int1.Data3 = astrMetadataName;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentStringData = _admin_service_client.GetMetadataValueBasedonMetadataName_UnAuthe(lentString2Int1, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentStringData;
        }
        #endregion

        #region GetAllConfigValuesByConfigIdAndMetadataNameAndValue
        public entconfigValueList GetAllConfigValuesByConfigIdAndMetadataNameAndValue(int aintConfigId, string astrConfigMetadataName, string astrConfigMetadataValue)
        {
            entconfigValueList lentconfigValueList = new entconfigValueList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entString2Int1 lentString2Int1 = new entString2Int1();
                    lentString2Int1.Data1 = aintConfigId;
                    lentString2Int1.Data2 = astrConfigMetadataName;
                    lentString2Int1.Data3 = astrConfigMetadataValue;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentconfigValueList = _admin_service_client.GetConfigValuesByConfigMetaData_UnAuthe(lentString2Int1, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentconfigValueList;
        }
        #endregion

        #region GetAllConfigValuesByConfigId
        public entconfigValueList GetAllConfigValuesByConfigId(int aintConfigId)
        {
            entconfigValueList lentConfigValueList = new entconfigValueList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entIntData lentIntData = new entIntData();
                    lentIntData.Data = aintConfigId;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentConfigValueList = _admin_service_client.GetConfigValuesonConfigID(lentIntData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigValueList;
        }

        public entconfigValueList GetAllConfigValuesByConfigId(string aintConfigId)
        {
            entconfigValueList lentConfigValueList = new entconfigValueList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entStringData lentStringData = new entStringData();
                    lentStringData.Data = aintConfigId;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentConfigValueList = _admin_service_client.GetAllConfigValueByConfigIDs(lentStringData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigValueList;
        }

        #endregion

        #region GetConfigValuesByConfigMetaDataNameAndConfigId
        public entconfigValueList GetConfigValuesByConfigMetaDataNameAndConfigId(entString2Int1 aentIntStringData)
        {
            entconfigValueList lentconfigValueList = new entconfigValueList();
            try
            {
                if (aentIntStringData.Data1 > 0)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentconfigValueList = _admin_service_client.GetConfigValuesByConfigMetaData(aentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentconfigValueList;
        }
        #endregion

        #region GetConfigMetaDataByConfigIdConfigValue
        public entConfigMetaDataList GetConfigMetaDataByConfigIdConfigValue(int configid, string configconst)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entIntStringData lentIntStringData = new entIntStringData();
            lentIntStringData.Data1 = configid;
            lentIntStringData.Data2 = configconst;

            try
            {
                if (lentIntStringData.Data1 > 0)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigMetaDataList;
        }
        #endregion

        #region GetConfigMetaDataByConfigId
        public entConfigMetaDataList GetConfigMetaDataByConfigId(int configid)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entLongData lentLongData = new entLongData();
            lentLongData.Data = configid;

            try
            {
                if (lentLongData.Data > 0)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.GetConfigMetaDataListByConfigID(lentLongData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigMetaDataList;
        }
        #endregion

        #region GetConfigValueByConfigIdandConfigConst     
        public entConfigValue GetConfigValueByConfigIdandConfigConst(int aintConfigId, string astrConfigConst)
        {
            entConfigValue lentConfigValue = new entConfigValue();
            try
            {
                if (aintConfigId > 0 && !string.IsNullOrEmpty(astrConfigConst))
                {
                    entIntStringData lentIntStringData = new entIntStringData() { Data1 = aintConfigId, Data2 = astrConfigConst};
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigValue = _admin_service_client.GetConfigValueByConfigIdandConfigConst(lentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigValue;
        }
        #endregion



        #endregion

        #region USER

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

        #region GetUserFullName
        public string GetUserFullName(string userloginid)
        {
            entStringData lentStringData = new entStringData();
            lentStringData.Data = userloginid;
            string user_fullname = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(userloginid))
                {
                    Empty empty = new Empty();
                    using GrpcChannel Channel = gRPCChannel.GetChannel("AdminService");
                    {
                        AdminService.AdminServiceClient client = new AdminService.AdminServiceClient(Channel);
                        entUser lentUser = client.OpenUserbyLoginIDWithoutChilds(lentStringData, gRPCMetadata.metadata);
                        if (lentUser != null)
                        {
                            user_fullname = GetUserFullNameFromentUser(lentUser);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return user_fullname;
        }

        public static string GetUserFullNameFromentUser(entUser lentUser)
        {
            if (lentUser != null)
            {
                if (string.IsNullOrEmpty(lentUser.MiddleName))
                {
                    return Convert.ToString(lentUser.FirstName) + " " + Convert.ToString(lentUser.LastName);
                }
                if (string.IsNullOrEmpty(lentUser.LastName))
                {
                    return Convert.ToString(lentUser.FirstName) + " " + Convert.ToString(lentUser.MiddleName);
                }
                if (string.IsNullOrEmpty(lentUser.LastName) && string.IsNullOrEmpty(lentUser.MiddleName))
                {
                    return Convert.ToString(lentUser.FirstName);
                }
                if (!string.IsNullOrEmpty(lentUser.LastName) && !string.IsNullOrEmpty(lentUser.MiddleName))
                {
                    return Convert.ToString(lentUser.FirstName) + " " + Convert.ToString(lentUser.MiddleName) + " " + Convert.ToString(lentUser.LastName);
                }
            }

            return string.Empty;
        }
        #endregion

        #region GetUserFullNameByUserSerialId
        public string GetUserFullNameByUserSerialId(long UserSerialId)
        {
            entStringData lentStringData = new entStringData();
            entLongData lentLongData = new entLongData();
            lentLongData.Data = UserSerialId;
            string user_fullname = string.Empty;
            try
            {
                if (UserSerialId > 0)
                {
                    Empty empty = new Empty();
                    using GrpcChannel Channel = gRPCChannel.GetChannel("AdminService");
                    {
                        AdminService.AdminServiceClient client = new AdminService.AdminServiceClient(Channel);
                        lentStringData = client.GetUserFullNameByUserSerialId(lentLongData, gRPCMetadata.metadata);
                        if (!string.IsNullOrEmpty(lentStringData.Data))
                            user_fullname = lentStringData.Data;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return user_fullname;
        }
        #endregion

        #region GetUserByUserLoginId
        public entUser GetUserByUserLoginId(string astrUserLoginId)
        {
            entUser lentUser = new entUser();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entStringData lentStringData = new entStringData();
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentStringData.Data = astrUserLoginId;
                    lentUser = _admin_service_client.OpenUserbyLoginIDWithoutChilds(lentStringData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentUser;
        }
        #endregion

        #region LoadUserByUserSerialId
        public entUser LoadUserByUserSerialId(long alongData)
        {
            entUser lentUser = new entUser();
            entLongData lentLongData = new entLongData();
            try
            {
                if (alongData > 0)
                {
                    lentLongData.Data = alongData;

                    using (var channel1 = gRPCChannel.GetChannel("AdminService"))
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentUser = _admin_service_client.openuser(lentLongData, gRPCMetadata.metadata);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentUser;
        }
        #endregion

        #region GetAllUsers
        public entUserList GetAllUsers()
        {
            try
            {
                using GrpcChannel Channel = gRPCChannel.GetChannel("AdminService");
                {
                    entUserList lentUserList = new entUserList();
                    _admin_service_client = new AdminService.AdminServiceClient(Channel);
                    lentUserList = _admin_service_client.GetAllUsers(new Empty(), gRPCMetadata.metadata);
                    return lentUserList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region GetListOfUserByUserName
        public entUserList GetListOfUserByUserName(string auserloginid)
        {
            entUserList lentUserList = new entUserList();
            entStringData lentStringData = new entStringData();
            lentStringData.Data = auserloginid;
            try
            {               
                if (lentStringData != null && !string.IsNullOrEmpty(lentStringData.Data))
                {
                    Empty empty = new Empty();
                    using GrpcChannel Channel = gRPCChannel.GetChannel("AdminService");
                    {
                        AdminService.AdminServiceClient client = new AdminService.AdminServiceClient(Channel);
                        lentUserList = client.GetListOfUserByUserName(lentStringData, gRPCMetadata.metadata);                     
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentUserList;
        }
        #endregion

        #region GetUserListByConfiguredGroup
        public entUserList GetUserListByConfiguredGroup(int aintConfigId, string astrConfigConst, string astrMetadataName)
        {
            entUserList lentUserList = new entUserList();
            try
            {
                using GrpcChannel Channel = gRPCChannel.GetChannel("AdminService");
                {
                    entString2Int1 lentString2Int1 = new entString2Int1();
                    lentString2Int1.Data1 = aintConfigId;
                    lentString2Int1.Data2 = astrConfigConst;
                    lentString2Int1.Data3 = astrMetadataName;
                    _admin_service_client = new AdminService.AdminServiceClient(Channel);
                    lentUserList = _admin_service_client.GetListOfUserByConfiguredGroup(lentString2Int1, gRPCMetadata.metadata);
                    return lentUserList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region IsUserBasedOnConfiguredGroup
        public entBoolData IsUserBasedOnConfiguredGroup(int aintConfigId, string astrConfigConst, string astrMetadataName, long alngUserSerialId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entBoolData lentBoolData = new entBoolData();
                    entCommonparam lentCommonparam = new entCommonparam();
                    lentCommonparam.Intparam = aintConfigId;
                    lentCommonparam.Stringparam = astrConfigConst;
                    lentCommonparam.Stringparam2 = astrMetadataName;
                    lentCommonparam.Longparam = alngUserSerialId;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentBoolData = _admin_service_client.IsUserBasedOnConfiguredGroup(lentCommonparam, gRPCMetadata.metadata);
                    return lentBoolData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup
        public entUserList LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(int aConfig_Id, string aConfig_Constant, string aMetaData_Name, string aBranch = "", string ateam = "", string adepartment = "")
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entUserList lentUserList = new entUserList();
                    entPassingParam lentPassingParam = new entPassingParam();
                    lentPassingParam.IntData1 = aConfig_Id;
                    lentPassingParam.StrData1 = aBranch;
                    lentPassingParam.StrData2 = adepartment;
                    lentPassingParam.StrData3 = ateam;
                    lentPassingParam.StrData4 = aConfig_Constant;
                    lentPassingParam.StrData5 = aMetaData_Name;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentUserList = _admin_service_client.LoadAllUsersByBranchOrDepartmentOrTeamOrConfigGroup(lentPassingParam, gRPCMetadata.metadata);
                    return lentUserList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region ValidateIfUserInBranchOrDepartmentOrTeam
        public entBoolData ValidateIfUserInBranchOrDepartmentOrTeam(string user_login_id, string aBranch = "", string adepartment = "", string ateam = "")
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entBoolData lentBoolData = new entBoolData();
                    entPassingParam lentPassingParam = new entPassingParam();
                    lentPassingParam.StrData1 = aBranch;
                    lentPassingParam.StrData2 = adepartment;
                    lentPassingParam.StrData3 = ateam;
                    lentPassingParam.StrData3 = user_login_id;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentBoolData = _admin_service_client.ValidateIfUserInBranchOrDepartmentOrTeam(lentPassingParam, gRPCMetadata.metadata);
                    return lentBoolData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region GetListOfGroupByUserLoginId
        public entAdmGroupList GetListOfGroupByUserLoginId(string user_login_id)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entAdmGroupList lentAdmGroupList = new entAdmGroupList();
                    entStringData lentStringData = new entStringData();
                    lentStringData.Data = user_login_id;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentAdmGroupList = _admin_service_client.GetListOfGroupByUserLoginId(lentStringData, gRPCMetadata.metadata);
                    return lentAdmGroupList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region GetListOfGroupByUserLoginId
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

        #endregion

        #endregion

        #region MESSAGE

        #region Getmessagebasedonmessagenumber
        public entStringData Getmessagebasedonmessagenumber(int aMessageNo, bool aIncludeCode=false)
        {
            entStringData lentStringData = new entStringData();
            entIntBoolData lentIntBoolData = new entIntBoolData();
            lentIntBoolData.Data = aMessageNo;
            lentIntBoolData.Data1 = aIncludeCode;
            try
            {
                if (lentIntBoolData.Data > 0)
                {
                    using (var channel1 = gRPCChannel.GetChannel("AdminService"))
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentStringData = _admin_service_client.GetMessageBasedOnMessageNo_UnAuthe(lentIntBoolData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentStringData;
        }
        #endregion

        #region LoadMessageByMessageNo
        public entMessage LoadMessageByMessageNo(long alngMessageNo)
        {
            entMessage lentMessage = new entMessage();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = alngMessageNo;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentMessage = _admin_service_client.OpenMessage(lentLongData, gRPCMetadata.metadata);
                    return lentMessage;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region GetMessageList
        public entMessageList GetMessageList(string aerrMsgList)
        {
            entMessageList lentMessageList = new entMessageList();
            try
            {
                if (!String.IsNullOrEmpty(aerrMsgList))
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        entStringData lentStringData = new entStringData();
                        lentStringData.Data = aerrMsgList;
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentMessageList = _admin_service_client.GetErrorMessageList(lentStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentMessageList;
        }
        #endregion

        #endregion

        #region COMMUNICATION

        #region OpenCommunicationTracking

        public entCommunicationTracking OpenCommunicationTracking(long alongData)
        {
            entCommunicationTracking lentCommunicationTracking = new entCommunicationTracking();
            entLongData lentLongData = new entLongData();
            try
            {
                if (alongData > 0)
                {
                    lentLongData.Data = alongData;

                    using (var channel1 = gRPCChannel.GetChannel("AdminService"))
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentCommunicationTracking = _admin_service_client.OpenCommunicationTracking(lentLongData, gRPCMetadata.metadata);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentCommunicationTracking;
        }
        #endregion

        #region GetCommunicationTrackinglist
        public entCommunicationTrackingList GetCommunicationTrackinglist(string aemailtrackingid)
        {
            entCommunicationTrackingList lentCommunicationTrackingList = new entCommunicationTrackingList();
            try
            {
                if (!String.IsNullOrEmpty(aemailtrackingid))
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        entStringData lentStringData = new entStringData();
                        lentStringData.Data = aemailtrackingid;
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentCommunicationTrackingList = _admin_service_client.OpenCommunicationTrackingListByTrackingId(lentStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentCommunicationTrackingList;
        }
        #endregion

        #endregion


        public entStringData GetAttachmentFolderPath()
        {
            Empty empty = new Empty();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entStringData lStringData = new entStringData();
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lStringData = _admin_service_client.GetAttachmentFolderPath(empty, gRPCMetadata.metadata);
                    return lStringData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public entStringData GetMessageBasedonMessageNo(entIntBoolData aentIntBoolData)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentStringData = _admin_service_client.GetMessageBasedOnMessageNo(aentIntBoolData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentStringData;
        }

        #endregion

        public entConfigMetaDataList GetMetadatasUsingConfigIdAndConfigConst(entIntStringData aentIntBoolData)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentConfigMetaDataList = _admin_service_client.GetMetadatasUsingConfigIdAndConfigConst_UnAuthe(aentIntBoolData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return lentConfigMetaDataList;
        }

        public entGroup GetGroupByGroupId(entLongData aentLongData)
        {
            entGroup lentGroup = new entGroup();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentGroup = _admin_service_client.GetGroupByGroupId(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentGroup;
        }


        public List<entDDLClass> LoadMessageforrange(entLongData2 lentLongData2)
        {
            List<entDDLClass> lstDDlcalss = new List<entDDLClass>();
            try
            {
                string query = @"select * from itg_message with(nolock) where MESSAGE_NO >= @FROM_MESSAGE_NO and MESSAGE_NO <= @TO_MESSAGE_NO";
                DataTable ldt = dlBase.Select(query, new string[] { "@FROM_MESSAGE_NO", "@TO_MESSAGE_NO" }, new object[] { lentLongData2 .Data1, lentLongData2 .Data2});

                if(ldt != null && ldt.Rows.Count>0)
                {
                    foreach(DataRow dr in ldt.Rows)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        lentDDLClass.Id = Convert.ToInt64(dr["MESSAGE_ID"]);
                        lentDDLClass.Constant = Convert.ToString(dr["MESSAGE_NO"]);
                        lentDDLClass.Description = Convert.ToString(dr["MESSAGE"]);
                        lstDDlcalss.Add(lentDDLClass);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

            return lstDDlcalss;
        }

        public entWorkflowSearchResult SearchWorkFlow(entWorkflowSearch lentWorkflowSearch)
        {
            entWorkflowSearchResult lentWorkflowSearchResultSet = new entWorkflowSearchResult();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    _Workflow_Runtime_Service_client = new WorkflowRuntimeService.WorkflowRuntimeServiceClient(channel1);
                    lentWorkflowSearchResultSet = _Workflow_Runtime_Service_client.SearchWorkflow(lentWorkflowSearch, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentWorkflowSearchResultSet;
        }
    }
}
