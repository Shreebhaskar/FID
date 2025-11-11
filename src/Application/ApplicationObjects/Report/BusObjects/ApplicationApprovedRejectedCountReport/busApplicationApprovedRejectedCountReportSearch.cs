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
    public partial class busApplicationApprovedRejectedCountReportSearch : busBase
    {
        [DataMember]
        public string permit_application_no {  get; set; }

        [DataMember]
        public string employer_or_individual_name { get; set; }

        [DataMember]
        public string applicant_passport_number { get; set; }

        [DataMember]
        public string application_status_value { get; set; }

        [DataMember]
        public DateTime? submitted_date_from { get; set; }

        [DataMember]
        public DateTime? submitted_date_to { get; set; }

        [DataMember]
        public DateTime? payment_date_from { get; set; }
        [DataMember]
        public DateTime? payment_date_to { get; set; }

        [DataMember]
        public DateTime? approved_or_rejected_date_from { get; set; }
        [DataMember]
        public DateTime? approved_or_rejected_date_to { get; set; }

        [DataMember]
        public int completed_tat_from { get; set; }

        [DataMember]
        public int completed_tat_to { get; set; }

        [DataMember]
        public string applicant_name { get; set; }
    }
}
