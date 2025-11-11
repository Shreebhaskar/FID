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
    public partial class busWorkPermitApplicationEmployeeDeclarationSummary : busBase
    {
        public busWorkPermitApplicationEmployeeDeclarationSummary()
        {
            idoBase = new cdoWorkPermitApplicationEmployeeDeclarationSummary();
            ilstbusWorkPermitApplicationEmployeeDeclaration= new List<busWorkPermitApplicationEmployeeDeclaration> (); 
        }

        [DataMember]
        public cdoWorkPermitApplicationEmployeeDeclarationSummary idoBase { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationEmployeeDeclaration> ilstbusWorkPermitApplicationEmployeeDeclaration { get; set; }



    }
}
