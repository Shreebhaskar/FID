using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPolicePortalUrgentRequest : busBase
    {
        public busPolicePortalUrgentRequest()
        {
            idoBase = new cdoPolicePortalUrgentRequest();
        }

        [DataMember]
        public cdoPolicePortalUrgentRequest idoBase { get; set; }
    }
}
