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
    public partial class busInvestorPermitApplicationDependentCharactorDeclarationComment : busBase
    {
        public busInvestorPermitApplicationDependentCharactorDeclarationComment()
        {
            idoBase = new cdoInvestorPermitApplicationDependentCharactorDeclarationComment();
        }

        [DataMember]
        public cdoInvestorPermitApplicationDependentCharactorDeclarationComment idoBase { get; set; }

       
    }
}
