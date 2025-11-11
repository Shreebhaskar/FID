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
    public class cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFiji : doResidentPermitApplicationPrimaryApplicantDetailsStayInFiji
    {
        public cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFiji()
        {
            permit_or_citizen_type_id = 4071;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_or_citizen_type_description { get; set; }

    }
}
