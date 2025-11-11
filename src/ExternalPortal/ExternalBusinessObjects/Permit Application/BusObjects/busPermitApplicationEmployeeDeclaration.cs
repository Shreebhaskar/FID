using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationEmployeeDeclaration : busBase
    {
        public busPermitApplicationEmployeeDeclaration()
        {
            idoBase = new cdoPermitApplicationEmployeeDeclaration();
        }


        [DataMember]
        public cdoPermitApplicationEmployeeDeclaration idoBase { get; set; }
    }
}
