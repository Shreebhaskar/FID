using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji : doVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji
    {
        public cdoVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji()
        {
            relationship_type_id = 4058;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_type_description { get; set; }

    }
}
