using Galaxy.BaseObjects;
using Master.Entity;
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
    public partial class busVisitorsVisaApplicationPrimaryApplicantStayDetail : busBase
    {
        public  busVisitorsVisaApplicationPrimaryApplicantStayDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantStayDetail();
            ientStayAddressInFiji = new entAddress();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantStayDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientStayAddressInFiji { get; set; }
    }
}
