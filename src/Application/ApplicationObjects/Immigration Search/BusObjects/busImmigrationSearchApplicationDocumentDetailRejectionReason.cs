using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationDocumentDetailRejectionReason : busBase
    {
        public busImmigrationSearchApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoImmigrationSearchApplicationDocumentDetailRejectionReason();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
