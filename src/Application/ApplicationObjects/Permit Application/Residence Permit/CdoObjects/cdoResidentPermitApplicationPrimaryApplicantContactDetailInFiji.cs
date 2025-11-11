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
    public class cdoResidentPermitApplicationPrimaryApplicantContactDetailInFiji : doResidentPermitApplicationPrimaryApplicantContactDetailInFiji
    {
        public cdoResidentPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            relationship_type_id = 4059;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_type_description { get; set; }
    }
}
