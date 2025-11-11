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
    public class cdoExemptionApplicationPrimaryApplicantEmploymentDetail : doExemptionApplicationPrimaryApplicantEmploymentDetail
    {
        public cdoExemptionApplicationPrimaryApplicantEmploymentDetail()
        {
            foregin_country_id = MasterConstants.nationality_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string foregin_country_description { get; set; }
        [DataMember]
      
        public string last_edited_by_full_name { get; set; }
    }

}
