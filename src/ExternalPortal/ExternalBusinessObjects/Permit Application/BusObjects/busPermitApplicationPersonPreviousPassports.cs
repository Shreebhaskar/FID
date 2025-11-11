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
    public partial class busPermitApplicationPersonPreviousPassports : busBase
    {
        public busPermitApplicationPersonPreviousPassports()
        {
            idoBase = new cdoPermitApplicationPersonPreviousPassports();
        }


        [DataMember]
        public cdoPermitApplicationPersonPreviousPassports idoBase { get; set; }
    }
}
