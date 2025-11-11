namespace PermitApplicationDocumentBatch
{
    internal static class PermitAppDocumentBatchConstants
    {
        public static class LogType
        {
            public const int LOG_TYPE_ID = 7;
            public const string LOG_TYPE_CONST = "LOGTY";
            public const string SUMMARY_TYPE_CONST = "SUMRY";
            public const string DETAIL_TYPE_CONST = "DETIL";

            public static string BATCH_PROCESS_NAME = string.Empty;

            public static string DETAIL_LOG_MESSAGE = "Summary";
            public static string SUMMARY_LOG_MESSAGE = "Detail";

        }
        public static class IndicesNames
        {
            public const string Application_Number = "Application Number";
            public const string Passport_Number = "Passport Number";
            public const string Document_Name = "Document Name";
            public const string Document_Number = "Document Number";
            public const string Issue_Date = "Issue Date";
            public const string Expiry_Date = "Expiry Date";

        }
        public static class Common
        {
            public const string Y = "Y";
            public const string N = "N";

            public const string Zero = "0";
            public const string One = "1";

            public static class BatchName
            {
                public const string PermitAppDocumentBatchName = "PermitAppDocumentBatch";
            }

            public static class BatchUserName
            {
                public const string PermitAppDocumentBatchName = "PermitAppDocumentBatchUser";
            }

        }
        public static class PermitAppDocumentBatchConfiguration
        {
            public static string BatchNeedsToRun = "N";
            public static string BatchRunningPeriod = string.Empty;
            public static string BatchRunningTimeInterval = string.Empty;
            public static string BatchRunningTimeIntervalType = string.Empty;
            public static string BatchRunningTime = string.Empty;
            public static string BatchLastRunningDateTime = string.Empty;
            public static int threadSleepTime = 0;
        }

        public static class WorkPermit
        {
            public const string cabinet_starting_name = "Work Permit - ";
        }

        public static class StudyPermit
        {
            public const string cabinet_starting_name = "Study Permit - ";
        }

        public static class ResidentPermit
        {
            public const string cabinet_starting_name = "Resident Permit - ";
        }

        public static class VisitorVisa
        {
            public const string cabinet_starting_name = "Visitor Visa - ";
        }

        public static class InvestorPermit
        {
            public const string cabinet_starting_name = "Investor Permit - ";
        }

        public static class SP_NAME
        {
            public const string APP_SP_GetAllDocumentsForPermitAppUploadToContentVerse = "APP_SP_GetAllDocumentsForPermitAppUploadToContentVerse";
            public const string APP_SP_UpdateDocumentDetailsAfterUploadToContentverse = "APP_SP_UpdateDocumentDetailsAfterUploadToContentverse";
            public const string APP_SP_UpdatePermitApplicationAfterUploadToContentverse = "APP_SP_UpdatePermitApplicationAfterUploadToContentverse";
        }
    }
}
