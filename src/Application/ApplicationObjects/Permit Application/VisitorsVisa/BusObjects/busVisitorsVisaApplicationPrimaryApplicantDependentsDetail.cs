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
    public partial class busVisitorsVisaApplicationPrimaryApplicantDependentsDetail : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantDependentsDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
        }
        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantDependentsDetail idoBase { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocuments> ilstbusVisitorsVisaApplicationDocuments { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocumentDetail> ilstbusVisitorsVisaApplicationDocumentDetail { get; set; }

    }
}
