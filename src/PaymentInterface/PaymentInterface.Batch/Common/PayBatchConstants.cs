namespace PaymentInterface.Batch
{
    internal static class PayBatchConstants
    {
        public static class LogType
        {
            public const int LOG_TYPE_ID = 7;
            public const string LOG_TYPE_CONST = "LOGTY";
            public const string SUMMARY_TYPE_CONST = "SUMRY";
            public const string DETAIL_TYPE_CONST = "DETIL";

            public const string BATCH_PROCESS_NAME = "Payment Status Checker Batch";

            public static string DETAIL_LOG_MESSAGE = "Summary";
            public static string SUMMARY_LOG_MESSAGE = "Detail";

        }
        public static class Configuration
        {
            public static class Default
            {
                public const int Default_Timeout = 5; // seconds
                public static int Default_Retry_Count = 3; // count
            }
            public static class TimeOut
            {
                public static int threadSleepTime = 0;
                public static int threadSleepTimeInMin = 0;
            }
        }
        public class PaymentTransactionBatch
        {
            public const int PAYMENT_BATCH_CONFIG_ID = 5015;
            public const string PAYMENT_BATCH_CONST = "PYBTH";
            public const string PAYMENT_BATCH_TIMEOUT_META = "PaymentBatchTimeout";
            public const string IS_PAYMENT_BATCH_RUN_META = "IsPaymentNeedsToRun";
            public const string TRANSACTION_TIME_META = "TransactionTime";
        }
    }
}
