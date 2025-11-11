using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationInterviewSchedule : blBase
    {
        public blPermitApplicationRecommendationInterviewSchedule(busPermitApplicationRecommendationInterviewSchedule abusPermitApplicationRecommendationInterviewSchedule) : base(abusPermitApplicationRecommendationInterviewSchedule)
        {
            ibusPermitApplicationRecommendationInterviewSchedule = abusPermitApplicationRecommendationInterviewSchedule;
            iDLBase = new dlBase(abusPermitApplicationRecommendationInterviewSchedule.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationInterviewSchedule ibusPermitApplicationRecommendationInterviewSchedule { get; private set; }

        internal void SaveRecommendationInterviewSchedule()
        {
            try
            {
                if (ibusPermitApplicationRecommendationInterviewSchedule != null && ibusPermitApplicationRecommendationInterviewSchedule.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
