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
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busAppealApplicationDocuments : busBase
    {
        public busAppealApplicationDocuments()
        {
            idoBase = new cdoAppealApplicationDocuments();

        }

        [DataMember]
        public cdoAppealApplicationDocuments idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }
    }
}
