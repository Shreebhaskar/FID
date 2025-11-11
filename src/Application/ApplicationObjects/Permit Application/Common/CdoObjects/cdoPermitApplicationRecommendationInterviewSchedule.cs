using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPermitApplicationRecommendationInterviewSchedule : doPermitApplicationRecommendationInterviewSchedule
    {
        public cdoPermitApplicationRecommendationInterviewSchedule()
        {
            is_responded = MasterConstants.NoConst;
            interview_slot_id = 4082;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string interview_slot_description { get; set; }
    }
}
