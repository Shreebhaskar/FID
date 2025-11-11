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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_OVERSEAS_EMPLOYER_DETAIL")]
    public class doWorkPermitApplicationOverseasEmployerDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_OVERSEAS_EMPLOYER_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_overseas_employer_detail_id { get; set; }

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
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public string mobile_no { get; set; }

    }
}
