using Galaxy.BaseObjects;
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
    public partial class busOfficerAssignedHistoryReportSearch : busBase
    {
        [DataMember]
        public string assigned_to {  get; set; }

        [DataMember]
        public DateTime? assigned_date_from { get; set; }

        [DataMember]
        public DateTime? assigned_date_to { get; set; }
    }
}
