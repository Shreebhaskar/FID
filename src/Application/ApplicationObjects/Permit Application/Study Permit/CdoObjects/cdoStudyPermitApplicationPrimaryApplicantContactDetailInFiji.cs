using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantContactDetailInFiji : doStudyPermitApplicationPrimaryApplicantContactDetailInFiji
    {
        public cdoStudyPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            relationship_type_id = 4059;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_type_description { get; set; }
    }
}
