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
    public partial class busVisitorsVisaApplication : busBase
    {
        public busVisitorsVisaApplication() 
        {
            idoBase = new cdoVisitorsVisaApplication();
            ilstbusVisitorsVisaApplicationDocument = new List<busVisitorsVisaApplicationDocuments>();
            ibusVisitorsVisaApplicationPrimaryApplicantDetail = new busVisitorsVisaApplicationPrimaryApplicantDetail();
            ibusVisitorsVisaApplicationGroup= new busVisitorsVisaApplicationGroup();
            ibusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
            ibusrequiredinfovisitorspermitdocuments = new busVisitorsVisaApplicationDocuments();
            ibusPIUpliftDocuments = new busVisitorsVisaApplicationDocuments();
        }

        [DataMember]
        public cdoVisitorsVisaApplication idoBase { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocuments> ilstbusVisitorsVisaApplicationDocument { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationPrimaryApplicantDetail ibusVisitorsVisaApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationFees> ilstbusVisitorsVisaApplicationFees { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationGroup ibusVisitorsVisaApplicationGroup { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationDocuments ibusVisitorsVisaApplicationDocuments { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationDocuments ibusrequiredinfovisitorspermitdocuments { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationDocuments ibusPIUpliftDocuments { get; set; }



    }
}
