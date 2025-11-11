using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_BENIFIT_DETAIL")]
    public class doWorkPermitApplicationEmployeeContractBenefitDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_BENIFIT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_employee_contract_benifit_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYEE_CONTRACT_DETAIL_ID")]
        public long work_permit_application_employee_contract_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BENEFIT_ID")]
        public int benefit_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BENEFIT_VALUE")]
        public string benefit_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_BENEFIT")]
        public string other_benefit { get; set; }       

    }
}
