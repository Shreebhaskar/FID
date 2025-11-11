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
    public class cdoExemptionApplicationPrimaryApplicantExemptedPersonDetail : doExemptionApplicationPrimaryApplicantExemptedPersonDetail
    {
        public cdoExemptionApplicationPrimaryApplicantExemptedPersonDetail()
        {
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id= MasterConstants.gender_id;
            relationship_id=MasterConstants.relationship_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string preferred_title_description { get; set; }   
        
        [DataMember]
        public string last_edited_by_full_name { get; set; }
    }
}
