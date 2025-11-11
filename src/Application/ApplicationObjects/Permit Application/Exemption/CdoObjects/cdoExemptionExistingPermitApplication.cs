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
    public class cdoExemptionExistingPermitApplication : doExemptionExistingPermitApplication
    {
        public cdoExemptionExistingPermitApplication()
        {
            status_id = MasterConstants.status_id;
            permit_type_id = MasterConstants.permit_type_id;
            permit_status_id = MasterConstants.permit_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string permit_status_description { get; set; }


    }
}
