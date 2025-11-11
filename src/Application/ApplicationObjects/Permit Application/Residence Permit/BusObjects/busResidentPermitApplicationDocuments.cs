using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationDocuments : busBase
    {
        public busResidentPermitApplicationDocuments()
        {
            idoBase = new cdoResidentPermitApplicationDocuments();
            ilstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();

        }

        [DataMember]
        public cdoResidentPermitApplicationDocuments idoBase { get; set; }
        [DataMember]
        public List<busResidentPermitApplicationDocumentDetail> ilstbusResidentPermitApplicationDocumentDetail { get; set; }

        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
