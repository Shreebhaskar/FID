using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantRenunciationDetails : doCitizenshipApplicationPrimaryApplicantRenunciationDetails
    {
        public cdoCitizenshipApplicationPrimaryApplicantRenunciationDetails()
        {
            new_country_of_citizenship_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string new_country_of_citizenship_description { get; set; }
    }
}
