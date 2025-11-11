using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails : doStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails
    {
        public cdoStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails()
        {
            duration_of_course_id = 4013;
        }

        [DataMember]
        [ITGConfigValueDescription]

        public string duration_of_course_description { get; set; }
    }
}
