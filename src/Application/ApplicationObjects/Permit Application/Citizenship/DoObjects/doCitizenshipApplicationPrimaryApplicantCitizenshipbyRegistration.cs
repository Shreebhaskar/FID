using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_CITIZENSHIP_BY_REGISTRATION")]
    public class doCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_CITIZENSHIP_BY_REGISTRATION_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_citizenship_by_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_ENTRY_INTO_FIJI")]
        public DateTime? date_of_entry_into_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ENTERED_INTO_FIJI_PERMIT_ID")]
        public int type_of_entered_into_fiji_permit_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ENTERED_INTO_FIJI_PERMIT_VALUE")]
        public string type_of_entered_into_fiji_permit_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_CITIZENSHIP_OR_EXEMPTION_ISSUED")]
        public DateTime? date_of_citizenship_or_exemption_issued { get; set; }
    }
}
