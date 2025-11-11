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
    public partial class busEmployerRegistrationChecklist : busBase
    {
        public busEmployerRegistrationChecklist()
        {
            idoBase = new cdoEmployerRegistrationChecklist();
        }


        [DataMember]
        public cdoEmployerRegistrationChecklist idoBase { get; set; }
    }
}
