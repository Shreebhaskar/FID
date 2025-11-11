using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantOtherPreviousPassport : doCitizenshipApplicationPrimaryApplicantOtherPreviousPassport
    {
        public cdoCitizenshipApplicationPrimaryApplicantOtherPreviousPassport()
        {
            country_of_passport_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }
    }
}
