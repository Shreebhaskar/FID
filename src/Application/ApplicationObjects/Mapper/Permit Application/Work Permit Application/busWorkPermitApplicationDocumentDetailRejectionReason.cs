using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busWorkPermitApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entWorkPermitApplicationDocumentDetailRejectionReason aentWorkPermitApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentWorkPermitApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entWorkPermitApplicationDocumentDetailRejectionReason GetProto()
        {
            entWorkPermitApplicationDocumentDetailRejectionReason lentWorkPermitApplicationDocumentDetailRejectionReason = new entWorkPermitApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDocumentDetailRejectionReason);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationDocumentDetailRejectionReason);
            return lentWorkPermitApplicationDocumentDetailRejectionReason;
        }
    }
}
