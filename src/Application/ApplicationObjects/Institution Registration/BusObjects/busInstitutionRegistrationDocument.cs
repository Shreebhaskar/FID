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
    public partial class busInstitutionRegistrationDocument : busBase
    {
        public busInstitutionRegistrationDocument()
        {
            idoBase = new cdoInstitutionRegistrationDocument();
            ientDocumentFile = new entDocumentFile();
            ilstbusInstitutionRegistrationDocumentRejectionReason = new List<busInstitutionRegistrationDocumentRejectionReason>();
        }


        [DataMember]
        public cdoInstitutionRegistrationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationDocumentRejectionReason> ilstbusInstitutionRegistrationDocumentRejectionReason { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
