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
    public partial class busEmbassyRegistrationSearch : busBase
    {
        public busEmbassyRegistrationSearch()
        {
            idoBase = new cdoEmbassyRegistrationSearch();
        }


        [DataMember]
        public cdoEmbassyRegistrationSearch idoBase { get; set; }
    }
}
