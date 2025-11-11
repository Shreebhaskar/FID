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
    [ITGTable(TableName = "APP_EMPLOYER_LOGO")]
    public class doEmployerLogo : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_LOGO_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_logo_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_ID")]
        public long employer_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LOGO")]
        public string logo { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
