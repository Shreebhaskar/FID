using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationEmployeeDeclarationSummary : blBase
    {
        public busInvestorPermitApplicationEmployeeDeclarationSummary ibusInvestorPermitApplicationEmployeeDeclarationSummary { get; set; }
        public blInvestorPermitApplicationEmployeeDeclarationSummary(busInvestorPermitApplicationEmployeeDeclarationSummary abusInvestorPermitApplicationEmployeeDeclarationSummary) : base(abusInvestorPermitApplicationEmployeeDeclarationSummary)
        {
            ibusInvestorPermitApplicationEmployeeDeclarationSummary = abusInvestorPermitApplicationEmployeeDeclarationSummary;
            iDLBase = new dlBase(ibusInvestorPermitApplicationEmployeeDeclarationSummary.idoBase);
        }
    }
}
