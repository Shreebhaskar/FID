using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entCitizenshipApplicationDocumentDetailRejectionReason aentCitizenshipApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentCitizenshipApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entCitizenshipApplicationDocumentDetailRejectionReason GetProto()
        {
            entCitizenshipApplicationDocumentDetailRejectionReason lentCitizenshipApplicationDocumentDetailRejectionReason = new entCitizenshipApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationDocumentDetailRejectionReason);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationDocumentDetailRejectionReason);

            return lentCitizenshipApplicationDocumentDetailRejectionReason;
        }
    }
}
