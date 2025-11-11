using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_DETAIL")]
    public class doWorkPermitApplicationEmployeeContractDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_employee_contract_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "JOB_TITLE")]
        public string job_title { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_CONTRACT")]
        public int duration_of_contract { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_ID")]
        public int duration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_VALUE")]
        public string duration_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMUNERATION_RATE", Precision = 18, Scale = 2)]
        public decimal remuneration_rate { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMUNERATION_ID")]
        public int remuneration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMUNERATION_VALUE")]
        public string remuneration_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYMENT_START_DATE")]
        public DateTime? employment_start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYMENT_END_DATE")]
        public DateTime? employment_end_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HOURS_OF_WORK_FROM")]
        public DateTime? hours_of_work_from { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HOURS_OF_WORK_TO")]
        public DateTime? hours_of_work_to { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_SHIFT_HOUR_WORK")]
        public string is_shift_hour_work { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SHIFT_HOUR")]
        public int shift_hour { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROBATIONARY_PERIOD")]
        public int probationary_period { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ALLOWANCE_ID")]
        public int allowance_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ALLOWANCE_VALUE")]
        public string allowance_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PLACE_OF_WORK")]
        public string place_of_work { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROBATIONARY_PERIOD_ID")]
        public int probationary_period_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROBATIONARY_PERIOD_VALUE")]
        public string probationary_period_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "REMUNERATION_PERIOD_ID")]
        public int remuneration_period_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMUNERATION_PERIOD_VALUE")]
        public string remuneration_period_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "REST_PERIOD")]
        public string rest_period { get; set; }

    }
}
