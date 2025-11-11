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
    public class cdoResidentPermitApplication : doResidentPermitApplication
    {
        public cdoResidentPermitApplication()
        {
            special_purpose_id = 4070;
            primary_permit_type_id = 4003;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string special_purpose_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string primary_permit_type_description { get; set; }

        
    }
}
