using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busExemptionChangeRequest : busBase
    {
        public busExemptionChangeRequest()
        {
            idoBase = new cdoExemptionChangeRequest();
        }
        [DataMember]
        public cdoExemptionChangeRequest idoBase { get; set; }
    }
}
