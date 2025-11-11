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
    public partial class busApplicationApprovedRejectedCountDetailReport : busBase
    {
        [DataMember]
        public string permit_application_no {  get; set; }

        [DataMember]
        public string employer_or_individual_name { get; set; }

        [DataMember]
        public string applicant_passport_number { get; set; }

        [DataMember]
        public string application_status { get; set; }

        [DataMember]
        public DateTime? submitted_date { get; set; }

        [DataMember]
        public DateTime? payment_date { get; set; }

        [DataMember]
        public DateTime? approved_or_rejected_date { get; set; }

        [DataMember]
        public int completed_tat { get; set; }

        [DataMember]
        public int total_tat { get; set; }
    }
}
