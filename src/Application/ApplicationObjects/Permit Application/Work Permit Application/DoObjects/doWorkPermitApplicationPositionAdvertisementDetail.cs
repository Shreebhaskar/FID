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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_POSITION_ADVERTISEMENT_DETAIL")]
    public class doWorkPermitApplicationPositionAdvertisementDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_POSITION_ADVERTISEMENT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_position_advertisement_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_ID")]
        public long work_permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEWSPAPER_NAME")]
        public string newspaper_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISSUE_DATE")]
        public DateTime? issue_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_APPLICANTS")]
        public int number_of_applicants { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESULT")]
        public string result { get; set; }

    }
}
