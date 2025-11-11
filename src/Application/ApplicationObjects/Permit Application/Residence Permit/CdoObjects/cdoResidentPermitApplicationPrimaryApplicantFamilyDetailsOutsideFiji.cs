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
    public class cdoResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji : doResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji
    {
        public cdoResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            gender_id = MasterConstants.gender_id;
            country_of_residence_id = MasterConstants.nationality_id;
            relationship_id = 1012;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_residence_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }
    }
}
