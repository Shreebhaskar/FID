using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_POSITION_DETAIL")]
    public class doWorkPermitApplicationPrimaryApplicantPositionDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_POSITION_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_position_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION_OF_EMPLOYEE")]
        public string position_of_employee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DUTIES_OF_EMPLOYEE")]
        public string duties_of_employee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_LOCAL_EMPLOYEES")]
        public int number_of_local_employees { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_EXPATRIATE_EMPLOYEES")]
        public int number_of_expatriate_employees { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_POSITION_NEW")]
        public string is_position_new { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DETAILS_OF_PREVIOUS_WORKING_PERSON")]
        public string details_of_previous_working_person { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPERIENCE_NEEDED_FOR_POSITION")]
        public int experience_needed_for_position { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATON_NEEDED_FOR_POSITION")]
        public string qualificaton_needed_for_position { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_QUALIFICATION")]
        public string primary_applicant_qualification { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_WHY_POSITION_CANNOT_FILLED_BY_LOCAL")]
        public string reason_why_position_cannot_filled_by_local { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_WHY_LOCAL_APPLICANTS_NOT_SUITABLE")]
        public string reason_why_local_applicants_not_suitable { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRAINING_PLAN_FOR_LOCAL_APPLICANTS")]
        public string training_plan_for_local_applicants { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION_NAME")]
        public string position_name { get; set; }

    }
}
