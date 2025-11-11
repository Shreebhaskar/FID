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
    public partial class busPermitApplicationRecommendationRemark : busBase
    {
        public busPermitApplicationRecommendationRemark()
        {
            idoBase = new cdoPermitApplicationRecommendationRemark();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationRemark idoBase { get; set; }
    }
} 
