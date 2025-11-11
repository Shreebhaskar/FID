using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDocumentDetailRejectionReason : busBase
    {
        public busCitizenshipApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoCitizenshipApplicationDocumentDetailRejectionReason();
        }

        [DataMember]

        public cdoCitizenshipApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
