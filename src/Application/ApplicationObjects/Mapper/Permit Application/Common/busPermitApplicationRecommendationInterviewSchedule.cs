using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationInterviewSchedule
    {
        public void GetBus(entPermitApplicationRecommendationInterviewSchedule aentPermitApplicationRecommendationInterviewSchedule)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationInterviewSchedule, this.idoBase);
        }

        public entPermitApplicationRecommendationInterviewSchedule GetProto()
        {
            entPermitApplicationRecommendationInterviewSchedule lentPermitApplicationRecommendationInterviewSchedule = new entPermitApplicationRecommendationInterviewSchedule();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationInterviewSchedule);

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationInterviewSchedule);
            return lentPermitApplicationRecommendationInterviewSchedule;
        }
    }
}
