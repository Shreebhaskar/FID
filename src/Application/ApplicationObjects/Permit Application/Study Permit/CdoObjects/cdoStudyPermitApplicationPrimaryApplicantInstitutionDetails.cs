using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantInstitutionDetails : doStudyPermitApplicationPrimaryApplicantInstitutionDetails
    {
        public cdoStudyPermitApplicationPrimaryApplicantInstitutionDetails()
        {
            name_of_institution_id = 4065;
            sponsor_duration_id = 4013;
            name_of_school_id = 4072;
            name_of_sponsor_id = 4073;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string name_of_institution_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string sponsor_duration_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string name_of_school_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string name_of_sponsor_description { get; set; }
    }
}
