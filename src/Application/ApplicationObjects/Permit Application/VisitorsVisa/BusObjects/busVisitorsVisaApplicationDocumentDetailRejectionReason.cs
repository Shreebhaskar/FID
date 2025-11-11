using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationDocumentDetailRejectionReason
    {
        public busVisitorsVisaApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoVisitorsVisaApplicationDocumentDetailRejectionReason();

        }

        [DataMember]
        public cdoVisitorsVisaApplicationDocumentDetailRejectionReason idoBase { get; set; }

    
    }
}
