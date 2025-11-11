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
    public partial class busStudyPermitApplicationDocuments : busBase
    {
        public busStudyPermitApplicationDocuments()
        {
            idoBase = new cdoStudyPermitApplicationDocuments();
            ilstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();
        }

        [DataMember]
        public cdoStudyPermitApplicationDocuments idoBase { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDocumentsDetail> ilstbusStudyPermitApplicationDocumentsDetail { get; set; }

        [DataMember]
        public entDDLClass ientDDLClass { get; set; }



    }
}
