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
    public class blWorkPermitApplicationEmployerDeclarationSummary : blBase
    {
        public blWorkPermitApplicationEmployerDeclarationSummary(busWorkPermitApplicationEmployerDeclarationSummary abusWorkPermitApplicationEmployerDeclarationSummary) : base(abusWorkPermitApplicationEmployerDeclarationSummary)
        {
            ibusWorkPermitApplicationEmployerDeclarationSummary = abusWorkPermitApplicationEmployerDeclarationSummary;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployerDeclarationSummary.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployerDeclarationSummary ibusWorkPermitApplicationEmployerDeclarationSummary { get; private set; }
    }
}
