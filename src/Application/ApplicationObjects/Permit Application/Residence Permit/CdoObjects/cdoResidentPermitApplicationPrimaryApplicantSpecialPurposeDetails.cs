using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails : doResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails
    {
        public cdoResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails()
        {
            duration_of_stay_id = 4013;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string duration_of_stay_description { get; set; }
    }
}
