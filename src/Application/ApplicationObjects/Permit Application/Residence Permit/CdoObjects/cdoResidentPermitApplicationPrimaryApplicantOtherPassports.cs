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
    public class cdoResidentPermitApplicationPrimaryApplicantOtherPassports : doResidentPermitApplicationPrimaryApplicantOtherPassports
    {
        public cdoResidentPermitApplicationPrimaryApplicantOtherPassports()
        {
            country_of_passport_id = 1006;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }
    }
}
