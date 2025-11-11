using ApplicationConstants;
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
    public class cdoEmployerRegistrationDocument : doEmployerRegistrationDocument
    {
        public cdoEmployerRegistrationDocument()
        {
            document_type_id = EmployerRegistrationConstants.EmployerRegistration.document_type_id;
            isforForigner = false;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

        [DataMember]
        public bool isforForigner { get; set; }

        [DataMember]
        public long DMSFolderID { get; set; }
    }
}
