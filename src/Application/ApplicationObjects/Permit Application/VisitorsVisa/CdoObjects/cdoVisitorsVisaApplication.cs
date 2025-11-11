using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplication : doVisitorsVisaApplication
    {
        public cdoVisitorsVisaApplication() 
        {
            entry_type_id = 4050;
            applicant_industry_type_id = 0;
            skill_set_type_id = 0;
            purpose_of_visit_id = 4051;
            visa_application_type_id= 4021;
            sponsorship_id = 4052;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string entry_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string applicant_industry_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string skill_set_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string purpose_of_visit_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string visa_application_type_description { get; set; }

        [DataMember]
        public string group_ref_no { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string sponsorship_description { get; set; }

    }
}
