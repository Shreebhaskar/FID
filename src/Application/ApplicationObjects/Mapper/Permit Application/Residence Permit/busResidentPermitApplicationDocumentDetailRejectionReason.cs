using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entResidentPermitApplicationDocumentDetailRejectionReason aentResidentPermitApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentResidentPermitApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entResidentPermitApplicationDocumentDetailRejectionReason GetProto()
        {
            entResidentPermitApplicationDocumentDetailRejectionReason lentResidentPermitApplicationDocumentDetailRejectionReason = new entResidentPermitApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationDocumentDetailRejectionReason);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationDocumentDetailRejectionReason);
            return lentResidentPermitApplicationDocumentDetailRejectionReason;
        }
    }
}
