using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantReferenceDetails : doCitizenshipApplicationPrimaryApplicantReferenceDetails
    {
        public cdoCitizenshipApplicationPrimaryApplicantReferenceDetails()
        {
            preferred_title_id = MasterConstants.preferred_title_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string preferred_title_description { get; set; }
    }
}
