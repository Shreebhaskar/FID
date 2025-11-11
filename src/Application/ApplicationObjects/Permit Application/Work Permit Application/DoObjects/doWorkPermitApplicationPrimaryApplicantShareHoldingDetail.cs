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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_SHARE_HOLDING_DETAIL")]
    public class doWorkPermitApplicationPrimaryApplicantShareHoldingDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_SHARE_HOLDING_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_share_holding_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_BUSINESS")]
        public string name_of_business { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SHARE_HOLDING_PERCENTAGE", Precision = 5, Scale = 2)]
        public decimal share_holding_percentage { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MONETARY_VALUE", Precision = 18, Scale = 2)]
        public decimal monetary_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_COMMENSEMENT_OF_BUSINESS")]
        public DateTime? date_of_commensement_of_business { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
