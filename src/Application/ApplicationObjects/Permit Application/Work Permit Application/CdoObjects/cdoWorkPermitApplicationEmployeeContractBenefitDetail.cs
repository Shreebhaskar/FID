using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoWorkPermitApplicationEmployeeContractBenefitDetail : doWorkPermitApplicationEmployeeContractBenefitDetail
    {
        public cdoWorkPermitApplicationEmployeeContractBenefitDetail()
        {
            benefit_id = PermitApplicationConstants.PermitApplication.allowance_id;            
            is_checked =MasterConstants.NoConst;            
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string benefit_description { get; set; }       
    }
}
