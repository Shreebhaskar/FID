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
    public partial class busPermitApplicationEmployerDetail : busBase
    {
        public busPermitApplicationEmployerDetail()
        {
            idoBase = new cdoPermitApplicationEmployerDetail();
        }


        [DataMember]
        public cdoPermitApplicationEmployerDetail idoBase { get; set; }
    }
}
