using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationEmployeeDeclarationSummary
    {
        public void GetBus(entInvestorPermitApplicationEmployeeDeclarationSummary aentInvestorPermitApplicationEmployeeDeclarationSummary)
        {
            Mapper.GetBus(aentInvestorPermitApplicationEmployeeDeclarationSummary, this.idoBase);

            if (aentInvestorPermitApplicationEmployeeDeclarationSummary.PlstentInvestorPermitApplicationEmployeeDeclaration != null && aentInvestorPermitApplicationEmployeeDeclarationSummary.PlstentInvestorPermitApplicationEmployeeDeclaration.Count > 0)
            {
                foreach (var declaration in aentInvestorPermitApplicationEmployeeDeclarationSummary.PlstentInvestorPermitApplicationEmployeeDeclaration)
                {
                    busInvestorPermitApplicationEmployeeDeclaration lbusInvestorPermitApplicationEmployeeDeclaration = new busInvestorPermitApplicationEmployeeDeclaration();
                    lbusInvestorPermitApplicationEmployeeDeclaration.GetBus(declaration);
                    this.ilstbusInvestorPermitApplicationEmployeeDeclaration.Add(lbusInvestorPermitApplicationEmployeeDeclaration);
                }
            }
        }

        public entInvestorPermitApplicationEmployeeDeclarationSummary GetProto()
        {
            entInvestorPermitApplicationEmployeeDeclarationSummary lentInvestorPermitApplicationEmployeeDeclarationSummary = new entInvestorPermitApplicationEmployeeDeclarationSummary();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationEmployeeDeclarationSummary);

            if (this.ilstbusInvestorPermitApplicationEmployeeDeclaration != null && this.ilstbusInvestorPermitApplicationEmployeeDeclaration.Count > 0)
            {
                foreach (busInvestorPermitApplicationEmployeeDeclaration obj in this.ilstbusInvestorPermitApplicationEmployeeDeclaration)
                {
                    lentInvestorPermitApplicationEmployeeDeclarationSummary.PlstentInvestorPermitApplicationEmployeeDeclaration.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationEmployeeDeclarationSummary);
            return lentInvestorPermitApplicationEmployeeDeclarationSummary;
        }
    }
}
