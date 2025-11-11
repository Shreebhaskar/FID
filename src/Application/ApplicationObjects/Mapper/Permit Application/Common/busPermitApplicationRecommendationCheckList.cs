using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationCheckList
    {
        public void GetBus(entPermitApplicationRecommendationCheckList aentPermitApplicationRecommendationCheckList)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationCheckList, this.idoBase);
        }

        public entPermitApplicationRecommendationCheckList GetProto()
        {
            entPermitApplicationRecommendationCheckList lentPermitApplicationRecommendationCheckList = new entPermitApplicationRecommendationCheckList();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationCheckList);

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCheckList);
            return lentPermitApplicationRecommendationCheckList;
        }
    }
}
