using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using System.Data;
using System.Globalization;

namespace InternalApplicationBatch
{
    internal static class InterAppBatchUtility
    {
        public static readonly string PaymentInterfaceApi = GetAppsettingVauleByKey("PaymentInterfaceApi");
        public static string GetAppsettingVauleByKey(string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                try
                {
                    return Galaxy.Common.ConfigurationManager.AppSettings[key];
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                }
            }
            return string.Empty;
        }
        public static string GetThreadSleepTimeOut()
        {
            return GetAppsettingVauleByKey("ThreadSleepTime");
        }
        public static UserInfo GetStaticUserInfo()
        {
            UserInfo userdata = new UserInfo();
            userdata.userLoginID = InterAppBatchConstants.Configuration.Default.Default_Batch_User_Name;
            userdata.UserName = InterAppBatchConstants.Configuration.Default.Default_Batch_User_Name;
            return userdata;
        }

        public static void SetStaticUserInfo()
        {
            UserInfo userInfo = GetStaticUserInfo();
            DBInfo.iDBInfo.iUserInfo = userInfo;
        }

        #region User

        public static cdoUser GetCdoUserByLoginId(string user_login_id = "")
        {
            if (string.IsNullOrEmpty(user_login_id))
                return null;

            return dlBase.Select<cdoUser>(new string[] { "USER_LOGIN_ID" }, new string[] { "=" }, new object[] { user_login_id }).FirstOrDefault();
        }
        public static cdoUser GetCdoUserBySerialId(long user_serial_id = 0)
        {
            if (user_serial_id <= 0)
                return null;

            return dlBase.Select<cdoUser>(new string[] { "USER_SERIAL_ID" }, new string[] { "=" }, new object[] { user_serial_id }).FirstOrDefault();
        }
        public static long GetUserSerialIdByLoginId(string user_login_id = "")
        {
            cdoUser lcdoUser = GetCdoUserByLoginId(user_login_id);
            if (lcdoUser != null)
                return lcdoUser.user_serial_id;

            return 0;
        }
        public static string GetUserLoginIdBySerialId(long user_serial_id = 0)
        {
            cdoUser lcdoUser = GetCdoUserBySerialId(user_serial_id);
            if (lcdoUser != null)
                return lcdoUser.user_login_id;

            return string.Empty;
        }
        public static cdoUser GetUserByGroupId(long groupId = 0)
        {
            List<cdoUserGroup> lstcdoUserGroup = GetUserGroupsByGroupId(groupId);
            if (lstcdoUserGroup != null && lstcdoUserGroup.Count > 0)
            {
                cdoUser lcdoUser = GetCdoUserBySerialId(lstcdoUserGroup.Where(x => x.status_value == WorkflowConstants.ACTIVE).
                    Select(x => x.user_serial_id).FirstOrDefault());
                return lcdoUser;
            }
            return null;
        }
        public static cdoUser GetFirstUserInGroupByGroupName(string groupName)
        {
            cdoGroup lcdoGroup = GetGroupByGroupName(groupName);
            if (lcdoGroup != null && lcdoGroup.group_id > 0)
            {
                return GetUserByGroupId(lcdoGroup.group_id);
            }
            return null;
        }
        internal static bool CheckUserConfiguredInGroup(string groupName, string user_login_id)
        {
            if (string.IsNullOrWhiteSpace(groupName) || string.IsNullOrWhiteSpace(user_login_id))
                return false;

            cdoUser lcdoUser = GetCdoUserByLoginId(user_login_id);
            cdoGroup lcdoGroup = GetGroupByGroupName(groupName);

            if (lcdoGroup != null && lcdoGroup != null)
            {
                List<cdoUserGroup> lstcdoUserGroup = GetUserGroupsByGroupId(lcdoGroup.group_id);

                if (lstcdoUserGroup != null && lstcdoUserGroup.Count > 0)
                    return lstcdoUserGroup.Exists(x => x.user_serial_id == lcdoUser.user_serial_id);
            }
            return false;
        }
        internal static bool CheckUserConfiguredInListOfGroup(string groupName, string user_login_id)
        {
            if (string.IsNullOrWhiteSpace(groupName) || string.IsNullOrWhiteSpace(user_login_id))
                return false;

            cdoUser lcdoUser = GetCdoUserByLoginId(user_login_id);
            if (lcdoUser != null && lcdoUser != null)
            {
                List<cdoUserGroup> lstcdoUserGroup = GetUserGroupByListOfGroupAndUserId(groupName, lcdoUser.user_serial_id);

                if (lstcdoUserGroup != null && lstcdoUserGroup.Count > 0)
                    return lstcdoUserGroup.Exists(x => x.user_serial_id == lcdoUser.user_serial_id);
            }
            return false;
        }

        internal static List<cdoUser> GetListOfUserQueryByGroup(string groupNames)
        {
            if (string.IsNullOrWhiteSpace(groupNames))
                return null;

            try
            {
                string text = InterAppBatchConstantQuery.GetQueryForListOfUserByGroup(groupNames);

                return dlBase.Select<cdoUser>(text, new string[] { }, new object[] { }).ToList();
            }
            catch(Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return null;
        }

        #endregion

        #region Group
        public static cdoGroup GetGroupByGroupName(string group_name = "")
        {
            if (string.IsNullOrWhiteSpace(group_name)) return null;

            return dlBase.Select<cdoGroup>(new string[] { "GROUP_NAME", "STATUS_VALUE" }, new string[] { "=", "=" },
                new object[] { group_name, WorkflowConstants.ACTIVE }).FirstOrDefault();
        }
        public static List<cdoUserGroup> GetUserGroupsByUserLoginId(string user_login_id = "")
        {
            long user_serial_id = GetUserSerialIdByLoginId(user_login_id);
            if (user_serial_id > 0)
            {
                return GetUserGroupsByUserSerialId(user_serial_id);
            }
            return null;
        }

        public static List<cdoUserGroup> GetUserGroupByListOfGroupAndUserId(string groupNames, long userSerialId)
        {
            if (string.IsNullOrWhiteSpace(groupNames) || userSerialId <= 0)
                return null;

            string text = InterAppBatchConstantQuery.GetUserGroupQueryByGroupAndUserSerialId(groupNames, userSerialId);

            return dlBase.Select<cdoUserGroup>(text, new string[] { }, new object[] { }).ToList();
        }
        public static List<cdoUserGroup> GetUserGroupsByUserSerialId(long userSerialId = 0)
        {
            if (userSerialId <= 0)
                return null;

            try
            {
                DataSet dataSet = dlBase.SelectSP("ITG_SP_GetAllUserGroup", new string[] { "@User_serial_Id" },
                    new object[] { userSerialId });

                if (dataSet?.Tables?.Count > 0)
                {
                    if (dataSet.Tables[0]?.Rows?.Count > 0)
                    {
                        return blBase.GetList<cdoUserGroup>(dataSet.Tables[0]).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return null;
        }
        public static List<cdoUserGroup> GetUserGroupsByGroupId(long groupId = 0)
        {
            if (groupId <= 0)
                return null;

            return dlBase.Select<cdoUserGroup>(new string[] { "GROUP_ID", "STATUS_VALUE" }, new string[] { "=", "=" },
                new object[] { groupId, WorkflowConstants.ACTIVE }).ToList();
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

        public static void LogException(string eMsg, string batch_name)
        {
            ErrorLog.Instance.WriteErrorLog(eMsg);
            InsertProcessLog(batch_name, InterAppBatchConstants.LogType.DETAIL_TYPE_CONST, eMsg);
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
                if (processType == InterAppBatchConstants.LogType.SUMMARY_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteSummaryLog(processName, logMessage);
                }
                else if (processType == InterAppBatchConstants.LogType.DETAIL_TYPE_CONST)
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

        #region DateTime
        internal static DateTime GetDateTime(string time)
        {
            return Convert.ToDateTime(time);
        }
        public static string ConvertToDateBindFormat(string datetimeString, List<string> list)
        {
            string text = string.Empty;
            if (!string.IsNullOrWhiteSpace(datetimeString))
            {
                DateTime dateTime;
                if (list.Count == 0)
                {
                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                }
                AddIBMSSystemDateTimeformat(list);

                if (Galaxy.Common.ConfigurationManager.AppSettings.Keys.Contains("IBMSDateFormat"))
                {
                    text = Galaxy.Common.ConfigurationManager.AppSettings["IBMSDateFormat"];
                }

                if (!string.IsNullOrEmpty(text))
                {
                    if (!list.Contains(text))
                    {
                        list.Add(text);
                    }
                }


                if (DateTime.TryParseExact(datetimeString, list.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                {
                    DateTime validDate = DateTime.ParseExact(Convert.ToString(datetimeString), list.ToArray(), CultureInfo.CurrentCulture);

                    return validDate.ToString(text);
                }
                else
                {
                    return datetimeString;
                }
            }
            return string.Empty;

        }
        private static void AddIBMSSystemDateTimeformat(List<string> list)
        {
            if (list == null)
                list = new List<string>();

            List<string> formats = Dateformats();
            foreach (string format in formats)
            {
                if (!list.Contains(format))
                {
                    list.Add(format);
                }
            }
        }
        private static List<string> Dateformats()
        {
            List<string> list = new List<string>();

            list.Add("dd/MM/yyyy");
            list.Add("dd/MM/yyyy HH:mm");
            list.Add("dd/MM/yyyy HH:mm:ss");
            list.Add("dd/MM/yyyy H: mm: ss");
            list.Add("dd/MM/yyyy h.mm.ss tt");
            list.Add("dd/MM/yyyy hh: mm: ss tt");

            return list;
        }
        public static string GetIBMSDateFormat(string date)
        {
            if (string.IsNullOrWhiteSpace(date))
                return string.Empty;

            DateTime.TryParse(date, out DateTime DOB);
            if (DOB.ToString().Contains('-'))
            {
                return DOB.ToString(GetAppsettingVauleByKey("IBMSDateFormat")).Replace('-', '/');
            }
            return DOB.ToString(GetAppsettingVauleByKey("IBMSDateFormat"));
        }
        #endregion

        #region Json Utility

        internal static T DeSerialize<T>(string data)
        {
            try
            {
                return Galaxy.Common.JsonUtility.DeserializeObject<T>(data);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return Activator.CreateInstance<T>();
        }
        internal static string Serialize<T>(T data)
        {
            try
            {
                return Galaxy.Common.JsonUtility.SerializeObject(data);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return string.Empty;
        }
        #endregion

    }
}
