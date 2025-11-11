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
    public class cdoResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji : doResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji
    {
        public cdoResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji()
        {
            relationship_id = 4059;
            permit_or_citizen_type_id = 4071;

        }
        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_or_citizen_type_description { get; set; }
    }
}
