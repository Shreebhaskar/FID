using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
   
    public partial class busResidentPermitApplication : busBase
    {
        public busResidentPermitApplication()
        {
            idoBase = new cdoResidentPermitApplication();

            ibusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            ibusResidentPermitApplicationDocuments=new busResidentPermitApplicationDocuments();
            ibusrequiredinforesidentpermitdocuments = new busResidentPermitApplicationDocuments();

        }

        [DataMember]
        public cdoResidentPermitApplication idoBase { get; set; }
        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetail ibusResidentPermitApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDocuments> ilstbusResidentPermitApplicationDocuments { get; set; }

        [DataMember]

        public List<busResidentPermitApplicationFees> ilstbusResidentPermitApplicationFees { get; set; }
        [DataMember]
        public busResidentPermitApplicationDocuments ibusResidentPermitApplicationDocuments { get; set; }

        [DataMember]
        public busResidentPermitApplicationDocuments ibusrequiredinforesidentpermitdocuments { get; set; }
        
        [DataMember]
        public busResidentPermitApplicationDocuments ibusPIUpliftDocuments { get; set; }
    }
}
