using Galaxy.BaseObjects;
using ITGCommonServiceContract;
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
    public partial class busWorkPermitApplicationDocuments : busBase
    {
        public busWorkPermitApplicationDocuments()
        {
            idoBase = new cdoWorkPermitApplicationDocuments();
            ilstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();
        }

        [DataMember]
        public cdoWorkPermitApplicationDocuments idoBase { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationDocumentsDetail> ilstbusWorkPermitApplicationDocumentsDetail { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }

    }
}
