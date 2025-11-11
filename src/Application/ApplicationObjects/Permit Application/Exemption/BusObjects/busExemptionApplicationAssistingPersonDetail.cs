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
    public partial class busExemptionApplicationAssistingPersonDetail : busBase
    {
        public busExemptionApplicationAssistingPersonDetail()
        {
            idoBase = new cdoExemptionApplicationAssistingPersonDetail();
            ilstbusExemptionApplicationAssistingPersonDocuments=new List<busExemptionApplicationDocuments> ();
            ientBusinesslocationAddress = new entAddress();
            
       }
        [DataMember]
        public cdoExemptionApplicationAssistingPersonDetail idoBase { get; set; }

        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationAssistingPersonDocuments { get; set; }


        [DataMember]
        public entAddress ientBusinesslocationAddress { get; set; }

    }
}
