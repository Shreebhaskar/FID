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


    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationDocuments : busBase
    {
        public busExemptionApplicationDocuments()
        {
            idoBase = new cdoExemptionApplicationDocuments();
            ilstbusExemptionApplicationDocumentDetail = new List<busExemptionApplicationDocumentDetail>();
      

        }
        [DataMember]
        public cdoExemptionApplicationDocuments idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocumentDetail> ilstbusExemptionApplicationDocumentDetail { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }


    }
}
