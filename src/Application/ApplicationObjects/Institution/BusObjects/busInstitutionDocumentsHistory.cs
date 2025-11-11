using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    [DataContract]
    [Serializable]
    public partial class busInstitutionDocumentsHistory : busBase
    {
        public busInstitutionDocumentsHistory()
        {
            idoBase = new cdoInstitutionDocumentsHistory();
            ientDocumentFile = new entDocumentFile();
        }


        [DataMember]
        public cdoInstitutionDocumentsHistory idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
