using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using PaymentInterface.BusinessObjects;
using System.Data;
using System.Threading.RateLimiting;
using static PaymentInterface.Batch.PayBatchConstants;

namespace PaymentInterface.Batch
{
    internal static class PayBatchUtility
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
        public static UserInfo GetStaticUserInfo()
        {
            UserInfo userdata = new UserInfo();
            userdata.userLoginID = "BatchUser";
            userdata.UserName = "BatchUser";
            return userdata;
        }

        #region Config
        public static string GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(int configId, string configConstant, string metaDataName)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant) || string.IsNullOrWhiteSpace(metaDataName))
                return string.Empty;

            entConfigMetaDataList lentConfigMetaDataList = PayApiEndPoint.GetListOfConfigMetaDataByConfigIdAndConstant(configId, configConstant);
            if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
            {
                entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(cvd => cvd.MetaDataName == metaDataName).FirstOrDefault();
                if (lentConfigMetaData != null && !string.IsNullOrEmpty(lentConfigMetaData.MetaDataValue))
                {
                    return lentConfigMetaData.MetaDataValue;
                }
            }
            return string.Empty;
        }

        #endregion

        #region Log 
        public static void LogException(string eMsg)
        {
            ErrorLog.Instance.WriteErrorLog(eMsg);
            InsertProcessLog(PayBatchConstants.LogType.SUMMARY_TYPE_CONST, eMsg);
        }
        public static void InsertProcessLog(string processType, string logMessage)
        {
            try
            {
                SaveProcessLog(PayBatchConstants.LogType.BATCH_PROCESS_NAME, processType, logMessage);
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
        private static void SaveProcessLog(string processName, string processType, string logMessage)
        {
            PayApiEndPoint.SaveProcessLogForPaymentBatch(processName, processType, logMessage);
        }

        #endregion

        #region DateTime
        internal static DateTime GetDateTime(string time)
        {
            return Convert.ToDateTime(time);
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
            }
            return Activator.CreateInstance<T>();
        }

        #endregion

    }
}
