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
    public partial class busOfficerAssignedHistoryReport : busBase
    {
        public busOfficerAssignedHistoryReport()
        {
            ilstbusOfficerAssignedHistoryDetailReport = new List<busOfficerAssignedHistoryDetailReport>();
        }

        [DataMember]
        public string user_full_name {  get; set; }

        [DataMember]
        public decimal avg_tat_in_minutes { get; set; }

        [DataMember]
        public string avg_tat_in_words { get; set; }

        [DataMember]
        public decimal avg_completed_tat_percentage { get; set; }

        [DataMember]
        public List<busOfficerAssignedHistoryDetailReport> ilstbusOfficerAssignedHistoryDetailReport { get; set; }
    }
}
