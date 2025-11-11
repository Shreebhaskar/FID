using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails : doCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails
    {
        public cdoCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails()
        {
            name_of_current_country_of_citizeship_id = MasterConstants.nationality_id;
            former_citizenship_type_id = 4074;
            proof_of_former_citizenship_id = 4075;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string name_of_current_country_of_citizeship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string former_citizenship_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string proof_of_former_citizenship_description { get; set; }
    }
}
