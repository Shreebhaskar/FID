using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInvestorPermitApplicationEmployeeDeclaration : blBase
    {
        public blInvestorPermitApplicationEmployeeDeclaration(busInvestorPermitApplicationEmployeeDeclaration abusInvestorPermitApplicationEmployeeDeclaration) : base(abusInvestorPermitApplicationEmployeeDeclaration)
        {
            ibusInvestorPermitApplicationEmployeeDeclaration = abusInvestorPermitApplicationEmployeeDeclaration;
            iDLBase = new dlBase(abusInvestorPermitApplicationEmployeeDeclaration.idoBase);
        }

        [DataMember]
        public busInvestorPermitApplicationEmployeeDeclaration ibusInvestorPermitApplicationEmployeeDeclaration { get; private set; }
    }
}
