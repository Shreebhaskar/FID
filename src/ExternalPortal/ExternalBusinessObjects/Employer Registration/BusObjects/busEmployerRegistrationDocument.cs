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
    public partial class busEmployerRegistrationDocument : busBase
    {
        public busEmployerRegistrationDocument()
        {
            idoBase = new cdoEmployerRegistrationDocument();
            ientDocumentFile = new entDocumentFile();
        }


        [DataMember]
        public cdoEmployerRegistrationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
