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
    public partial class busPermitApplicationEmployeeContractDetail : busBase
    {
        public busPermitApplicationEmployeeContractDetail()
        {
            idoBase = new cdoPermitApplicationEmployeeContractDetail();
        }


        [DataMember]
        public cdoPermitApplicationEmployeeContractDetail idoBase { get; set; }
    }
}
