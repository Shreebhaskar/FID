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
    public partial class busPiUpliftApplicationDocumentDetail : busBase
    {
        public busPiUpliftApplicationDocumentDetail()
        {
            idoBase = new cdoPiUpliftApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusPiUpliftApplicationDocumentDetailRejectionReason = new List<busPiUpliftApplicationDocumentDetailRejectionReason>();
        }
        [DataMember]

        public cdoPiUpliftApplicationDocumentDetail idoBase { get; set; }


        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }


        [DataMember]
        public List<busPiUpliftApplicationDocumentDetailRejectionReason> ilstbusPiUpliftApplicationDocumentDetailRejectionReason { get; set; }
    }
}
