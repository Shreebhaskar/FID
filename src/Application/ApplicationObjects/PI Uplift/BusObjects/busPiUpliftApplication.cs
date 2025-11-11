using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplication : busBase
    {
        public busPiUpliftApplication()
        {
            idoBase = new cdoPiUpliftApplication();
            ibusPiUpliftApplicationPrimaryApplicantDetail = new busPiUpliftApplicationPrimaryApplicantDetail();
            lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
            lbusPiUpliftApplicationRequiredInfoDocuments = new busPiUpliftApplicationDocuments();
            ilstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
            ilstbusPiUpliftApplicationFees = new List<busPiUpliftApplicationFees>();
        }

        [DataMember]
        public cdoPiUpliftApplication idoBase { get; set; }


        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantDetail ibusPiUpliftApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments { get; set; }

        [DataMember]
        public busPiUpliftApplicationDocuments lbusPiUpliftApplicationRequiredInfoDocuments { get; set; }

        [DataMember]
        public List<busPiUpliftApplicationDocuments> ilstbusPiUpliftApplicationDocuments { get; set; }

        [DataMember]
        public List<busPiUpliftApplicationFees> ilstbusPiUpliftApplicationFees { get; set; }
    }
}
