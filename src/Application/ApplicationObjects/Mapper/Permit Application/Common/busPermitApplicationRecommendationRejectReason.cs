using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationRejectReason
    {
        public void GetBus(entPermitApplicationRecommendationRejectReason aentPermitApplicationRecommendationRejectReason)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationRejectReason, this.idoBase);
        }

        public entPermitApplicationRecommendationRejectReason GetProto()
        {
            entPermitApplicationRecommendationRejectReason lentPermitApplicationRecommendationRejectReason = new entPermitApplicationRecommendationRejectReason();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationRejectReason);


            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationRejectReason);
            return lentPermitApplicationRecommendationRejectReason;
        }
    }
} 
