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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PERSON_CURRENT_EMPLOYMENT")]
    public class doWorkPermitApplicationPersonCurrentEmployment : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PERSON_CURRENT_EMPLOYMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_person_current_employment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_EMPLOYMENT_STATUS_ID")]
        public int current_employment_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_EMPLOYMENT_STATUS_VALUE")]
        public string current_employment_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BUSINESS_OR_ORGANIZATION_NAME")]
        public string business_or_organization_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BUSINESS_OR_ORGANIZATION_ADDRESS_ID")]
        public long business_or_organization_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION_HELD")]
        public string position_held { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE_OF_EMPLOYMENT")]
        public DateTime? start_date_of_employment { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERSON_NAME")]
        public string contact_person_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERSON_POSITION")]
        public string contact_person_position { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERSON_EMAIL_ID")]
        public string contact_person_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERSON_PHONE_NO")]
        public string contact_person_phone_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
