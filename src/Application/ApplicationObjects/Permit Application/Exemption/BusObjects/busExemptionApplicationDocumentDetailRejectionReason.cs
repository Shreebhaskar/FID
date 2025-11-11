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
    public partial class busExemptionApplicationDocumentDetailRejectionReason : busBase
    {
        public busExemptionApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoExemptionApplicationDocumentDetailRejectionReason();
        }
        [DataMember]
        public cdoExemptionApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
