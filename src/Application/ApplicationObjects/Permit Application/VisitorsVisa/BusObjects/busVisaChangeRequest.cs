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
        }
        [DataMember]
        public cdoVisaChangeRequest idoBase { get; set; }

    }
}
