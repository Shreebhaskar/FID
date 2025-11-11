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
    public partial class busInstitutionDocuments : busBase
    {
        public busInstitutionDocuments()
        {
            idoBase = new cdoInstitutionDocuments();
            ientDocumentFile = new entDocumentFile();
        }


        [DataMember]
        public cdoInstitutionDocuments idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
