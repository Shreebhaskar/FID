using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantLanguageDetails : doCitizenshipApplicationPrimaryApplicantLanguageDetails
    {
        public cdoCitizenshipApplicationPrimaryApplicantLanguageDetails()
        {
            language_type_id = 4076;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string language_type_description { get; set; }

    }
}
