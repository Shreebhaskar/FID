using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using System.Data;
using System.Threading.RateLimiting;

namespace PermitApplicationDocumentBatch
{
    internal static class PermitAppDocumentBatchUtility
    {
        public static readonly string EmployerAgentApplicationService = GetAppsettingVauleByKey("EmployerAgentApplicationService");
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
        public static UserInfo GetandSetStaticUserInfo(string batch_name = null)
        {
            UserInfo userdata = new UserInfo();
            if (!string.IsNullOrWhiteSpace(batch_name))
            {
                userdata.userLoginID = batch_name;
                userdata.UserName = batch_name;
            }
            else
            {
                userdata.userLoginID = "BatchUser";
                userdata.UserName = "BatchUser";
            }

            if (userdata != null && !string.IsNullOrWhiteSpace(userdata.userLoginID))
            {
                DBInfo.iDBInfo.iUserInfo = userdata;
            }
            return userdata;
        }

        #region Config
        public static string GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(int configId, string configConstant, string metaDataName, string batch_user_name)
        {
            try
            {
                if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant) || string.IsNullOrWhiteSpace(metaDataName))
                    return string.Empty;
                PermitAppDocumentBatchServiceLogic lBatchServiceLogic = new PermitAppDocumentBatchServiceLogic(batch_user_name);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(configId, configConstant);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(cvd => cvd.MetaDataName == metaDataName).FirstOrDefault();
                    if (lentConfigMetaData != null && !string.IsNullOrEmpty(lentConfigMetaData.MetaDataValue))
                    {
                        return lentConfigMetaData.MetaDataValue;
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return string.Empty;
        }

        #endregion

        #region Log 
        public static void LogException(string eMsg, string batch_name)
        {
            ErrorLog.Instance.WriteErrorLog(eMsg);
            InsertProcessLog(batch_name, BatchConstants.LogType.SUMMARY_TYPE_CONST, eMsg);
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
            try
            {
                DBInfo.iDBInfo.iUserInfo = GetandSetStaticUserInfo();
                if (processType == BatchConstants.LogType.SUMMARY_TYPE_CONST)
                {
                    ProcessLog.WriteSummaryLog(processName, logMessage);
                }
                else
                {
                    ProcessLog.WriteDetailLog(processName, logMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        #endregion

    }
}
