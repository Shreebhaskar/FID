using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationDeclaration : busBase
    {
        public busInvestorPermitApplicationDeclaration()
        {
            idoBase = new cdoInvestorPermitApplicationDeclaration();


        }

        [DataMember]
        public cdoInvestorPermitApplicationDeclaration idoBase { get; set; }
    }
}
