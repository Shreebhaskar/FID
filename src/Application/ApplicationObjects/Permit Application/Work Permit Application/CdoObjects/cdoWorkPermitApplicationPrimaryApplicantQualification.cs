using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoWorkPermitApplicationPrimaryApplicantQualification : doWorkPermitApplicationPrimaryApplicantQualification
    {
        public cdoWorkPermitApplicationPrimaryApplicantQualification()
        {

            qualification_id = PermitApplicationConstants.PermitApplication.Qualification_id;
            qualification_type_id = PermitApplicationConstants.PermitApplication.Qualification_Type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string qualification_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string qualification_type_description { get; set; }
    }
}
