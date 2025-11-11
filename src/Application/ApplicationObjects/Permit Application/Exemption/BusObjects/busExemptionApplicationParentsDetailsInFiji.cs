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

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationParentsDetailsInFiji : busBase
    {
        public busExemptionApplicationParentsDetailsInFiji()
        {
            idoBase = new cdoExemptionApplicationParentsDetailsInFiji();
            ilstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            ientResidentialAddress = new entAddress();
        }
        [DataMember]
        public cdoExemptionApplicationParentsDetailsInFiji idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationDocuments { get; set; }
        [DataMember]
        public entAddress ientResidentialAddress { get; set; }

    }
}
