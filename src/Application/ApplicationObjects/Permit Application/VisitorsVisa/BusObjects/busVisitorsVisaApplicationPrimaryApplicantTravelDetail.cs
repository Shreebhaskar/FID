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
    public partial class busVisitorsVisaApplicationPrimaryApplicantTravelDetail : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantTravelDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantTravelDetail();
            istbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
        }
        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantTravelDetail idoBase { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> istbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail { get; set; }


    }
}
