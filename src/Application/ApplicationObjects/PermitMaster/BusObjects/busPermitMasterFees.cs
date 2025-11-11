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
    public class busPermitMasterFees : cdoPermitMasterFees
    {
        public busPermitMasterFees()
        {
            idoBase = new cdoPermitMasterFees();
            ilstbusPermitMasterFeesDetail = new List<busPermitMasterFeesDetail>();
        }

        [DataMember]
        public cdoPermitMasterFees idoBase { get; set; }

        [DataMember]
        public List<busPermitMasterFeesDetail> ilstbusPermitMasterFeesDetail { get; set; }
    }
}
