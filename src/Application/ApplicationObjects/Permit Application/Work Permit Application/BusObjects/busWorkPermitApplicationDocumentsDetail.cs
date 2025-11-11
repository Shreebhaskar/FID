using Galaxy.BaseObjects;
using Master.Entity;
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
    public partial class busWorkPermitApplicationDocumentsDetail : busBase
    {
        public busWorkPermitApplicationDocumentsDetail()
        {
            idoBase = new cdoWorkPermitApplicationDocumentsDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusWorkPermitApplicationDocumentDetailRejectionReason = new List<busWorkPermitApplicationDocumentDetailRejectionReason>();
       
        }

        [DataMember]
        public cdoWorkPermitApplicationDocumentsDetail idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationDocumentDetailRejectionReason> ilstbusWorkPermitApplicationDocumentDetailRejectionReason { get; set; }



    }
}
