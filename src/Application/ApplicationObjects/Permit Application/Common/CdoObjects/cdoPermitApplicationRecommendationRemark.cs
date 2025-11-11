using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPermitApplicationRecommendationRemark : doPermitApplicationRecommendationRemark
    {
        public cdoPermitApplicationRecommendationRemark()
        {
            remark_id = PermitApplicationConstants.PermitApplication.remark_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string remark_description { get; set; }
    }
}
