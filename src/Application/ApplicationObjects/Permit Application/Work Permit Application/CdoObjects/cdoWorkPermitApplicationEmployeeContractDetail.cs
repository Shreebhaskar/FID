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
    public class cdoWorkPermitApplicationEmployeeContractDetail : doWorkPermitApplicationEmployeeContractDetail
    {
        public cdoWorkPermitApplicationEmployeeContractDetail()
        {
            duration_id = PermitApplicationConstants.PermitApplication.duration_id;
            probationary_period_id = PermitApplicationConstants.PermitApplication.duration_id;
            remuneration_id = PermitApplicationConstants.PermitApplication.remuneration_Currency_id;
            allowance_id = PermitApplicationConstants.PermitApplication.allowance_id;
            remuneration_period_id = PermitApplicationConstants.PermitApplication.Remuneration_Period_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string duration_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string remuneration_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string allowance_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string probationary_period_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string remuneration_period_description { get; set; }
    }
}
