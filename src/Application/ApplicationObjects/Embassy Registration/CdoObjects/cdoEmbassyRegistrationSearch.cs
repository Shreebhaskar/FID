using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoEmbassyRegistrationSearch : doEmbassyRegistrationSearch
    {
        public cdoEmbassyRegistrationSearch()
        {
            status_id = EmbassyRegistrationConstants.EmbassyRegistration.search_status_id;
            internal_registration_status_id = EmbassyRegistrationConstants.EmbassyRegistration.status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string internal_registration_status_description { get; set; }
    }
}
