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
    public partial class busEmbassyRegistrationDocument : busBase
    {
        public busEmbassyRegistrationDocument()
        {
            idoBase = new cdoEmbassyRegistrationDocument();
            ientDocumentFile = new entDocumentFile();
            ilstbusEmbassyRegistrationDocumentRejectionReason = new List<busEmbassyRegistrationDocumentRejectionReason>();
        }


        [DataMember]
        public cdoEmbassyRegistrationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationDocumentRejectionReason> ilstbusEmbassyRegistrationDocumentRejectionReason { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
