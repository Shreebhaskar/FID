using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{ 
    public partial class busInvestorPermitApplicationEmployeeDeclaration
    {
        public void GetBus(entInvestorPermitApplicationEmployeeDeclaration aentInvestorPermitApplicationEmployeeDeclaration)
        {
            Mapper.GetBus(aentInvestorPermitApplicationEmployeeDeclaration, this.idoBase);
        }

        public entInvestorPermitApplicationEmployeeDeclaration GetProto()
        {
            entInvestorPermitApplicationEmployeeDeclaration lentInvestorPermitApplicationEmployeeDeclaration = new entInvestorPermitApplicationEmployeeDeclaration();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationEmployeeDeclaration);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployeeDeclaration);
            return lentInvestorPermitApplicationEmployeeDeclaration;
        }
    }
}
