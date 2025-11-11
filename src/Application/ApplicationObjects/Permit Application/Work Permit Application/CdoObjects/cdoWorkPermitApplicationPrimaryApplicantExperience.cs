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
    public class cdoWorkPermitApplicationPrimaryApplicantExperience : doWorkPermitApplicationPrimaryApplicantExperience
    {
        public cdoWorkPermitApplicationPrimaryApplicantExperience()
        {
            experience_id = PermitApplicationConstants.PermitApplication.Experience_id;
            experience_type_id = PermitApplicationConstants.PermitApplication.Experience_Type_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string experience_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string experience_type_description { get; set; }
    }
}
