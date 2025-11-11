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
    public partial class busPermitApplicationEmailHistory : busBase
    {
        public busPermitApplicationEmailHistory()
        {
            idoBase = new cdoPermitApplicationEmailHistory();
        }


        [DataMember]
        public cdoPermitApplicationEmailHistory idoBase { get; set; }
    }
}
