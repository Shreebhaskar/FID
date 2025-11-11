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
    public class cdoWorkPermitApplicationPersonCurrentEmployment : doWorkPermitApplicationPersonCurrentEmployment
    {
        public cdoWorkPermitApplicationPersonCurrentEmployment()
        {
            current_employment_status_id = MasterConstants.employment_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string current_employment_status_description { get; set; }
    }
}
