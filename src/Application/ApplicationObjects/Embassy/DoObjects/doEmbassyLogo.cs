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
    [ITGTable(TableName = "APP_EMBASSY_LOGO")]
    public class doEmbassyLogo : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMBASSY_LOGO_ID", IsPrimary = true, IsIdentity = true)]
        public long embassy_logo_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMBASSY_ID")]
        public long embassy_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LOGO")]
        public string logo { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
