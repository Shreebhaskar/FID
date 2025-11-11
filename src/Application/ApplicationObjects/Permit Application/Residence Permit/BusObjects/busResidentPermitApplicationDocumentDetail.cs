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

    public partial class busResidentPermitApplicationDocumentDetail : busBase
    {
        public busResidentPermitApplicationDocumentDetail()
        {
            idoBase = new cdoResidentPermitApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusResidentPermitApplicationDocumentDetailRejectionReason = new List<busResidentPermitApplicationDocumentDetailRejectionReason>();
            ilstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();

        }

        [DataMember]
        public cdoResidentPermitApplicationDocumentDetail idoBase { get; set; }
        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDocumentDetailRejectionReason> ilstbusResidentPermitApplicationDocumentDetailRejectionReason { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDocumentDetail> ilstbusResidentPermitApplicationDocumentDetail { get; set; }
    }
}
