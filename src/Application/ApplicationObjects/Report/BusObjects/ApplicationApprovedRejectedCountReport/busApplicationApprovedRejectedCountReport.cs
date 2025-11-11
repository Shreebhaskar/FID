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
    public partial class busApplicationApprovedRejectedCountReport : busBase
    {
        public busApplicationApprovedRejectedCountReport()
        {
            ilstbusApplicationApprovedRejectedCountDetailReport = new List<busApplicationApprovedRejectedCountDetailReport>();
        }

        [DataMember]
        public int total_count {  get; set; }

        [DataMember]
        public int total_approved_count { get; set; }

        [DataMember]
        public int total_rejected_count { get; set; }

        [DataMember]
        public int total_appeal_count { get; set; }

        [DataMember]
        public int average_tat_in_days { get; set; }

        [DataMember]
        public List<busApplicationApprovedRejectedCountDetailReport> ilstbusApplicationApprovedRejectedCountDetailReport { get; set; }
    }
}
