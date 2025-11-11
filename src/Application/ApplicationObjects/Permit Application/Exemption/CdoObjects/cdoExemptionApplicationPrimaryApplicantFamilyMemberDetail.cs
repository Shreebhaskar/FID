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
    public class cdoExemptionApplicationPrimaryApplicantFamilyMemberDetail : doExemptionApplicationPrimaryApplicantFamilyMemberDetail
    {
        public cdoExemptionApplicationPrimaryApplicantFamilyMemberDetail()
        {
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id = MasterConstants.gender_id;          
            country_of_passport_id = MasterConstants.nationality_id;           
            preferred_title_id = MasterConstants.preferred_title_id;
            gender_id = MasterConstants.gender_id; ;                   
            marital_status_id = MasterConstants.marital_status_id;     
            relationship_to_applicant_id = MasterConstants.relation_id;
            country_of_birth_id= MasterConstants.nationality_id;
            country_of_citizenship_id = MasterConstants.nationality_id;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string preferred_title_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string proof_of_citizenship_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_birth_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_citizenship_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string marital_status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_existing_permit_description { get; set; }

        [DataMember]
        public string last_edited_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_to_applicant_description { get; set; }

    }
}
