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
    public partial class busPermitApplicationPersonCurrentEmployment : busBase
    {
        public busPermitApplicationPersonCurrentEmployment()
        {
            idoBase = new cdoPermitApplicationPersonCurrentEmployment();
        }


        [DataMember]
        public cdoPermitApplicationPersonCurrentEmployment idoBase { get; set; }
    }
}
