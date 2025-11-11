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
    public class cdoInvestorPermitApplicationEmployeeDeclaration : doInvestorPermitApplicationEmployeeDeclaration
    {
        public cdoInvestorPermitApplicationEmployeeDeclaration()
        {
            employee_declaration_id = PermitApplicationConstants.PermitApplication.employee_declaration_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string employee_declaration_description { get; set; }
    }
}
