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
    public class cdoInstitutionContacts : doInstitutionContacts
    {
        public cdoInstitutionContacts()
        {
            contact_type_id = InstitutionConstants.Institution.contact_type_id;
            status_id = InstitutionConstants.Institution.active_inactive_status_id;
            two_fa_mode_id = MasterConstants.two_fa_mode_id;
            otp_verified = MasterConstants.NoConst;
            two_fa_enabled = MasterConstants.NoConst;
            terms_condition_accepted = MasterConstants.YesConst;
            is_locked = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string contact_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string two_fa_mode_description { get; set; }

        [DataMember]
        public string new_password { get; set; }

        [DataMember]
        public string confirm_password { get; set; } 
		
        [DataMember]
        public int temp_otp { get; set; }
		
        [DataMember]
        public string current_password { get; set; }
        [DataMember]
        public string token { get; set; }
    }
}
