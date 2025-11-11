using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busInvestorPermitApplicationEmployerDeclaration
    {
        public void GetBus(entInvestorPermitApplicationEmployerDeclaration aentInvestorPermitApplicationEmployerDeclaration)
        {
            Mapper.GetBus(aentInvestorPermitApplicationEmployerDeclaration, this.idoBase);
        }

        public entInvestorPermitApplicationEmployerDeclaration GetProto()
        {
            entInvestorPermitApplicationEmployerDeclaration lentInvestorPermitApplicationEmployerDeclaration = new entInvestorPermitApplicationEmployerDeclaration();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationEmployerDeclaration);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployerDeclaration);
            return lentInvestorPermitApplicationEmployerDeclaration;
        }
    }
}
