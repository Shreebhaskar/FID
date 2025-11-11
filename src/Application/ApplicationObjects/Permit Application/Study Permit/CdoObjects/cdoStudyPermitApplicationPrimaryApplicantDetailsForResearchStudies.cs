using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies : doStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies
    {
        public cdoStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies()
        {
            sponsor_duration_id = 4013;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string sponsor_duration_description { get; set; }
    }
}
