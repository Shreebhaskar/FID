using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationEmployeeDeclarationSummary : busBase
    {
        public busInvestorPermitApplicationEmployeeDeclarationSummary()
        {
            idoBase = new cdoInvestorPermitApplicationEmployeeDeclarationSummary();
            ilstbusInvestorPermitApplicationEmployeeDeclaration = new List<busInvestorPermitApplicationEmployeeDeclaration>();
        }

        [DataMember]
        public cdoInvestorPermitApplicationEmployeeDeclarationSummary idoBase { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationEmployeeDeclaration> ilstbusInvestorPermitApplicationEmployeeDeclaration { get; set; }

    }
}
