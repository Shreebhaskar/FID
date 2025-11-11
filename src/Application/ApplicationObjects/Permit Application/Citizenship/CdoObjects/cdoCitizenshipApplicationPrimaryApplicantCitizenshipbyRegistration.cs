using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration : doCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration
    {
        public cdoCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration()
        {
            type_of_entered_into_fiji_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_entered_into_fiji_permit_description { get; set; }
    }
}
