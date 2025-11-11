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
    public class blWorkPermitApplicationEmployeeDeclarationSummary : blBase
    {
        public blWorkPermitApplicationEmployeeDeclarationSummary(busWorkPermitApplicationEmployeeDeclarationSummary abusWorkPermitApplicationEmployeeDeclarationSummary) : base(abusWorkPermitApplicationEmployeeDeclarationSummary)
        {
            ibusWorkPermitApplicationEmployeeDeclarationSummary = abusWorkPermitApplicationEmployeeDeclarationSummary;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployeeDeclarationSummary.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployeeDeclarationSummary ibusWorkPermitApplicationEmployeeDeclarationSummary { get; private set; }
    }
}
