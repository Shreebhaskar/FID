using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerRegistrationContacts : busBase
    {
        public busEmployerRegistrationContacts()
        {
            idoBase = new cdoEmployerRegistrationContacts();
        }


        [DataMember]
        public cdoEmployerRegistrationContacts idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }
    }
}
