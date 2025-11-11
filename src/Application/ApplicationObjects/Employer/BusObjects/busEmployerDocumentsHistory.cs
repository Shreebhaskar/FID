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
    public partial class busEmployerDocumentsHistory : busBase
    {
        public busEmployerDocumentsHistory()
        {
            idoBase = new cdoEmployerDocumentsHistory();
            ientDocumentFile = new entDocumentFile();
        }


        [DataMember]
        public cdoEmployerDocumentsHistory idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
