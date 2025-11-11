using System.Runtime.Serialization;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPiUpliftApplication : doPiUpliftApplication
    {
        public cdoPiUpliftApplication()
        {
            reason_for_pi_uplift_id = 4085;
            breached_permit_id = 4004;
            granted_pi_uplift_status_id = 4087;
            applicant_nationality_id = 1006;
            current_location_id = 4088;
            outside_fiji_resident_purpose_id = 4087;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string reason_for_pi_uplift_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string breached_permit_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string granted_pi_uplift_status_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string applicant_nationality_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string current_location_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string outside_fiji_resident_purpose_description { get; set; }
    }
}
