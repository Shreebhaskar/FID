using ApplicationConstants;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoWorkPermitApplicationGroup : doWorkPermitApplicationGroup
    {
        public cdoWorkPermitApplicationGroup()
        {
            status_id = MasterConstants.common.ActiveStatusId;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}

