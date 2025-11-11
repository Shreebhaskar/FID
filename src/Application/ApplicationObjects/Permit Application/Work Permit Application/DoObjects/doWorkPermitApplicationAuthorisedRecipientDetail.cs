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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_AUTHORISED_RECIPIENT_DETAIL")]
    public class doWorkPermitApplicationAuthorisedRecipientDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_AUTHORISED_RECIPIENT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_authorised_recipient_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_COMMUNICATION_TO_AUTHORISED_RECIPIENT")]
        public string is_communication_to_authorised_recipient { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GIVEN_NAMES")]
        public string given_names { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BUSINESS_ADDRESS_ID")]
        public long business_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_OF_CORRESPONDENCE_ID")]
        public long address_of_correspondence_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public string mobile_no { get; set; }

    }
}
