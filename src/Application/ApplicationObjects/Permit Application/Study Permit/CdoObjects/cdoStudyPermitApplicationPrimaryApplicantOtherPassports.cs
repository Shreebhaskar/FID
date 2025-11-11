using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantOtherPassports : doStudyPermitApplicationPrimaryApplicantOtherPassports
    {
        public cdoStudyPermitApplicationPrimaryApplicantOtherPassports()
        {
            country_of_passport_id = 1006;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }
    }
}
