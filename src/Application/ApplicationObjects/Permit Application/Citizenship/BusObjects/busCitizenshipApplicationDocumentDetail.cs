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
    public partial class busCitizenshipApplicationDocumentDetail : busBase
    {
        public busCitizenshipApplicationDocumentDetail()
        {
            idoBase = new cdoCitizenshipApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusCitizenshipApplicationDocumentDetailRejectionReason = new List<busCitizenshipApplicationDocumentDetailRejectionReason>();
            ilstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
        }

        [DataMember]
        public cdoCitizenshipApplicationDocumentDetail idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationDocumentDetailRejectionReason> ilstbusCitizenshipApplicationDocumentDetailRejectionReason { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationDocumentDetail> ilstbusCitizenshipApplicationDocumentDetail { get; set; }
    }
}
