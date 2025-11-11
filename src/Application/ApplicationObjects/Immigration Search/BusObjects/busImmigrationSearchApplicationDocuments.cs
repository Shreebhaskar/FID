using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using ITGCommonServiceContract;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationDocuments : busBase
    {
        public busImmigrationSearchApplicationDocuments()
        {
            idoBase = new cdoImmigrationSearchApplicationDocuments();
            ilstbusImmigrationSearchApplicationDocumentDetail = new List<busImmigrationSearchApplicationDocumentDetail>();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationDocuments idoBase { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicationDocumentDetail> ilstbusImmigrationSearchApplicationDocumentDetail { get; set; }

        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
