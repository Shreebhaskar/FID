using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail : doVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail
    {
        public cdoVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {
            result_of_application_id = 4054;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string result_of_application_description { get; set; }
    }
}
