using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Grpc.Net.Client;
using ITGCommonServiceContract;
using Master.Entity;

namespace PolicaPortalUploadDocumentBatch
{
    internal static class PolicePortalUploadDocConstants
    {
        public static class LogType
        {
            public const int LOG_TYPE_ID = 7;
            public const string LOG_TYPE_CONST = "LOGTY";
            public const string SUMMARY_TYPE_CONST = "SUMRY";
            public const string DETAIL_TYPE_CONST = "DETIL";

            public const string BATCH_PROCESS_NAME = "IBMS Permit Batch";

            public static string DETAIL_LOG_MESSAGE = "Summary";
            public static string SUMMARY_LOG_MESSAGE = "Detail";

        }
        public static class Configuration
        {
            public static class Default
            {
                public const int Default_Timeout = 5; // seconds
                public static int Default_Retry_Count = 3; // count
                public static string Default_User_Name = "IBMS Batch User";
            }
            public static class TimeOut
            {
                public static int threadSleepTime = 0;
                public static int threadSleepTimeInMin = 0;
            }
        }
        public class PCCBatchConfig
        {
            public const int PCC_BATCH_CONFIG_ID = 5016;
            public const string PCC_BATCH_CONST = "IBMBT";
            public const string PCC_BATCH_TIMEOUT_META = "PCCBatchTimeout";
            public const string IS_PCC_BATCH_RUN_META = "IsPCCBatchNeedsToRun";


            public const string Create_Permit_Application = "CreatePermitApplication";
            public const string Create_Or_Update_Permit = "CreateOrUpdatePermit";

            public const string Primary_Applicant = "M";
            public const string Dependent_Applicant = "D";

        }
        public static class Common
        {
            public const string M_PERMIT_APPLICATION = "PERAP";
            public const string M_PERMIT = "PERMT";

            public const string Y = "Y";
            public const string N = "N";

            public const string Zero = "0";
            public const string One = "1";

            public const string Exemption_catagory = "EXPTY";
            public const string Activestatus = "10";

        }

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

       
    }
}
