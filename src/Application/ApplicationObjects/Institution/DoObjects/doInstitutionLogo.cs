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
    [ITGTable(TableName = "APP_INSTITUTION_LOGO")]
    public class doInstitutionLogo : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_LOGO_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_logo_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_ID")]
        public long institution_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LOGO")]
        public string logo { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
