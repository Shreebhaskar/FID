using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationDeclaration : busBase
    {
        public busExemptionApplicationDeclaration()
        {
            idoBase = new cdoExemptionApplicationDeclaration();
            ibusExemptionApplicationDocuments=new busExemptionApplicationDocuments();
        }
        [DataMember]
        public cdoExemptionApplicationDeclaration idoBase { get; set; }

        [DataMember]
        public busExemptionApplicationDocuments ibusExemptionApplicationDocuments { get; set; }
    }
}
