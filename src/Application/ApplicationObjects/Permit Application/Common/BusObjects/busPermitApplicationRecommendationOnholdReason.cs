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
    public partial class busPermitApplicationRecommendationOnholdReason : busBase
    {
        public busPermitApplicationRecommendationOnholdReason()
        {
            idoBase = new cdoPermitApplicationRecommendationOnholdReason();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationOnholdReason idoBase { get; set; }
    }
}
