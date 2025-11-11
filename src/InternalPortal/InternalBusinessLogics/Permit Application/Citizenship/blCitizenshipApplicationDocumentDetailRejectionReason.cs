using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationDocumentDetailRejectionReason : blBase
    {
        public blCitizenshipApplicationDocumentDetailRejectionReason(busCitizenshipApplicationDocumentDetailRejectionReason abusCitizenshipApplicationDocumentDetailRejectionReason) : base(abusCitizenshipApplicationDocumentDetailRejectionReason)
        {
            ibusCitizenshipApplicationDocumentDetailRejectionReason = abusCitizenshipApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusCitizenshipApplicationDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDocumentDetailRejectionReason ibusCitizenshipApplicationDocumentDetailRejectionReason { get; private set; }
    }
}
