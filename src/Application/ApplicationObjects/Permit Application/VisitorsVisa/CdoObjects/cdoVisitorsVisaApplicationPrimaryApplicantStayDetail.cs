using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationPrimaryApplicantStayDetail : doVisitorsVisaApplicationPrimaryApplicantStayDetail
    {
        public cdoVisitorsVisaApplicationPrimaryApplicantStayDetail()
        {
            arrival_from_id = 1006;
            next_country_to_visit_id = 1006;
            source_of_financial_support_id = 4052;
            duration_of_stay_id = 1021;
            stay_type_in_fiji_id = 4063;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string arrival_from_description {  get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string next_country_to_visit_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string source_of_financial_support_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string duration_of_stay_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string stay_type_in_fiji_description { get; set; }

    }
}
