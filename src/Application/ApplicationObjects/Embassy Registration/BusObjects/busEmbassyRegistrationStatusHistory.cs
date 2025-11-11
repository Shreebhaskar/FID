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
    public partial class busEmbassyRegistrationStatusHistory : busBase
    {
        public busEmbassyRegistrationStatusHistory()
        {
            idoBase = new cdoEmbassyRegistrationStatusHistory();
        }


        [DataMember]
        public cdoEmbassyRegistrationStatusHistory idoBase { get; set; }
    }
}
