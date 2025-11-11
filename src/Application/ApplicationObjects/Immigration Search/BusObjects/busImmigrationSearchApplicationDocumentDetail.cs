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
    public partial class busImmigrationSearchApplicationDocumentDetail : busBase
    {
        public busImmigrationSearchApplicationDocumentDetail()
        {
            idoBase = new cdoImmigrationSearchApplicationDocumentDetail();
            ientDocumentFile = new entDocumentFile();
            ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason = new List<busImmigrationSearchApplicationDocumentDetailRejectionReason>();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationDocumentDetail idoBase { get; set; }


        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }


        [DataMember]
        public List<busImmigrationSearchApplicationDocumentDetailRejectionReason> ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason { get; set; }
    }
}
