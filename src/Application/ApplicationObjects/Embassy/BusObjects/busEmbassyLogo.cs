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
    public partial class busEmbassyLogo : busBase
    {
        public busEmbassyLogo()
        {
            idoBase = new cdoEmbassyLogo();
        }


        [DataMember]
        public cdoEmbassyLogo idoBase { get; set; }
    }
}
