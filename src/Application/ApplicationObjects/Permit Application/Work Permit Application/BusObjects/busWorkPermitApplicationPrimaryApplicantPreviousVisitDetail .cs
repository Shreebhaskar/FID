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
    public partial class busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();

        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantPreviousVisitDetail idoBase { get; set; }



    }
}
