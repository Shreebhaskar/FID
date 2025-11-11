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
    public partial class busWorkPermitApplicationEmployeeDeclaration : busBase
    {
        public busWorkPermitApplicationEmployeeDeclaration()
        {
            idoBase = new cdoWorkPermitApplicationEmployeeDeclaration();
            

        }

        [DataMember]
        public cdoWorkPermitApplicationEmployeeDeclaration idoBase { get; set; }



    }
}
