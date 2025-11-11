using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entExemptionApplicationDocumentDetailRejectionReason aentExemptionApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentExemptionApplicationDocumentDetailRejectionReason, this.idoBase);
        }
        public entExemptionApplicationDocumentDetailRejectionReason GetProto()
        {
            entExemptionApplicationDocumentDetailRejectionReason lentExemptionApplicationDocumentDetailRejectionReason = new entExemptionApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationDocumentDetailRejectionReason);
            CommonMapper.SetMessages(this, lentExemptionApplicationDocumentDetailRejectionReason);
            return lentExemptionApplicationDocumentDetailRejectionReason;
        }
    }
}
