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
    public partial class busWorkPermitApplicationEmployerDeclarationSummary : busBase
    {
        public busWorkPermitApplicationEmployerDeclarationSummary()
        {
            idoBase = new cdoWorkPermitApplicationEmployerDeclarationSummary();
            ilstbusWorkPermitApplicationEmployerDeclaration= new List<busWorkPermitApplicationEmployerDeclaration> ();

        }

        [DataMember]
        public cdoWorkPermitApplicationEmployerDeclarationSummary idoBase { get; set; }
        [DataMember] 
        public List<busWorkPermitApplicationEmployerDeclaration> ilstbusWorkPermitApplicationEmployerDeclaration { get; set; }  



    }
}
