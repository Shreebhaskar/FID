using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAppealApplicationRecommendation : blBase
    {
        public blAppealApplicationRecommendation(busAppealApplicationRecommendation abusAppealApplicationRecommendation) : base(abusAppealApplicationRecommendation)
        {
            ibusAppealApplicationRecommendation = abusAppealApplicationRecommendation;
            iDLBase = new dlBase(abusAppealApplicationRecommendation.idoBase);
        }

        [DataMember]
        public busAppealApplicationRecommendation ibusAppealApplicationRecommendation { get; private set; }
    }
}
