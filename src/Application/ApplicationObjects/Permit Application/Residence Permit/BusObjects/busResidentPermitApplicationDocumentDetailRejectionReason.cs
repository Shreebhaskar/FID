using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationDocumentDetailRejectionReason : busBase
    {
        public busResidentPermitApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoResidentPermitApplicationDocumentDetailRejectionReason();

        }

        [DataMember]
        public cdoResidentPermitApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
