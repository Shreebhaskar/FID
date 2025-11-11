using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationCharacterDeclaration : busBase
    {
        public busInvestorPermitApplicationCharacterDeclaration()
        {
            idoBase = new cdoInvestorPermitApplicationCharacterDeclaration();

        }

        [DataMember]
        public cdoInvestorPermitApplicationCharacterDeclaration idoBase { get; set; }

    }
}
