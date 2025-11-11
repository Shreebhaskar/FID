using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsPermitEntensionApplicationDetail : doVisitorsPermitEntensionApplicationDetail
    {
        public cdoVisitorsPermitEntensionApplicationDetail()
        {
            destination_country_after_leaving_fiji_id = 1006;
            reason_of_extension_id = 4055;
            duration_of_stay_id = 1021;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string destination_country_after_leaving_fiji_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string reason_of_extension_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string duration_of_stay_description { get; set; }
    }
}
