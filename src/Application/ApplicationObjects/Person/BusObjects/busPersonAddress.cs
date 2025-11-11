using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class busPersonAddress : busBase
    {

        public busPersonAddress()
        {
            idoBase = new cdoPersonAddress();
        }

        [DataMember]
        public cdoPersonAddress idoBase { get; set; }

    }
}
