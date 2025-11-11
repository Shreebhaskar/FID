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
    public class cdoEmbassyRegistrationEmailHistory : doEmbassyRegistrationEmailHistory
    {
        public cdoEmbassyRegistrationEmailHistory()
        {
            status_id = EmbassyRegistrationConstants.EmbassyRegistration.status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}
