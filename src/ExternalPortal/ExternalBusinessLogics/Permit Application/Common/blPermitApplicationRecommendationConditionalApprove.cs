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
    public class blPermitApplicationRecommendationConditionalApprove : blBase
    {
        public blPermitApplicationRecommendationConditionalApprove(busPermitApplicationRecommendationConditionalApprove abusPermitApplicationRecommendationConditionalApprove) : base(abusPermitApplicationRecommendationConditionalApprove)
        {
            ibusPermitApplicationRecommendationConditionalApprove = abusPermitApplicationRecommendationConditionalApprove;
            iDLBase = new dlBase(abusPermitApplicationRecommendationConditionalApprove.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationConditionalApprove ibusPermitApplicationRecommendationConditionalApprove { get; private set; }

        public void SavePermitApplicationRecommendationConditionalApprove()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }


    }
}
