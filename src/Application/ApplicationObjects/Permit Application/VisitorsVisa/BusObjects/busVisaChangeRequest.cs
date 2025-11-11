using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busVisaChangeRequest : busBase
    {
        public busVisaChangeRequest()
        {
            idoBase = new cdoVisaChangeRequest();
            ilstbusPermitApplicationRecommendationRemark = new List<busPermitApplicationRecommendationRemark>();
        }
        [DataMember]
        public cdoVisaChangeRequest idoBase { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationRemark> ilstbusPermitApplicationRecommendationRemark { get; set; }

    }
}
