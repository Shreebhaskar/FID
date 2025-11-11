using Galaxy.BaseObjects;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busInvestorPermitApplicationEmployerDeclarationSummary : busBase
    {
        public busInvestorPermitApplicationEmployerDeclarationSummary()
        {
            idoBase = new cdoInvestorPermitApplicationEmployerDeclarationSummary();
            ilstbusInvestorPermitApplicationEmployerDeclaration = new List<busInvestorPermitApplicationEmployerDeclaration>();

        }

        [DataMember]
        public cdoInvestorPermitApplicationEmployerDeclarationSummary idoBase { get; set; }
        [DataMember]
        public List<busInvestorPermitApplicationEmployerDeclaration> ilstbusInvestorPermitApplicationEmployerDeclaration { get; set; }



    }
}
