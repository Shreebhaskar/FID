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
    public partial class busVisitorsVisaApplicationDocumentDetail : busBase
    {
        public busVisitorsVisaApplicationDocumentDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons = new List<busVisitorsVisaApplicationDocumentDetailRejectionReason>();

        }
        [DataMember]
        public cdoVisitorsVisaApplicationDocumentDetail idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocumentDetailRejectionReason> ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocumentDetail> ilstbusVisitorsVisaApplicationDocumentDetail { get; set; }
        

    }
}
