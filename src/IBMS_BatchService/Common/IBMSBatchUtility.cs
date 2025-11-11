using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using IBMSIntegrationEntity;
using System.Data;
using System.Globalization;
using ConfigurationManager = Galaxy.Common.ConfigurationManager;

namespace IBMS_BatchService
{
    internal static class IBMSBatchUtility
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
            userdata.userLoginID = IBMSBatchConstants.Configuration.Default.Default_User_Name;
            userdata.UserName = IBMSBatchConstants.Configuration.Default.Default_User_Name;
            return userdata;
        }

        public static void SetStaticUserInfo()
        {
            UserInfo userInfo = GetStaticUserInfo();
            DBInfo.iDBInfo.iUserInfo = userInfo;
        }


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
            InsertProcessLog(IBMSBatchConstants.LogType.DETAIL_TYPE_CONST, eMsg);
        }
        public static void InsertProcessLog(string processType, string logMessage)
        {
            try
            {
                InsertProcessLog(IBMSBatchConstants.LogType.BATCH_PROCESS_NAME, processType, logMessage);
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
                if (processType == IBMSBatchConstants.LogType.SUMMARY_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteSummaryLog(processName, logMessage);
                }
                else if (processType == IBMSBatchConstants.LogType.DETAIL_TYPE_CONST)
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

                if (ConfigurationManager.AppSettings.Keys.Contains("IBMSDateFormat"))
                {
                    text = ConfigurationManager.AppSettings["IBMSDateFormat"];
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
                return JsonUtility.DeserializeObject<T>(data);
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
                return JsonUtility.SerializeObject(data);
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
