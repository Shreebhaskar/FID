using Galaxy.Common;
using PaymentEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busReceipt
    {
        public void GetBus(entReceipt request)
        {
            Mapper.GetBus(request, this.idoBase);
            if(request.IentDDL != null)
            {
                this.ientDDL = request.IentDDL;
            }
        }
        public entReceipt GetProto()
        {
            entReceipt lentReceipt = new entReceipt();
            Mapper.GetProto(this.idoBase, lentReceipt);
            if(this.ientDDL != null)
            {
                lentReceipt.IentDDL = this.ientDDL;
            }
            CommonMapper.SetMessages(this,lentReceipt);
            return lentReceipt;
        }
    }
}
