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
    public class cdoExemptionApplication : doExemptionApplication
    {
        public cdoExemptionApplication()
        {
            currently_outside_of_fiji = MasterConstants.YesConst;
            marital_status_id = 7001;
            current_valid_permit_type_id = MasterConstants.current_valid_permit_types;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string marital_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string current_valid_permit_type_description { get; set; }


    }
}
