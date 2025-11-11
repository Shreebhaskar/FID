using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationAssistingPersonDetail : busBase
    {
        public busImmigrationSearchApplicationAssistingPersonDetail()
        {
            idoBase = new cdoImmigrationSearchApplicationAssistingPersonDetail();
            ientbussinessAddress = new entAddress();
            ilstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationAssistingPersonDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientbussinessAddress { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicationDocuments> ilstbusImmigrationSearchApplicationDocuments { get; set; }
    }
}
