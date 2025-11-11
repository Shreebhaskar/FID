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
    public partial class busStudyPermitApplicationDocumentsDetail : busBase
    {
        public busStudyPermitApplicationDocumentsDetail()
        {
            idoBase = new cdoStudyPermitApplicationDocumentsDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusStudyPermitApplicationDocumentDetailRejectionReason = new List<busStudyPermitApplicationDocumentDetailRejectionReason>();
            ilstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();

        }

        [DataMember]
        public cdoStudyPermitApplicationDocumentsDetail idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDocumentDetailRejectionReason> ilstbusStudyPermitApplicationDocumentDetailRejectionReason { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDocumentsDetail> ilstbusStudyPermitApplicationDocumentsDetail { get; set; }



    }
}
