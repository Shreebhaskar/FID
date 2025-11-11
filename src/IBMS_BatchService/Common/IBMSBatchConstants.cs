namespace IBMS_BatchService
{
    internal static class IBMSBatchConstants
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
        public class IBMSBatchConfig
        {
            public const int IBMS_BATCH_CONFIG_ID = 5016;
            public const string IBMS_BATCH_CONST = "IBMBT";
            public const string IBMS_BATCH_TIMEOUT_META = "IBMSBatchTimeout";
            public const string IS_IBMS_BATCH_RUN_META = "IsIBMSBatchNeedsToRun";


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
        public static class Const_Sp_Name
        {
            public const string App_Sp_UpdateIBMSDataIntoPermitAndPermitApplication = "App_Sp_UpdateIBMSDataIntoPermitAndPermitApplication";
            public const string App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemption = "App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemption";
            public const string App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemptionStatuschanges = "App_Sp_UpdateIBMSDataIntoPermitAndPermitApplicationForExemptionStatuschanges";
        }
    }
}
