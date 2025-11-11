using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationCheckList : blBase
    {
        public blPermitApplicationRecommendationCheckList(busPermitApplicationRecommendationCheckList abusPermitApplicationRecommendationCheckList) : base(abusPermitApplicationRecommendationCheckList)
        {
            ibusPermitApplicationRecommendationCheckList = abusPermitApplicationRecommendationCheckList;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCheckList.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCheckList ibusPermitApplicationRecommendationCheckList { get; private set; }
    }
}
