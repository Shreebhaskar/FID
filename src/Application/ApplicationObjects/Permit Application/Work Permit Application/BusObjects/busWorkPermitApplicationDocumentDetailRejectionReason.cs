using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busWorkPermitApplicationDocumentDetailRejectionReason : busBase
    {
        public busWorkPermitApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoWorkPermitApplicationDocumentDetailRejectionReason();
        }

        [DataMember]
        public cdoWorkPermitApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
