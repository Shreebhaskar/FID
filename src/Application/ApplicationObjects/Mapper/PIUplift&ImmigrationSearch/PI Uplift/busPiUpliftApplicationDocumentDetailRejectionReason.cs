using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entPiUpliftApplicationDocumentDetailRejectionReason aentPiUpliftApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentPiUpliftApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entPiUpliftApplicationDocumentDetailRejectionReason GetProto()
        {
            entPiUpliftApplicationDocumentDetailRejectionReason lentPiUpliftApplicationDocumentDetailRejectionReason = new entPiUpliftApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationDocumentDetailRejectionReason);
            CommonMapper.SetMessages(this, lentPiUpliftApplicationDocumentDetailRejectionReason);

            return lentPiUpliftApplicationDocumentDetailRejectionReason;
        }
    }
}
