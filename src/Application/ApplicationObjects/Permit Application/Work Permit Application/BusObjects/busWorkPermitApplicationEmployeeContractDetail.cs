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
    public partial class busWorkPermitApplicationEmployeeContractDetail : busBase
    {
        public busWorkPermitApplicationEmployeeContractDetail()
        {
            idoBase = new cdoWorkPermitApplicationEmployeeContractDetail();
            ilstbusWorkPermitApplicationEmployeeContractBenefitDetail = new List<busWorkPermitApplicationEmployeeContractBenefitDetail>();
        }

        [DataMember]
        public cdoWorkPermitApplicationEmployeeContractDetail idoBase { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationEmployeeContractBenefitDetail> ilstbusWorkPermitApplicationEmployeeContractBenefitDetail { get; set; }

    }
}
