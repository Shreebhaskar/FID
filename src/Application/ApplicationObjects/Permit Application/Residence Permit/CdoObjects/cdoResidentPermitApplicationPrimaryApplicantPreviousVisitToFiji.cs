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
    public class cdoResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji : doResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji
    {
        public cdoResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji()
        {
            permit_type_id = 4004;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
    }
}
