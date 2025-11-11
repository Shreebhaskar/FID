using ApplicationObjects;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Grpc.Core;
using ITGCommonServiceContract;
using Newtonsoft.Json.Linq;
using PaymentInterface.BusinessObjects;
using System.Data;

namespace PaymentInterface.BusinessLogics
{
    public static class PaymentInterfaceUtility
    {
        private const string staticUserLoginId = "PortalUser";

        #region User Info

        private static object _setUserInfo = new object();
        public static UserInfo GetStaticUserInfo()
        {
            UserInfo lUserInfo = new UserInfo();
            lUserInfo.userLoginID = "Admin";
            lUserInfo.UserName = "Admin";
            return lUserInfo;
        }
        public static void SetStaticUserInfo()
        {
            UserInfo lUserInfo = new UserInfo();
            lUserInfo.userLoginID = staticUserLoginId;
            lUserInfo.UserName = staticUserLoginId;

            DBInfo.iDBInfo.iUserInfo = lUserInfo;
        }
        public static void SetInfoForOnlinePayment()
        {
            UserInfo lUserInfo = new UserInfo();
            lUserInfo.userLoginID = "Online Payment";
            lUserInfo.UserName = "Online Payment";

            DBInfo.iDBInfo.iUserInfo = lUserInfo;
        }
        public static void SetUserInfoFromToken()
        {
            lock (_setUserInfo)
            {
                DBInfo.iDBInfo.iUserInfo = UserInfo();
                if (DBInfo.iDBInfo.iUserInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.Unauthenticated, new Exception().Message));
                }
                else if (DBInfo.iDBInfo.iUserInfo.userLoginID.Length > 50)
                {
                    DBInfo.iDBInfo.iUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID.Substring(0, 50);
                }
            }
        }
        public static UserInfo UserInfo()
        {
            UserInfo aUserInfo = new UserInfo();
            try
            {
                aUserInfo.userLoginID = Galaxy.SecurityServices.JsonToken.Instance.GetUserLoginID();
                aUserInfo.UserName = Galaxy.SecurityServices.JsonToken.Instance.GetUserLoginID();

                if (string.IsNullOrEmpty(aUserInfo.UserName))
                    return null;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return aUserInfo;
        }

        public static string GenerateJWT()
        {
            try
            {
                UserInfo lUserInfo = new UserInfo();
                lUserInfo.userLoginID = staticUserLoginId;
                lUserInfo.UserName = staticUserLoginId;
                string UserData = JsonUtility.SerializeObject(lUserInfo);
                return StorageService.GenerateJWT(UserData, staticUserLoginId);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
            }
            return string.Empty;
        }

        #endregion

        #region AppSettings

        internal static string GetAppSettingValue(string key)
        {
            try
            {
                return ConfigurationManager.AppSettings[key].ToString();
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                return string.Empty;
            }
        }

        #endregion

        #region Config

        public static List<T> GetConfigValuesById<T>(long configId = 0)
        {
            if (configId <= 0)
                return null;

            return dlBase.Select<T>(new string[] { "CONFIG_ID" }, new string[] { "=" },
                new object[] { configId }).ToList();
        }
        public static cdoConfigValue GetConfigValueByIdAndConfigConstant(int configId = 0, string configConstant = "")
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return null;

            return dlBase.Select<cdoConfigValue>(new string[] { "CONFIG_ID", "CONFIG_CONSTANT" }, new string[] { "=", "=" },
                new object[] { configId, configConstant }).FirstOrDefault();
        }
        public static string GetConfigValueDescription(int configId = 0, string configConstant = "")
        {
            if (configId == 0 || string.IsNullOrWhiteSpace(configConstant))
                return string.Empty;

            return (GetConfigValueByIdAndConfigConstant(configId, configConstant)).config_const_description ?? string.Empty;
        }
        public static string GetConfigValueDescription(string configConstant, List<cdoConfigValue> ilstcdoConfigValue)
        {
            if (string.IsNullOrWhiteSpace(configConstant))
                return string.Empty;

            if (ilstcdoConfigValue != null && ilstcdoConfigValue.Count > 0)
            {
                cdoConfigValue lcdoConfigValue = ilstcdoConfigValue.Where(cvd => cvd.config_constant == configConstant).FirstOrDefault();
                if (lcdoConfigValue != null && !string.IsNullOrEmpty(lcdoConfigValue.config_const_description))
                {
                    return lcdoConfigValue.config_const_description;
                }
            }
            return string.Empty;
        }
        public static long GetConfigValueSerialIdByIdAndConstant(int configId, string configConstant)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return 0;

            cdoConfigValue lcdoConfigValue = GetConfigValueByIdAndConfigConstant(configId, configConstant);

            if (lcdoConfigValue != null)
                return lcdoConfigValue.config_value_serial_id;
            else
                return 0;
        }

        public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigValueSerialId(long configValueSerialId = 0)
        {
            if (configValueSerialId <= 0)
                return null;
            return dlBase.Select<cdoConfigMetaData>(new string[] { "CONFIG_VALUE_SERIAL_ID" }, new string[] { "=" },
                new object[] { configValueSerialId }).ToList();
        }
        public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigIdAndConstant(int configId, string configConstant)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return null;

            long configValueSerialId = GetConfigValueSerialIdByIdAndConstant(configId, configConstant);
            if (configValueSerialId > 0)
            {
                return GetConfigMetaDatasByConfigValueSerialId(configValueSerialId);
            }

            return null;
        }
        public static string GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(int configId, string configConstant, string metaDataName)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant) || string.IsNullOrWhiteSpace(metaDataName))
                return string.Empty;

            List<cdoConfigMetaData> lstcdoConfigMetaData = GetConfigMetaDatasByConfigIdAndConstant(configId, configConstant);
            if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
            {
                cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
                if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
                {
                    return lcdoConfigMetaData.meta_data_value;
                }
            }
            return string.Empty;
        }

        public static string GetMetadataValueBasedOnMetadataName(string metaDataName, List<cdoConfigMetaData> lstcdoConfigMetaData)
        {
            if (string.IsNullOrWhiteSpace(metaDataName))
                return string.Empty;

            if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
            {
                cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
                if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
                {
                    return lcdoConfigMetaData.meta_data_value;
                }
            }
            return string.Empty;
        }

        #endregion

        #region Log 
        public static void LogException(string eMsg)
        {
            ErrorLog.Instance.WriteErrorLog(eMsg);
            InsertProcessLog(PaymentInterfaceConstants.LogType.SUMMARY_TYPE_CONST, eMsg);
        }
        public static void InsertProcessLog(string processType, string logMessage)
        {
            try
            {
                InsertProcessLog(PaymentInterfaceConstants.LogType.BATCH_PROCESS_NAME, processType, logMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

        }
        public static void InsertProcessLog(string processName, string processType, string logMessage)
        {
            try
            {
                SaveProcessLog(processName, processType, logMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

        }
        private static cdoProcessLog SaveProcessLog(string processName, string processType, string logMessage)
        {
            cdoProcessLog lcdoProcessLog = null;
            try
            {
                if (processType == PaymentInterfaceConstants.LogType.SUMMARY_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteSummaryLog(processName, logMessage);
                }
                else if (processType == PaymentInterfaceConstants.LogType.DETAIL_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteDetailLog(processName, logMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return new cdoProcessLog();
            }
            return lcdoProcessLog;
        }

        #endregion

        #region Holiday 

        public static List<DateTime> GetHolidayList()
        {
            List<DateTime> lstHolidays = new List<DateTime>();
            try
            {
                DataSet ldtSet = dlBase.SelectSP("ITG_SP_GetHolidayList", null, null);
                if (ldtSet?.Tables?.Count > 0)
                {
                    if (ldtSet.Tables[0]?.Rows?.Count > 0)
                    {
                        foreach (DataRow dr in ldtSet.Tables[0].Rows)
                        {
                            if (dr["DATE"] != DBNull.Value)
                            {
                                DateTime.TryParse(dr["DATE"].ToString(), out DateTime result);
                                lstHolidays.Add(result);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lstHolidays;
        }

        #endregion

        #region Serializer

        public static T DeserializeJson<T>(string json, out string eMsg)
        {
            eMsg = string.Empty;
            try
            {
                JToken jsonToken = JToken.Parse(json);
                string jsonString = jsonToken.ToString();

                return JsonUtility.DeserializeObject<T>(jsonString);
            }
            catch (Exception e)
            {
                eMsg = "Internal error.";
                ErrorLog.Instance.WriteErrorLog(e);
                return Activator.CreateInstance<T>();
            }
        }

        #endregion

        #region Message 



        #endregion

        #region Group

        internal static List<cdoGroup> GetGroupListByUserLoginId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                userId = string.Empty;

            try
            {
                string text = @"SELECT GRP.* FROM ITG_USER USR  WITH(NOLOCK)
                LEFT JOIN ITG_USER_GROUP USRGP WITH(NOLOCK) ON USR.USER_SERIAL_ID = USRGP.USER_SERIAL_ID 
                LEFT JOIN ITG_GROUP GRP WITH(NOLOCK) ON GRP.GROUP_ID = USRGP.GROUP_ID
                WHERE USR.USER_LOGIN_ID = @USER_LOGIN_ID AND USRGP.STATUS_VALUE='ACTIV'
                AND GRP.STATUS_VALUE='ACTIV'";

                return dlBase.Select<cdoGroup>(text, new string[] { "@USER_LOGIN_ID" }, new object[] { userId }).ToList();
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return null;
        }
        #endregion

        #region User 

        internal static bool CheckLoggedUserIsConfiguredInGroup(int configId, string configConstant, string metaDataName)
        {
            try
            {
                string user_login_id = Galaxy.SecurityServices.JsonToken.Instance.GetUserLoginID();
                string groupName = GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(configId, configConstant, metaDataName);
                if (!string.IsNullOrEmpty(groupName))
                {
                    List<cdoGroup> lstGroup = GetGroupListByUserLoginId(user_login_id);
                    if(lstGroup!= null && lstGroup.Count > 0)
                    {
                        return lstGroup.Exists(grp => grp.group_name == groupName);
                    }
                }
            }
            catch(Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return false;
        }


        #endregion

        public static string GetPaymentKey()
        {
            return ConfigurationManager.AppSettings["PaymentKey"] ?? string.Empty;
        }
        internal static void AddErrorMsg(this busBase abusBase, string msg, params string[] formatValues)
        {
            if (abusBase.errorMsgList == null)
                abusBase.errorMsgList = new List<uMessage>();

            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = msg;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, formatValues);
                luMessage.errorMsgType = messageType.Error;
                abusBase.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        internal static void AddInfoMsg(this busBase abusBase, string msg, params string[] formatValues)
        {
            if (abusBase.infoMessge == null)
                abusBase.infoMessge = new uMessage();

            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = msg;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, formatValues);
                luMessage.errorMsgType = messageType.Error;
                abusBase.infoMessge = (luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        public static void ConvertBusErrorToEntError(this busBase abusBase,ref entIEMessage msg)
        {
            if (abusBase == null || abusBase.errorMsgList == null || abusBase.errorMsgList.Count <= 0)
                return;

            if (msg == null)
                msg = new entIEMessage();

            msg.HasError = true;
            foreach (var obj in abusBase.errorMsgList)
            {
                msg.ErrorMessage.Add(AddEntErrorMsg(obj.errorMsg));
            }
        }

        private static entMsgDetail AddEntErrorMsg(string msg)
        {
            entMsgDetail lentMsgDetail = new entMsgDetail();
            lentMsgDetail.MsgDescription = msg;
            lentMsgDetail.MsgType = entMessageType.Error;
            lentMsgDetail.MsgID = (int)entMessageType.Error;
            return lentMsgDetail;
        }

        public static string GetPaymentKeyBasedOnClientCode(string client_code)
        {
            busClient lbusClient = new busClient();

            lbusClient = dlBase.Select<busClient>(new string[] { "CLIENT_CODE" }, new string[] { "=" }, new object[] { client_code }).FirstOrDefault();
            if(lbusClient != null && lbusClient.idoBase != null)
            {
                return lbusClient.idoBase?.security_key ?? string.Empty;
            }
            return string.Empty;
        }
    }
}
