using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInvestorPermitApplicationEmployerDeclaration : doInvestorPermitApplicationEmployerDeclaration
    {
        public cdoInvestorPermitApplicationEmployerDeclaration()
        {
            employer_declaration_id = PermitApplicationConstants.PermitApplication.employer_declaration_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string employer_declaration_description { get; set; }
    }
}
