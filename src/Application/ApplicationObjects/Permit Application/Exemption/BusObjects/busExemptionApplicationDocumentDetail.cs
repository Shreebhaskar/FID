using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationDocumentDetail : busBase
    {
        public busExemptionApplicationDocumentDetail()
        {
            idoBase = new cdoExemptionApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusExemptionApplicationDocumentDetailRejectionReason = new List<busExemptionApplicationDocumentDetailRejectionReason>();
        }

        [DataMember]
        public cdoExemptionApplicationDocumentDetail idoBase { get; set; }
        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busExemptionApplicationDocumentDetailRejectionReason> ilstbusExemptionApplicationDocumentDetailRejectionReason { get; set; }

    }
}
