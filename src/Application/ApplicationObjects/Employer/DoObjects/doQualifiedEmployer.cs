using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_QUALIFIED_EMPLOYER")]
    public class doQualifiedEmployer : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "QUALIFIED_EMPLOYER_ID", IsPrimary = true, IsIdentity = true)]
        public long qualified_employer_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_NAME")]
        public string employer_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BRN_NUMBER")]
        public string brn_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FROM_DATE")]
        public DateTime? from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TO_DATE")]
        public DateTime? to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public long status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }
    }
}
