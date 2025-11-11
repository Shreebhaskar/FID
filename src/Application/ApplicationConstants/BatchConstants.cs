using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
    public static class BatchConstants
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
        public static class Common
        {
            public const int intenral_application_batch_config_id = 4045;

            public const string onhold_batch_config_const = "OHABC";
            public const string investor_balance_remainder_mail_batch_config_const = "IBRMB";
            public const string appeal_remainder_batch_mail_batch_config_const = "APRMB";
            public const string payment_remainder_batch_mail_batch_config_const = "PYRMB";

            public const string permit_app_document_batch_config_const = "PADBC";
            public static class BatchNeedsToRun
            {
                public const int batch_needs_to_run_config_id = 1019;
                public const string yes_config_const = "Y";
                public const string no_config_const = "N";
            }

            public static class BatchRunningPeriod
            {
                public const int batch_running_period_config_id = 1020;
                public const string daily_config_const = "DAILY";
                public const string weekly_config_const = "WEKLY";
                public const string monthly_config_const = "MNTLY";
                public const string yearly_config_const = "YERLY";
                public const string not_specified_config_const = "NTSPC";
            }

            public static class BatchRunningTimeIntervalType
            {
                public const int batch_running_time_interval_type_config_id = 1021;
                public const string hours_config_const = "HOURS";
                public const string days_config_const = "DAYS";
                public const string weeks_config_const = "WEEKS";
                public const string months_config_const = "MONTS";
                public const string years_config_const = "YEARS";
                public const string not_specified_config_const = "NTSPC";
            }

            public static class BatchRunningTime
            {
                public const int batch_running_time_config_id = 1022;
                public const string time_1am_config_const = "01";
                public const string time_2am_config_const = "02";
                public const string time_3am_config_const = "03";
                public const string time_4am_config_const = "04";
                public const string time_5am_config_const = "05";
                public const string time_6am_config_const = "06";
                public const string time_7am_config_const = "07";
                public const string time_8am_config_const = "08";
                public const string time_9am_config_const = "09";
                public const string time_10am_config_const = "10";
                public const string time_11am_config_const = "11";
                public const string time_12pm_config_const = "12";
                public const string time_1pm_config_const = "13";
                public const string time_2pm_config_const = "14";
                public const string time_3pm_config_const = "15";
                public const string time_4pm_config_const = "16";
                public const string time_5pm_config_const = "17";
                public const string time_6pm_config_const = "18";
                public const string time_7pm_config_const = "19";
                public const string time_8pm_config_const = "20";
                public const string time_9pm_config_const = "21";
                public const string time_10pm_config_const = "22";
                public const string time_11pm_config_const = "23";
                public const string time_12am_config_const = "24";
            }

            public static class MetadataNames
            {
                public const string batch_needs_to_run_metadata_name = "BatchNeedsToRun";
                public const string batch_running_period_metadata_name = "BatchRunningPeriod";
                public const string batch_running_time_interval_metadata_name = "BatchRunningTimeInterval";
                public const string batch_running_time_interval_type_metadata_name = "BatchRunningTimeIntervalType";
                public const string batch_running_time_metadata_name = "BatchRunningTime";
                public const string batch_last_running_datetime_metadata_name = "BatchLastRunningDateTime";
            }
        }
    }
}
