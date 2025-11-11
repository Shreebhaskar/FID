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
    public partial class busStudyPermitApplication : busBase
    {
        public busStudyPermitApplication()
        {
            idoBase = new cdoStudyPermitApplication();
            ibusStudyPermitApplicationPrimaryApplicantDetail = new busStudyPermitApplicationPrimaryApplicantDetail();
            ilstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
            ibusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();

        }

        [DataMember]
        public cdoStudyPermitApplication idoBase { get; set; }
        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetail ibusStudyPermitApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDocuments> ilstbusStudyPermitApplicationDocuments { get; set; }

        [DataMember]

        public List<busStudyPermitApplicationFees> ilstbusStudyPermitApplicationFees { get; set; }

        [DataMember]
        public busStudyPermitApplicationDocuments ibusStudyPermitApplicationDocuments { get; set; }

        [DataMember]
        public busStudyPermitApplicationDocuments ibusrequiredinfoStudypermitdocuments { get; set; }


        [DataMember]
        public busStudyPermitApplicationDocuments ibusPIUpliftDocuments { get; set; }

    }
}
