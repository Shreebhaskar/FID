using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
  
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemption : busBase
    {
        public busExemption()
        {
            idoBase = new cdoExemption();

            ibusExemptionChangeRequest = new busExemptionChangeRequest();
            ilstbusExemptionChangeRequests = new List<busExemptionChangeRequest>();

        }

        [DataMember]
        public cdoExemption idoBase { get; set; }

        [DataMember]
        public busExemptionChangeRequest ibusExemptionChangeRequest { get; set; }
        [DataMember]
        public List<busExemptionChangeRequest> ilstbusExemptionChangeRequests { get; set; }


    }
}
