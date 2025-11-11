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
    public partial class busOfficerAssignedHistoryDetailReport : busBase
    {
        [DataMember]
        public string permit_application_no {  get; set; }

        [DataMember]
        public string employer_or_individual_name { get; set; }

        [DataMember]
        public string applicant_passport_number { get; set; }

        [DataMember]
        public string applicant_name { get; set; }

        [DataMember]
        public string application_status { get; set; }

        [DataMember]
        public DateTime? submitted_date { get; set; }

        [DataMember]
        public string step_name { get; set; }

        [DataMember]
        public string step_status { get; set; }

        [DataMember]
        public DateTime? assigned_date_time { get; set; }

        [DataMember]
        public decimal actual_tat_in_minutes { get; set; }

        [DataMember]
        public decimal completed_tat_percentage { get; set; }

        [DataMember]
        public string actual_tat_in_words { get; set; }
    }
}
