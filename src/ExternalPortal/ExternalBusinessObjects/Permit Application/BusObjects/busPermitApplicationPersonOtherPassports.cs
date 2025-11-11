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
    public partial class busPermitApplicationPersonOtherPassports : busBase
    {
        public busPermitApplicationPersonOtherPassports()
        {
            idoBase = new cdoPermitApplicationPersonOtherPassports();
        }


        [DataMember]
        public cdoPermitApplicationPersonOtherPassports idoBase { get; set; }
    }
}
