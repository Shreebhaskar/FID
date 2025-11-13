using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial  class busInvestorPermitApplication : busBase
    {
        public busInvestorPermitApplication()
        {
            idoBase = new cdoInvestorPermitApplication();
            ilstbusInvestorPermitApplicationFees = new List<busInvestorPermitApplicationFees>();
            ibusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationPrimaryApplicantDetail();
            ibusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
            ibusPIUpliftDocuments = new busInvestorPermitApplicationDocuments();
        }

        [DataMember]
        public cdoInvestorPermitApplication idoBase { get; set; }

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantDetail ibusInvestorPermitApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationFees> ilstbusInvestorPermitApplicationFees { get; set; }

        [DataMember]
        public busInvestorPermitApplicationDocuments ibusInvestorPermitApplicationDocuments { get; set; }

        [DataMember]
        public busInvestorPermitApplicationDocuments ibusPIUpliftDocuments { get; set; }
        
    }
}
