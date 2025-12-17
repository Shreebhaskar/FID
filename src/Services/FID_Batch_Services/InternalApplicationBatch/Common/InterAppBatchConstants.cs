namespace InternalApplicationBatch
{
    internal static class InterAppBatchConstants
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
                public static string Default_User_Name = "OfficerTaskReport";
                public static string Default_Batch_User_Name = "BatchUser";
            }
            public static class TimeOut
            {
                public static int threadSleepTime = 0;
                public static int threadSleepTimeInMin = 0;
            }
            public static class Weekly
            {
                public static int Count = 0;
                public static bool Is_Monday = false;
                public static bool Is_Monday_Executed = false;
            }
        }
        public class InterAppBatchConfig
        {
            public const int INTER_APP_BATCH_CONFIG_ID = 4045;
            public const string INTER_APP_BATCH_CONST = "INPRB";
            public const string INTER_APP_BATCH_TIMEOUT_META = "InterPermitAppBatchTimeout";
            public const string IS_INTER_APP_BATCH_RUN_META = "IsInterPermitAppBatchNeedsToRun";

        }
        public static class Common
        {
            public const string Y = "Y";
            public const string N = "N";

            public const string Zero = "0";
            public const string One = "1";

            public static class BatchName
            {
                public const string OnHoldBatchName = "OnHoldBatch";
                public const string InvestorBalanceRemainderMailBatchName = "InvBalRemMailBatch";
                public const string InterPermitAppBatchName = "InterPermitAppBatch";

                public const string InterAppealRemainderMail = "AppealRemainderBatch";

                public const string InterPaymentRemainderMail = "PaymentRemainderBatch";

                public const string PIUpliftRejectionRemainderForComplianceOfficer = "PIUpliftRejectionRemainderForComplianceOfficer";
            }

            public static class BatchUserName
            {
                public const string OnHoldBatchName = "OnHoldBatchUser";
                public const string InvestorBalanceRemainderMailBatchName = "InvBalRemMailBatchUser";
                public const string InterPermitAppBatchName = "InterPermitAppBatchUser";

                public const string AppealApplicationRemainderBatchName = "AppealRemMailBatchUser";
                public const string PaymentRemainderBatchName = "PaymentRemMailBatchUser";
            }

        }

        public static class OnHoldBatchConfiguration
        {
            public static string BatchNeedsToRun = "N";
            public static string BatchRunningPeriod = string.Empty;
            public static string BatchRunningTimeInterval = string.Empty;
            public static string BatchRunningTimeIntervalType = string.Empty;
            public static string BatchRunningTime = string.Empty;
            public static string BatchLastRunningDateTime = string.Empty;
            public static int threadSleepTime = 0;
        }

        public static class InvestorBalanceRemainderMailBatchConfiguration
        {
            public static string BatchNeedsToRun = "N";
            public static string BatchRunningPeriod = string.Empty;
            public static string BatchRunningTimeInterval = string.Empty;
            public static string BatchRunningTimeIntervalType = string.Empty;
            public static string BatchRunningTime = string.Empty;
            public static string BatchLastRunningDateTime = string.Empty;
            public static int threadSleepTime = 0;
        }

        public static class AppealApplicationRemainderMailBatchConfiguration
        {
            public static string BatchNeedsToRun = "N";
            public static string BatchRunningPeriod = string.Empty;
            public static string BatchRunningTimeInterval = string.Empty;
            public static string BatchRunningTimeIntervalType = string.Empty;
            public static string BatchRunningTime = string.Empty;
            public static string BatchLastRunningDateTime = string.Empty;
            public static int threadSleepTime = 0;


            public static int Appeal_Batch_Id = 4045;
            public static string Appeal_Batch_Constant = "APRMB";
            public static string Total_Day_Meta_Data_Name = "TotalDay";
            public static string Remainder1_Meta_Data_Name = "Remainder1";
            public static string Remainder2_Meta_Data_Name = "Remainder2";
            public static string Remainder3_Meta_Data_Name = "Remainder3";
            public static string BalanceDays1_Meta_Data_Name = "BalanceDays1";
            public static string BalanceDays2_Meta_Data_Name = "BalanceDays2";
            public static string BalanceDays3_Meta_Data_Name = "BalanceDays3";
        }

        public static class PaymentRemainderMailBatchConfiguration
        {
            public static string BatchNeedsToRun = "N";
            public static string BatchRunningPeriod = string.Empty;
            public static string BatchRunningTimeInterval = string.Empty;
            public static string BatchRunningTimeIntervalType = string.Empty;
            public static string BatchRunningTime = string.Empty;
            public static string BatchLastRunningDateTime = string.Empty;
            public static int threadSleepTime = 0;


            public static int Payment_Batch_Id = 4045;
            public static string Payment_Batch_Constant = "PYRMB";
            public static string Remainder1_Meta_Data_Name = "Remainder1";
            public static string Remainder2_Meta_Data_Name = "Remainder2";
            public static string Remainder3_Meta_Data_Name = "Remainder3";
            public static string Remainder4_Meta_Data_Name = "Remainder4";
        }
    }
    internal static class InterAppBatchConstantQuery
    {
        //"DbFactory": "MySql.Data.MySqlClient",
        //"DbFactory": "System.Data.SqlClient",
        private const string sqlClient = "System.Data.SqlClient";
        private const string mySqlClient = "MySql.Data.MySqlClient";

        internal static string GetUserGroupQueryByGroupAndUserSerialId(string groupNames, long userSerialId)
        {
            if (string.IsNullOrEmpty(groupNames) || userSerialId <= 0)
                return string.Empty;

            string groupName = GetInConditionValue(groupNames);
            return $"SELECT * FROM ITG_USER_GROUP IUG WITH(NOLOCK) " +
                $"LEFT JOIN ITG_GROUP IG WITH(NOLOCK) ON IUG.GROUP_ID = IG.GROUP_ID " +
                $"WHERE IG.GROUP_NAME IN ({groupName}) AND IUG.USER_SERIAL_ID = {userSerialId} AND IUG.STATUS_VALUE ='ACTIV' AND IG.STATUS_VALUE = 'ACTIV' ";
        }
        internal static string GetQueryForListOfUserByGroup(string groupNames)
        {
            if (string.IsNullOrEmpty(groupNames))
                return string.Empty;

            string groupName = GetInConditionValue(groupNames);

            return @"SELECT * FROM ITG_USER iu WITH(NOLOCK) 
                    inner join ITG_USER_GROUP IUG WITH(NOLOCK) on iu.USER_SERIAL_ID = IUG.USER_SERIAL_ID
                    inner JOIN ITG_GROUP IG WITH(NOLOCK) ON IUG.GROUP_ID = IG.GROUP_ID 
                    WHERE IG.GROUP_NAME IN (" + groupName + ") AND IUG.STATUS_VALUE ='ACTIV' AND IG.STATUS_VALUE = 'ACTIV' ";
        }
        private static string GetInConditionValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            string[] valArray = value.Split(',');

            if (valArray.Count() == 0)
                return string.Empty;

            if (valArray.Count() == 1)
            {
                string newValue = value;
                newValue = "'" + newValue + "'";
                return newValue;
            }

            string inValue = string.Empty;

            foreach (var obj in valArray)
            {
                if (inValue == string.Empty)
                {
                    inValue = "'" + obj + "'";
                }
                else
                {
                    inValue = inValue + "," + "'" + obj + "'";
                }
            }

            return inValue;
        }

        internal const string get_officer_task_report_document_for_today = @"SELECT * FROM APP_OFFICER_TASK_REPORT_DOCUMENT  WITH(NOLOCK) WHERE CONVERT(DATE,REPORT_DATE) = @REPORT_DATE;";

    }
}
