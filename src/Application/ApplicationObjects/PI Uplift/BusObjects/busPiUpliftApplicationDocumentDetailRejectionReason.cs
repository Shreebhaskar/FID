using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDocumentDetailRejectionReason : busBase
    {
        public busPiUpliftApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoPiUpliftApplicationDocumentDetailRejectionReason();
        }
        [DataMember]

        public cdoPiUpliftApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
