using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji : doStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji
    {
        public cdoStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji()
        {
            permit_type_id = 4004;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
    }
}
