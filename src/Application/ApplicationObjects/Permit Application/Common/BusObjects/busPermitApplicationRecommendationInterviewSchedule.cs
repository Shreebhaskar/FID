using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationRecommendationInterviewSchedule : busBase
    {
        public busPermitApplicationRecommendationInterviewSchedule()
        {
            idoBase = new cdoPermitApplicationRecommendationInterviewSchedule();

        }

        [DataMember]
        public cdoPermitApplicationRecommendationInterviewSchedule idoBase { get; set; }
    }
}
