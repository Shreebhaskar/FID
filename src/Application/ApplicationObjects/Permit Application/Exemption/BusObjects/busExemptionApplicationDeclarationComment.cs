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
    public partial class busExemptionApplicationDeclarationComment : busBase
    {
        public busExemptionApplicationDeclarationComment()
        {
            idoBase = new cdoExemptionApplicationDeclarationComment();
        }
        [DataMember]
        public cdoExemptionApplicationDeclarationComment idoBase { get; set; }
    }
}
