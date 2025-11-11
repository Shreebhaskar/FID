using Galaxy.BaseObjects;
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
    public partial class busWorkPermitApplicationDeclaration : busBase
    {
        public busWorkPermitApplicationDeclaration()
        {
            idoBase = new cdoWorkPermitApplicationDeclaration();
            ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
        }
        [DataMember]
        public cdoWorkPermitApplicationDeclaration idoBase { get; set; }

        [DataMember]
        public busWorkPermitApplicationDocuments ibusWorkPermitApplicationDocuments { get; set; }

    }
}
