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
    [ITGTable(TableName = "APP_APPEAL_APPLICATION_REQUIRED_INFORMATION")]
    public class doAppealApplicationRequiredInformation : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_REQUIRED_INFORMATION_ID", IsPrimary = true, IsIdentity = true)]
        public long APPEAL_APPLICATION_REQUIRED_INFORMATION_ID { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long PERMIT_APPLICATION_ID { get; set; }
       
        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_FOR_REJECTION")]
        public string reason_for_rejection { get; set; }

    }
}
