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
    public partial class busInvestorPermitApplicationDocumentsDetail : busBase
    {
        public busInvestorPermitApplicationDocumentsDetail()
        {
            idoBase = new cdoInvestorPermitApplicationDocumentsDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusInvestorPermitApplicationDocumentDetailRejectionReason = new List<busInvestorPermitApplicationDocumentDetailRejectionReason>();
        }

        [DataMember]
        public cdoInvestorPermitApplicationDocumentsDetail idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDocumentDetailRejectionReason> ilstbusInvestorPermitApplicationDocumentDetailRejectionReason { get; set; }



    }
}
