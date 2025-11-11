using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantDependentDetails : doStudyPermitApplicationPrimaryApplicantDependentDetails
    {
        public cdoStudyPermitApplicationPrimaryApplicantDependentDetails()
        {
            country_of_birth_id = 1006;
            gender_id = MasterConstants.gender_id;
            relationship_id = MasterConstants.relationship_id;
        }

        [DataMember]
        public string last_edited_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }
    }
}
