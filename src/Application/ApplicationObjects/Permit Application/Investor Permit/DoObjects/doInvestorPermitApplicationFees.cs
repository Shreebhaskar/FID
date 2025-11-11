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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_FEES")]
    public class doInvestorPermitApplicationFees : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_FEES_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_fees_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_application_id")]
        public long investor_permit_application_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "PERMIT_MASTER_FEES_DETAIL_ID")]
    public long permit_master_fees_detail_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "OLD_VALUE")]
    public string old_value { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "FEES_AMOUNT", Precision = 18, Scale = 2)]
    public decimal fees_amount { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TAX_AMOUNT", Precision = 18, Scale = 2)]
        public decimal tax_amount { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_FEE", Precision = 18, Scale = 2)]
        public decimal total_fee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TAX_PERCENTAGE", Precision = 5, Scale = 2)]
        public decimal tax_percentage { get; set; }

    }
}
