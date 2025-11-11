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
 
    public partial class busResidentPermitApplicationPrimaryApplicantDetail : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantDetail();

            ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails = new List<busResidentPermitApplicationPrimaryApplicantDependentDetails>();
            ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades = new List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            ilstbusResidentPermitApplicationDeclaration = new List<busResidentPermitApplicationDeclaration>();
            ilstbusResidentPermitApplicationCharactorDeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();      
            ibusResidentPermitApplicationCharactorDeclarationComments = new busResidentPermitApplicationCharactorDeclarationComments();
            ibusResidentPermitApplicationPrimaryApplicantOtherPassports = new busResidentPermitApplicationPrimaryApplicantOtherPassports();
            ilstbusResidentPermitApplicationTermsAndConditions = new List<busResidentPermitApplicationTermsAndConditions>();
            ibusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new  List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = new busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();
            ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = new busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();
            ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantDetail idoBase { get; set; }
        [DataMember]
        public List<busResidentPermitApplicationDocuments> ilstbusResidentPermitApplicationDocuments { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantDependentDetails> ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails { get; set; }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantOtherPassports ibusResidentPermitApplicationPrimaryApplicantOtherPassports { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji { get; set; }
        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDeclaration> ilstbusResidentPermitApplicationDeclaration { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationCharactorDeclaration> ilstbusResidentPermitApplicationCharactorDeclaration { get; set; }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclarationComments ibusResidentPermitApplicationCharactorDeclarationComments { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationTermsAndConditions> ilstbusResidentPermitApplicationTermsAndConditions { get; set; }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDependentDetails ibusResidentPermitApplicationPrimaryApplicantDependentDetails { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails { get; set; }


        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji { get; set; }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji { get; set; }


        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji { get; set; }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails { get; set; }


        [DataMember]
        public List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails { get; set; }
    }
}
