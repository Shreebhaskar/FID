using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   
    public partial class busInvestorPermitApplicationFees
    {
        public void GetBus(entInvestorPermitApplicationFees aentInvestorPermitApplicationFees)
        {
            Mapper.GetBus(aentInvestorPermitApplicationFees, this.idoBase);
        }
        public entInvestorPermitApplicationFees GetProto()
        {
            entInvestorPermitApplicationFees lentInvestorPermitApplicationFees = new entInvestorPermitApplicationFees();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationFees);
            CommonMapper.SetMessages(this, lentInvestorPermitApplicationFees);
            return lentInvestorPermitApplicationFees;
        }
    }
}
