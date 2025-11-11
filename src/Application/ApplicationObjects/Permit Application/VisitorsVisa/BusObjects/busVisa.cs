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
    public partial class busVisa : busBase
    {
        public busVisa()
        {
            idoBase = new cdoVisa();
            ibusVisaChangeRequest = new busVisaChangeRequest();
            ilstbusVisaChangeRequest = new List<busVisaChangeRequest>();
        }

        [DataMember]
        public cdoVisa idoBase { get; set; }

        [DataMember]
        public busVisaChangeRequest ibusVisaChangeRequest { get; set; }
        [DataMember]
        public List<busVisaChangeRequest> ilstbusVisaChangeRequest { get; set; }
    }
}
