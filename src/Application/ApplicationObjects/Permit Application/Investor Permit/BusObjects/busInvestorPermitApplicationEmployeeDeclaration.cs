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
    public partial class busInvestorPermitApplicationEmployeeDeclaration : busBase
    {
        public busInvestorPermitApplicationEmployeeDeclaration()
        {
            idoBase = new cdoInvestorPermitApplicationEmployeeDeclaration();
            

        }

        [DataMember]
        public cdoInvestorPermitApplicationEmployeeDeclaration idoBase { get; set; }



    }
}
