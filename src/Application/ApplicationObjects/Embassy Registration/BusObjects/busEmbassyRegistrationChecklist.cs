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
    public partial class busEmbassyRegistrationChecklist : busBase
    {
        public busEmbassyRegistrationChecklist()
        {
            idoBase = new cdoEmbassyRegistrationChecklist();
        }


        [DataMember]
        public cdoEmbassyRegistrationChecklist idoBase { get; set; }
    }
}
