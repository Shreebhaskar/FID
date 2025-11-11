using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplication : busBase
    {
        public busImmigrationSearchApplication()
        {
            idoBase = new cdoImmigrationSearchApplication();
            ibusImmigrationSearchApplicationPrimaryApplicantDetail = new busImmigrationSearchApplicationPrimaryApplicantDetail();
            ibusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
            lbusImmigrationSearchApplicationRequiredInfoDocuments = new busImmigrationSearchApplicationDocuments();
            ilstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
            ibusImmigrationSearchFees = new List<busImmigrationSearchFees>();
            ilstbusImmigrationSearchApplicantPassportDetails = new List<busImmigrationSearchApplicantPassportDetails>();
            ilstbusImmigrationSearchApplicantPermitDetails = new List<busImmigrationSearchApplicantPermitDetails>();
            ilstbusImmigrationSearchApplicantTravelHistoryDetails = new List<busImmigrationSearchApplicantTravelHistoryDetails>();
            ibusImmigrationSearchApplicantExemptionbyDesentQualify = new busImmigrationSearchApplicantExemptionbyDesentQualify();

        }

        [DataMember]
        public cdoImmigrationSearchApplication idoBase { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationPrimaryApplicantDetail ibusImmigrationSearchApplicationPrimaryApplicantDetail { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationDocuments ibusImmigrationSearchApplicationDocuments { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationRequiredInfoDocuments { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicationDocuments> ilstbusImmigrationSearchApplicationDocuments { get; set; }

        [DataMember]
        public List<busImmigrationSearchFees> ibusImmigrationSearchFees { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicantPassportDetails> ilstbusImmigrationSearchApplicantPassportDetails { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicantPermitDetails> ilstbusImmigrationSearchApplicantPermitDetails { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicantTravelHistoryDetails> ilstbusImmigrationSearchApplicantTravelHistoryDetails { get; set; }


        [DataMember]
        public busImmigrationSearchApplicantExemptionbyDesentQualify ibusImmigrationSearchApplicantExemptionbyDesentQualify { get; set; }
    }
}
