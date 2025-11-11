using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationAssistingPersonDeclaration : busBase
    {
        public busInvestorPermitApplicationAssistingPersonDeclaration()
        {
            idoBase = new cdoInvestorPermitApplicationAssistingPersonDeclaration();

        }

        [DataMember]
        public cdoInvestorPermitApplicationAssistingPersonDeclaration idoBase { get; set; }
    }
}
