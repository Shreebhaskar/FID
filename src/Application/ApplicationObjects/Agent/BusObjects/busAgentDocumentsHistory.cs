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
    public partial class busAgentDocumentsHistory : busBase
    {
        public busAgentDocumentsHistory()
        {
            idoBase = new cdoAgentDocumentsHistory();
            ientDocumentFile = new entDocumentFile();
        }


        [DataMember]
        public cdoAgentDocumentsHistory idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
