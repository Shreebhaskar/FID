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
    public partial class busPermitApplicationPersonDependentsDetail : busBase
    {
        public busPermitApplicationPersonDependentsDetail()
        {
            idoBase = new cdoPermitApplicationPersonDependentsDetail();
        }


        [DataMember]
        public cdoPermitApplicationPersonDependentsDetail idoBase { get; set; }
    }
}
