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
    public partial class busExemptionApplicationGuardianDetailsInFiji : busBase
    {
        public busExemptionApplicationGuardianDetailsInFiji()
        {
            idoBase = new cdoExemptionApplicationGuardianDetailsInFiji();
            ilstbusExemptionApplicationGuardianDocuments = new List<busExemptionApplicationDocuments>();
            ientResidentialAddress = new entAddress();
        }
        [DataMember]
        public cdoExemptionApplicationGuardianDetailsInFiji idoBase { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationGuardianDocuments { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }


    }
}
