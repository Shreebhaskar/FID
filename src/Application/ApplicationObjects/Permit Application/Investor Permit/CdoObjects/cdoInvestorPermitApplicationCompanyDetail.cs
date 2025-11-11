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
public class cdoInvestorPermitApplicationCompanyDetail : doInvestorPermitApplicationCompanyDetail 
   {
        public cdoInvestorPermitApplicationCompanyDetail()
        {
            industry_type_id = PermitApplicationConstants.PermitApplication.Nature_Of_Business_id;
            type_of_business_id = PermitApplicationConstants.PermitApplication.Type_Of_Business_id; 
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_business_description { get; set; }
    } 
} 
