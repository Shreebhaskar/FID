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
    public class cdoIndividualUser : doIndividualUser
    {
        public cdoIndividualUser()
        {
            nationality_id = IndividualUserConstants.IndividualRegistration.Natinality_Id;
            gender_id = IndividualUserConstants.IndividualRegistration.Gender_Id;
            change_password = MasterConstants.NoConst;
            otp_verified = MasterConstants.NoConst;
            is_locked = MasterConstants.NoConst;
            two_fa_enabled = MasterConstants.NoConst;
            two_fa_mode_id = MasterConstants.two_fa_mode_id;
            terms_condition_accepted = MasterConstants.NoConst;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string gender_description { get; set; }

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

        [DataMember]
        public long total_application_count { get; set; }

        [DataMember]
        public long total_approved_count { get; set; }

        [DataMember]
        public long total_rejected_count { get; set; }

        [DataMember]
        public long approved_Percentage { get; set; }

        [DataMember]
        public long reject_Percentage { get; set; }


        [DataMember]
        public long pending_Percentage { get; set; }
    }
}
