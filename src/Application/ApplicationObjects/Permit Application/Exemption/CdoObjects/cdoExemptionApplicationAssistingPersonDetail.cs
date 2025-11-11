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
    public class cdoExemptionApplicationAssistingPersonDetail : doExemptionApplicationAssistingPersonDetail
    {
        public cdoExemptionApplicationAssistingPersonDetail()
        {
            assistance_third_party_id = MasterConstants.third_party_assistance;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string declaration_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string assistance_third_party_description { get; set; }
        [DataMember]
        public string last_edited_by_full_name { get; set; }
    }
}
