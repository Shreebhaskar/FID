using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationOnholdReason
    {
        public void GetBus(entPermitApplicationRecommendationOnholdReason aentPermitApplicationRecommendationOnholdReason)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationOnholdReason, this.idoBase);
        }

        public entPermitApplicationRecommendationOnholdReason GetProto()
        {
            entPermitApplicationRecommendationOnholdReason lentPermitApplicationRecommendationOnholdReason = new entPermitApplicationRecommendationOnholdReason();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationOnholdReason);

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationOnholdReason);
            return lentPermitApplicationRecommendationOnholdReason;
        }
    }
}
