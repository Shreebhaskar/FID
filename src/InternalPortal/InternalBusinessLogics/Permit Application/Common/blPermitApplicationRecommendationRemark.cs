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
    public class blPermitApplicationRecommendationRemark : blBase
    {
        public blPermitApplicationRecommendationRemark(busPermitApplicationRecommendationRemark abusPermitApplicationRecommendationRemark) : base(abusPermitApplicationRecommendationRemark)
        {
            ibusPermitApplicationRecommendationRemark = abusPermitApplicationRecommendationRemark;
            iDLBase = new dlBase(abusPermitApplicationRecommendationRemark.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationRemark ibusPermitApplicationRecommendationRemark { get; private set; }

        internal void SaveRecommendationRemark()
        {
            try
            {
                if (ibusPermitApplicationRecommendationRemark != null && ibusPermitApplicationRecommendationRemark.idoBase != null)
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
