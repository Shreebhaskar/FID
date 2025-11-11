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
    public partial class busWorkPermitApplicationLocalPersonAndPositionDetail : busBase
    {
        public busWorkPermitApplicationLocalPersonAndPositionDetail()
        {
            idoBase = new cdoWorkPermitApplicationLocalPersonAndPositionDetail();
            ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();

        }

        [DataMember]
        public cdoWorkPermitApplicationLocalPersonAndPositionDetail idoBase { get; set; }

        [DataMember]
        public busWorkPermitApplicationDocuments ibusWorkPermitApplicationDocuments { get; set; }

    }
}
