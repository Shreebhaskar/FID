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
    public partial class busInvestorPermitApplicationDocumentDetailRejectionReason : busBase
    {
        public busInvestorPermitApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoInvestorPermitApplicationDocumentDetailRejectionReason();
        }

        [DataMember]
        public cdoInvestorPermitApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
