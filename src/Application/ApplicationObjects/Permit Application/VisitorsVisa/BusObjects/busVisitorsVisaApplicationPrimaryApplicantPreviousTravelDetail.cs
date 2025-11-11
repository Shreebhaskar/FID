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
    public partial class busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail idoBase { get; set; }
    }
}
