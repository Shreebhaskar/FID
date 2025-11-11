using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears : doCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears
    {
        public cdoCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears()
        {
            permit_type_id = PermitApplicationConstants.PermitApplication.permit_category_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
    }
}
