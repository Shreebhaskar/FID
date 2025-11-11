using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitChangeRequest : busBase
    {
        public busPermitChangeRequest()
        {
            idoBase = new cdoPermitChangeRequest();
            ilstbusPermitApplicationRecommendationRemark = new List<busPermitApplicationRecommendationRemark>();
        }
        [DataMember]
        public cdoPermitChangeRequest idoBase { get; set; }

        [DataMember]

        public List<busPermitApplicationRecommendationRemark> ilstbusPermitApplicationRecommendationRemark { get; set; }
    }
}
