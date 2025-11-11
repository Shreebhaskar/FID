using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using static ApplicationConstants.EmbassyConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoEmbassy : doEmbassy
    {
        public cdoEmbassy()
        {
            organization_type_id = EmbassyConstants.Embassy.organization_type_id;
            industry_type_id = EmbassyConstants.Embassy.industry_type_id;
            status_id = MasterConstants.common.ActiveStatusId;
            nationality_id = MasterConstants.nationality_id;
            is_listed_embassy = MasterConstants.NoConst;
            embassy_type_id = EmbassyRegistrationConstants.EmbassyRegistration.embassy_type;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }

        [DataMember]
        public long total_application_count { get; set; }

        [DataMember]
        public long total_approved_count { get; set; }

        [DataMember]
        public long total_rejected_count { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string is_qualified_employer { get; set; }

        [DataMember]
        public string token { get; set; }


        [DataMember]
        public long approved_Percentage { get; set; }

        [DataMember]
        public long reject_Percentage { get; set; }

        [DataMember]
        public long pending_Percentage { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string embassy_type_description { get; set; }
    }
}
