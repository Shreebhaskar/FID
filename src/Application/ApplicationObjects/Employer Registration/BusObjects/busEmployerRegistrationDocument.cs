using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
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
    public partial class busEmployerRegistrationDocument : busBase
    {
        public busEmployerRegistrationDocument()
        {
            idoBase = new cdoEmployerRegistrationDocument();
            ientDocumentFile = new entDocumentFile();
            ilstbusEmployerRegistrationDocumentRejectionReason = new List<busEmployerRegistrationDocumentRejectionReason>();
        }


        [DataMember]
        public cdoEmployerRegistrationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busEmployerRegistrationDocumentRejectionReason> ilstbusEmployerRegistrationDocumentRejectionReason { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
