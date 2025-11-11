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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL")]
    public class doWorkPermitApplicationEmployerDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_employer_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_ADDRESS_ID")]
        public long organization_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_ID")]
        public int industry_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_VALUE")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public string mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id { get; set; }

    }
}
