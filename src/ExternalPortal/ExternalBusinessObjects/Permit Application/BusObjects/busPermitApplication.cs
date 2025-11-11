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
    public partial class busPermitApplication : busBase
    {
        public busPermitApplication()
        {
            idoBase = new cdoPermitApplication();
        }


        [DataMember]
        public cdoPermitApplication idoBase { get; set; }
    }
}
