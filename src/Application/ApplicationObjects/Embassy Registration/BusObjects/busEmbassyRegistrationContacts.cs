using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmbassyRegistrationContacts : busBase
    {
        public busEmbassyRegistrationContacts()
        {
            idoBase = new cdoEmbassyRegistrationContacts();
        }


        [DataMember]
        public cdoEmbassyRegistrationContacts idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }
    }
}
