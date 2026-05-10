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
    public partial class busCitizenshipApplication : busBase
    {
        public busCitizenshipApplication()
        {
            idoBase = new cdoCitizenshipApplication();
            ibusCitizenshipApplicationPrimaryApplicantDetail = new busCitizenshipApplicationPrimaryApplicantDetail();
            ibusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
            ibusCitizenshipApplicationRequiredInfoDocuments = new busCitizenshipApplicationDocuments();
            ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
            ientCitizenshipDocumentFile = new entDocumentFile();
        }

        [DataMember]
        public cdoCitizenshipApplication idoBase { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantDetail ibusCitizenshipApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }

        [DataMember]
        public busCitizenshipApplicationDocuments ibusCitizenshipApplicationDocuments { get; set; }

        [DataMember]
        public busCitizenshipApplicationDocuments ibusCitizenshipApplicationRequiredInfoDocuments { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationFees> ilstbusCitizenshipApplicationFees { get; set; }

        [DataMember]
        public entDocumentFile ientCitizenshipDocumentFile { get; set; }
    }
}
