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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION")]
    public class doWorkPermitApplication : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENTLY_OUTSIDE_OF_FIJI")]
        public string currently_outside_of_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDENTED_ARRAIVAL_DATE")]
        public DateTime? indented_arraival_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_INCLUDING_DEPENDENT")]
        public string is_including_dependent { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        //For Questionair

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_QUESTIONER_ID")]
        public int application_type_questioner_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_QUESTIONER_VALUE")]
        public string application_type_questioner_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_EMPLOYED_WITH_ORGANIAZTION_QUESTIONER_ID")]
        public int applicant_employed_with_organiaztion_questioner_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_EMPLOYED_WITH_ORGANIAZTION_QUESTIONER_VALUE")]
        public string applicant_employed_with_organiaztion_questioner_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLYING_PERIOD_ID")]
        public int applying_period_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLYING_PERIOD_VALUE")]
        public string applying_period_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER_ID")]
        public int industry_type_questioner_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER_VALUE")]
        public string industry_type_questioner_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_QUESTIONER_ID")]
        public int applicant_type_questioner_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_QUESTIONER_VALUE")]
        public string applicant_type_questioner_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_INDUSTRY_TYPE_ID")]
        public int applicant_industry_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_INDUSTRY_TYPE_VALUE")]
        public string applicant_industry_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_ID")]
        public int skill_set_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_VALUE")]
        public string skill_set_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PURPOSE_OF_APPLICATION_ID")]
        public int purpose_of_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PURPOSE_OF_APPLICATION_VALUE")]
        public string purpose_of_application_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_PURPOSE")]
        public string other_purpose { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_GROUP_ID")]
        public long work_permit_application_group_id { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include { get; set; }

    }
}
