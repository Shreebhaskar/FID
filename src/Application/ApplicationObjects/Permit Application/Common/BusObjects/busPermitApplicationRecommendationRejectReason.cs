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
    public partial class busPermitApplicationRecommendationRejectReason : busBase
    {
        public busPermitApplicationRecommendationRejectReason()
        {
            idoBase = new cdoPermitApplicationRecommendationRejectReason();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationRejectReason idoBase { get; set; }
    }
} 
