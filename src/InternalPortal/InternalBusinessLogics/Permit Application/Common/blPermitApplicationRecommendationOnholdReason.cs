using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationOnholdReason : blBase
    {
        public blPermitApplicationRecommendationOnholdReason(busPermitApplicationRecommendationOnholdReason abusPermitApplicationRecommendationOnholdReason) : base(abusPermitApplicationRecommendationOnholdReason)
        {
            ibusPermitApplicationRecommendationOnholdReason = abusPermitApplicationRecommendationOnholdReason;
            iDLBase = new dlBase(abusPermitApplicationRecommendationOnholdReason.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationOnholdReason ibusPermitApplicationRecommendationOnholdReason { get; private set; }
    }
}
