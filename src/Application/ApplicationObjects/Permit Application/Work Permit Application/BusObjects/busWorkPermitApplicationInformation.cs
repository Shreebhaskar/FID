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
    public partial class busWorkPermitApplication : busBase
    {
        public busWorkPermitApplication()
        {
            idoBase = new cdoWorkPermitApplication();
            ibusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationPrimaryApplicantDetail();
            ilstbusWorkPermitApplicationQuestions = new List<busWorkPermitApplicationQuestions>();
            ilstbusWorkPermitApplicationFees = new List<busWorkPermitApplicationFees>();
            ilstbusWorkPermitApplicationChecklist = new List<busWorkPermitApplicationChecklist>();
            ibusWorkPermitApplicationDocuments = new busWorkPermitApplicationDocuments();
            ibusWorkPermitApplicationGroup = new busWorkPermitApplicationGroup();
            ibusPIUpliftDocuments =new busWorkPermitApplicationDocuments();
        }

        [DataMember]
        public cdoWorkPermitApplication idoBase { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDetail ibusWorkPermitApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationQuestions> ilstbusWorkPermitApplicationQuestions { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationChecklist> ilstbusWorkPermitApplicationChecklist { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationFees> ilstbusWorkPermitApplicationFees { get; set; }

        [DataMember]
        public busWorkPermitApplicationDocuments ibusWorkPermitApplicationDocuments { get; set; }

        [DataMember]
        public busWorkPermitApplicationGroup ibusWorkPermitApplicationGroup { get; set; }

        [DataMember]
        public busWorkPermitApplicationDocuments ibusPIUpliftDocuments { get; set; }

    }
}
