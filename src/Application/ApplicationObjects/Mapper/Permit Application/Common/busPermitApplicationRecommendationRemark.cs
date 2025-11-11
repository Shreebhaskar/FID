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
    public partial class busPermitApplicationRecommendationRemark
    {
        public void GetBus(entPermitApplicationRecommendationRemark aentPermitApplicationRecommendationRemark)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationRemark, this.idoBase);
        }

        public entPermitApplicationRecommendationRemark GetProto()
        {
            entPermitApplicationRecommendationRemark lentPermitApplicationRecommendationRemark = new entPermitApplicationRecommendationRemark();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationRemark);


            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationRemark);
            return lentPermitApplicationRecommendationRemark;
        }
    }
} 
