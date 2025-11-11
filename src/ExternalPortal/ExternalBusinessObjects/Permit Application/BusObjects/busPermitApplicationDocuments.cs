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
    public partial class busPermitApplicationDocuments : busBase
    {
        public busPermitApplicationDocuments()
        {
            idoBase = new cdoPermitApplicationDocuments();
        }


        [DataMember]
        public cdoPermitApplicationDocuments idoBase { get; set; }
    }
}
