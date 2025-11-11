using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies : doStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies
    {
        public cdoStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies()
        {
            financial_support_type_id = 4056;
            sponsor_duration_id = 4013;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string financial_support_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string sponsor_duration_description { get; set; }
    }
}
