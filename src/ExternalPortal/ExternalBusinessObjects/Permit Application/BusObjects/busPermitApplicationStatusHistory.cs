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
    public partial class busPermitApplicationStatusHistory : busBase
    {
        public busPermitApplicationStatusHistory()
        {
            idoBase = new cdoPermitApplicationStatusHistory();
        }


        [DataMember]
        public cdoPermitApplicationStatusHistory idoBase { get; set; }
    }
}
