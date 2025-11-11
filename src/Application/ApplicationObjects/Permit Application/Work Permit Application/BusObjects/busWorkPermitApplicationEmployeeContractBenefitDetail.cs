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
    public partial class busWorkPermitApplicationEmployeeContractBenefitDetail : busBase
    {
        public busWorkPermitApplicationEmployeeContractBenefitDetail()
        {
            idoBase = new cdoWorkPermitApplicationEmployeeContractBenefitDetail();

        }

        [DataMember]
        public cdoWorkPermitApplicationEmployeeContractBenefitDetail idoBase { get; set; }

    }
}
