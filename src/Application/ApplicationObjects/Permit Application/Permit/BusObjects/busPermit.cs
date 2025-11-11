using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPermit : busBase
    {
        public busPermit()
        {
            idoBase = new cdoPermit();

            ibusPermitChangeRequest = new busPermitChangeRequest();
            ilstbusPermitChangeRequests = new List<busPermitChangeRequest>();
        }

        [DataMember]
        public cdoPermit idoBase { get; set; }

        [DataMember]
        public busPermitChangeRequest ibusPermitChangeRequest { get; set; }
        [DataMember]
        public List<busPermitChangeRequest> ilstbusPermitChangeRequests { get; set; }


    }
}
