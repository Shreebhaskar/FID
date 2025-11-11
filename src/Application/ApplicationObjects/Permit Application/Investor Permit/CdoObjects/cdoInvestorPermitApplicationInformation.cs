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
    public class cdoInvestorPermitApplication : doInvestorPermitApplication
    {
        public cdoInvestorPermitApplication()
        {
            currently_outside_of_fiji = MasterConstants.YesConst;
            purpose_of_application_id = PermitApplicationConstants.PermitApplication.Purpose_of_application_id;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string purpose_of_application_description { get; set; }
    }
}
