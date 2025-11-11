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
    public partial class busStudyPermitApplicationPrimaryApplicantDetail : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantDetail();

            ilstbusStudyPermitApplicationDocuments= new List<busStudyPermitApplicationDocuments>();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails = new busStudyPermitApplicationPrimaryApplicantInstitutionDetails();
            ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            ilstbusStudyPermitApplicationDeclaration = new List<busStudyPermitApplicationDeclaration>();
            ilstbusStudyPermitApplicationCharactorDeclaration = new List<busStudyPermitApplicationCharactorDeclaration>();
            ilstbusStudyPermitApplicationTermsAndConditions = new List<busStudyPermitApplicationTermsAndConditions>();
            ibusStudyPermitApplicationCharactorDeclarationComments = new busStudyPermitApplicationCharactorDeclarationComments();
            ibusStudyPermitApplicationPrimaryApplicantOtherPassports = new busStudyPermitApplicationPrimaryApplicantOtherPassports();
            ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = new busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
            ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = new busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
        }

        [DataMember]
        public cdoStudyPermitApplicationPrimaryApplicantDetail idoBase { get; set; }
        [DataMember]
        public List<busStudyPermitApplicationDocuments> ilstbusStudyPermitApplicationDocuments { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantDependentDetails> ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails { get; set; }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantOtherPassports ibusStudyPermitApplicationPrimaryApplicantOtherPassports { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji { get; set; }
        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication { get; set; }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantInstitutionDetails ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationDeclaration> ilstbusStudyPermitApplicationDeclaration { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationCharactorDeclaration> ilstbusStudyPermitApplicationCharactorDeclaration { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationTermsAndConditions> ilstbusStudyPermitApplicationTermsAndConditions { get; set; }

        [DataMember]
        public busStudyPermitApplicationCharactorDeclarationComments ibusStudyPermitApplicationCharactorDeclarationComments { get; set; }

        [DataMember]
        public List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails { get; set; }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies { get; set; }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies { get; set; }

    }

}
