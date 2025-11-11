using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationEmployerDeclarationSummary
    {

        public void GetBus(entInvestorPermitApplicationEmployerDeclarationSummary aentInvestorPermitApplicationEmployerDeclarationSummary)
        {
            Mapper.GetBus(aentInvestorPermitApplicationEmployerDeclarationSummary, this.idoBase);
        }

        public entInvestorPermitApplicationEmployerDeclarationSummary GetProto()
        {
            entInvestorPermitApplicationEmployerDeclarationSummary lentInvestorPermitApplicationEmployerDeclarationSummary = new entInvestorPermitApplicationEmployerDeclarationSummary();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationEmployerDeclarationSummary);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployerDeclarationSummary);
            return lentInvestorPermitApplicationEmployerDeclarationSummary;
        }
    }
}
