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
    public partial class busAddress : busBase
    {
        public busAddress()
        {
            idoBase = new cdoAddress();
        }


        [DataMember]
        public cdoAddress idoBase { get; set; }
    }
}
