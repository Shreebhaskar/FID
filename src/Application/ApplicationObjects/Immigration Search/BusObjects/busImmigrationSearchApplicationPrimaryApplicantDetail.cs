using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationPrimaryApplicantDetail : busBase
    {
        public busImmigrationSearchApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoImmigrationSearchApplicationPrimaryApplicantDetail();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ibusImmigrationSearchApplicationApplicantOtherCurrentPassport = new busImmigrationSearchApplicationApplicantOtherCurrentPassport();
            ibusImmigrationSearchApplicationApplicantOtherPreviousPassport = new busImmigrationSearchApplicationApplicantOtherPreviousPassport();
            ibusImmigrationSearchApplicationPermitDetails = new busImmigrationSearchApplicationPermitDetails();
            lbusImmigrationSearchFees = new busImmigrationSearchFees();
            ibusImmigrationSearchApplicationAssistingPersonDetail = new busImmigrationSearchApplicationAssistingPersonDetail();
            ibusImmigrationSearchApplicationAuthorizedRecipientsInformation = new busImmigrationSearchApplicationAuthorizedRecipientsInformation();
            ibusImmigrationSearchApplicationProofOfCitizenshipDetails = new busImmigrationSearchApplicationProofOfCitizenshipDetails();
            ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
            ibusImmigrationSearchApplicationParentsDetails = new busImmigrationSearchApplicationParentsDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationApplicantOtherCurrentPassport ibusImmigrationSearchApplicationApplicantOtherCurrentPassport { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationApplicantOtherPreviousPassport ibusImmigrationSearchApplicationApplicantOtherPreviousPassport { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationPermitDetails ibusImmigrationSearchApplicationPermitDetails { get; set; }

        [DataMember]
        public busImmigrationSearchFees lbusImmigrationSearchFees { get; set; }

        [DataMember]

        public List<busImmigrationSearchApplicationDeclaration> lstbusImmigrationSearchApplicationDeclaration { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationAssistingPersonDetail ibusImmigrationSearchApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationAuthorizedRecipientsInformation ibusImmigrationSearchApplicationAuthorizedRecipientsInformation { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationProofOfCitizenshipDetails ibusImmigrationSearchApplicationProofOfCitizenshipDetails { get; set; }

        [DataMember]
        public List<busImmigrationSearchApplicationProofOfCitizenshipDetails> ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails { get; set; }

        [DataMember]
        public busImmigrationSearchApplicationParentsDetails ibusImmigrationSearchApplicationParentsDetails { get; set; }
    }
}
