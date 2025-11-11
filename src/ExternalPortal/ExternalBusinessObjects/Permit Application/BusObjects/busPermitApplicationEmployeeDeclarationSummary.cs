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
    public partial class busPermitApplicationEmployeeDeclarationSummary : busBase
    {
        public busPermitApplicationEmployeeDeclarationSummary()
        {
            idoBase = new cdoPermitApplicationEmployeeDeclarationSummary();
        }


        [DataMember]
        public cdoPermitApplicationEmployeeDeclarationSummary idoBase { get; set; }
    }
}
