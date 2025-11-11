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
    [ITGTable(TableName = "APP_EMPLOYER_COMMENTS")]
    public class doEmployerComments : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_COMMENTS_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_comments_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_ID")]
        public long employer_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_BY")]
        public string entered_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_DATE")]
        public DateTime? entered_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
