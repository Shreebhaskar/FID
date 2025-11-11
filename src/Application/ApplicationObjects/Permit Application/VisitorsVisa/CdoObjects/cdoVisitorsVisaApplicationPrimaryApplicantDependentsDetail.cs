using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationPrimaryApplicantDependentsDetail : doVisitorsVisaApplicationPrimaryApplicantDependentsDetail
    {
        public cdoVisitorsVisaApplicationPrimaryApplicantDependentsDetail()
        {
            gender_id= MasterConstants.gender_id;
            country_of_birth_id = 1006;
            country_of_passport_id = 1006;
            relationship_id = 1012;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description {  get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }

        [DataMember]
        public string last_edited_by_full_name { get; set; }

    }
}
