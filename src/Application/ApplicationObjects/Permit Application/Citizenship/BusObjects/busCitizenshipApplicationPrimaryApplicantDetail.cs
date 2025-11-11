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
    public partial class busCitizenshipApplicationPrimaryApplicantDetail : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantDetail();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = new busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport();
            ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = new busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport();
            ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = new busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
            ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = new busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails();
            ibusCitizenshipApplicationCharactorDeclarationComments = new busCitizenshipApplicationCharactorDeclarationComments();
            ibusCitizenshipApplicationAssistingPersonDetail = new busCitizenshipApplicationAssistingPersonDetail();
            ibusCitizenshipApplicationAuthorizedRecipientsInformation = new busCitizenshipApplicationAuthorizedRecipientsInformation();
            ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = new busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail();
            ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = new busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails();
            ibusCitizenshipApplicationPrimaryApplicantReferenceDetails = new busCitizenshipApplicationPrimaryApplicantReferenceDetails();
            ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = new busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails();
            ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = new busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization();
            ibusCitizenshipApplicationFees = new busCitizenshipApplicationFees();
            ibusCitizenshipApplicantLoosePossessionOfCertificateDetails = new busCitizenshipApplicantLoosePossessionOfCertificateDetails();
            ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails = new busCitizenshipApplicationPrimaryApplicantRenunciationDetails();
            ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
            ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails = new busCitizenshipApplicationPrimaryCitizenshipCollectionDetails();
            ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            ilstbusCitizenshipApplicationDeclaration = new List<busCitizenshipApplicationDeclaration>();
            ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = new busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration();
            ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
        }

        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport  { get; set; }


        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationDeclaration> ilstbusCitizenshipApplicationDeclaration { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationCharactorDeclaration> ilstbusCitizenshipApplicationCharactorDeclaration { get; set; }

        [DataMember]
        public busCitizenshipApplicationCharactorDeclarationComments ibusCitizenshipApplicationCharactorDeclarationComments { get; set; }

        [DataMember]
        public busCitizenshipApplicationAssistingPersonDetail ibusCitizenshipApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public busCitizenshipApplicationAuthorizedRecipientsInformation ibusCitizenshipApplicationAuthorizedRecipientsInformation { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantReferenceDetails ibusCitizenshipApplicationPrimaryApplicantReferenceDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization { get; set; }

        [DataMember]
        public busCitizenshipApplicationFees ibusCitizenshipApplicationFees { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears { get; set; }


        [DataMember]
        public busCitizenshipApplicantLoosePossessionOfCertificateDetails ibusCitizenshipApplicantLoosePossessionOfCertificateDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantRenunciationDetails ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails { get; set; }



        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryCitizenshipCollectionDetails ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails { get; set; }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration { get; set; }
    }
}
