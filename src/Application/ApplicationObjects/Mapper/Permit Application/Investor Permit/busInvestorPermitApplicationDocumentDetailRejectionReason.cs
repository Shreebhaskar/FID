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
    public partial class busInvestorPermitApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entInvestorPermitApplicationDocumentDetailRejectionReason aentInvestorPermitApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentInvestorPermitApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entInvestorPermitApplicationDocumentDetailRejectionReason GetProto()
        {
            entInvestorPermitApplicationDocumentDetailRejectionReason lentInvestorPermitApplicationDocumentDetailRejectionReason = new entInvestorPermitApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationDocumentDetailRejectionReason);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationDocumentDetailRejectionReason);
            return lentInvestorPermitApplicationDocumentDetailRejectionReason;
        }
    }
}
