using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
[DataContract]
[Serializable]
public class cdoInvestorPermitApplicationDeclaration : doInvestorPermitApplicationDeclaration 
   {
        public cdoInvestorPermitApplicationDeclaration()
        {
            declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string declaration_description { get; set; }
    } 
} 
