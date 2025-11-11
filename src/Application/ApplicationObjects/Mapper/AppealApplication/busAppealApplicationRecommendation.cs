using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busAppealApplicationRecommendation
    {
        public void GetBus(entAppealApplicationRecommendation aentAppealApplicationRecommendation)
        {
            Mapper.GetBus(aentAppealApplicationRecommendation, this.idoBase);
        }

        public entAppealApplicationRecommendation GetProto()
        {
            entAppealApplicationRecommendation lentAppealApplicationRecommendation = new entAppealApplicationRecommendation();
            Mapper.GetProto(this.idoBase, lentAppealApplicationRecommendation);

            CommonMapper.SetMessages(this, lentAppealApplicationRecommendation);
            return lentAppealApplicationRecommendation;
        }
    }
}
