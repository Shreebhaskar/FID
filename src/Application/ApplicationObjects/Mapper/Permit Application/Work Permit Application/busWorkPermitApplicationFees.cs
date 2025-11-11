using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationFees
    {
        public void GetBus(entWorkPermitApplicationFees aentWorkPermitApplicationFees)
        {
            Mapper.GetBus(aentWorkPermitApplicationFees, this.idoBase);
        }
        public entWorkPermitApplicationFees GetProto()
        {
            entWorkPermitApplicationFees lentWorkPermitApplicationFees = new entWorkPermitApplicationFees();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationFees);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationFees);
            return lentWorkPermitApplicationFees;
        }
    }
}
