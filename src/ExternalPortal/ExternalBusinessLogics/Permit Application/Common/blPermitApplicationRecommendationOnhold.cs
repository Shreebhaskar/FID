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
    public class blPermitApplicationRecommendationOnhold : blBase
    {
        public blPermitApplicationRecommendationOnhold(busPermitApplicationRecommendationOnhold abusPermitApplicationRecommendationOnhold) : base(abusPermitApplicationRecommendationOnhold)
        {
            ibusPermitApplicationRecommendationOnhold = abusPermitApplicationRecommendationOnhold;
            iDLBase = new dlBase(abusPermitApplicationRecommendationOnhold.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationOnhold ibusPermitApplicationRecommendationOnhold { get; private set; }

        public void SavePermitApplicationRecommendationOnhold()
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
