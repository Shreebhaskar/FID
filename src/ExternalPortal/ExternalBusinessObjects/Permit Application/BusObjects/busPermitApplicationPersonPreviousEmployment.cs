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
    public partial class busPermitApplicationPersonPreviousEmployment : busBase
    {
        public busPermitApplicationPersonPreviousEmployment()
        {
            idoBase = new cdoPermitApplicationPersonPreviousEmployment();
        }


        [DataMember]
        public cdoPermitApplicationPersonPreviousEmployment idoBase { get; set; }
    }
}
