using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization : doCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization
    {
        public cdoCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization()
        {
            type_of_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_permit_description { get; set; }
    }
}
