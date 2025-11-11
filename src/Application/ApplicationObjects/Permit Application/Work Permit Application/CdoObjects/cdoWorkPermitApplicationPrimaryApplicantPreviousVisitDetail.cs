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
    public class cdoWorkPermitApplicationPrimaryApplicantPreviousVisitDetail : doWorkPermitApplicationPrimaryApplicantPreviousVisitDetail
    {
        public cdoWorkPermitApplicationPrimaryApplicantPreviousVisitDetail()
        {
            type_of_permit_id = PermitApplicationConstants.PermitApplication.permit_category_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_permit_description { get; set; }
    }
}
