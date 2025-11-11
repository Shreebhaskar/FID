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
    public class cdoResidentPermitApplicationPrimaryApplicantDependentDetails : doResidentPermitApplicationPrimaryApplicantDependentDetails
    {
        public cdoResidentPermitApplicationPrimaryApplicantDependentDetails()
        {
            country_of_birth_id = MasterConstants.nationality_id;
            //country_of_passport_id = MasterConstants.nationality_id;
            gender_id = MasterConstants.gender_id;
            relationship_id = MasterConstants.relationship_id;
            //is_qualified = MasterConstants.YesConst;
        }
        [DataMember]
        public string last_edited_by_full_name { get; set; }

        [DataMember]
        public DateTime applied_date { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public long permit_application_id { get; set; }

    }
}
