using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplication : busBase
    {
        public busExemptionApplication()
        {
            idoBase = new cdoExemptionApplication();
            ibusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationPrimaryApplicantDetail();          
            ibusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
            ilstbusExemptionExistingPermitApplication = new List<busExemptionExistingPermitApplication>();
            ibusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();


        }

        [DataMember]
        public cdoExemptionApplication idoBase { get; set; }

        [DataMember]
        public List<busExemptionExistingPermitApplication> ilstbusExemptionExistingPermitApplication { get; set; }
        [DataMember]
        public busExemptionApplicationPrimaryApplicantDetail ibusExemptionApplicationPrimaryApplicantDetail { get; set; }

     
        [DataMember]
        public busExemptionApplicationDocuments ibusExemptionApplicationDocuments { get; set; }
        [DataMember]
        public busExemptionExistingPermitApplication ibusExemptionExistingPermitApplication { get; set; }


    }
}
