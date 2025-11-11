using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantDetail
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantDetail aentCitizenshipApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentCitizenshipApplicationPrimaryApplicantDetail.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentCitizenshipApplicationPrimaryApplicantDetail.IentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.IntendedFijiResidentialAddressId != null)
            {
                this.ientIntendedResidentialAddress = aentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedPostalAddress;
            }

            this.ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = new busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = new busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = new busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = new busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails);
            }

            this.ibusCitizenshipApplicationCharactorDeclarationComments = new busCitizenshipApplicationCharactorDeclarationComments();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationCharactorDeclarationComments != null)
            {
                this.ibusCitizenshipApplicationCharactorDeclarationComments.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationCharactorDeclarationComments);
            }

            this.ibusCitizenshipApplicationAssistingPersonDetail = new busCitizenshipApplicationAssistingPersonDetail();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAssistingPersonDetail != null)
            {
                this.ibusCitizenshipApplicationAssistingPersonDetail.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAssistingPersonDetail);
            }

            this.ibusCitizenshipApplicationAuthorizedRecipientsInformation = new busCitizenshipApplicationAuthorizedRecipientsInformation();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAuthorizedRecipientsInformation != null)
            {
                this.ibusCitizenshipApplicationAuthorizedRecipientsInformation.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAuthorizedRecipientsInformation);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = new busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = new busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails = new busCitizenshipApplicationPrimaryApplicantReferenceDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantReferenceDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantReferenceDetails);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = new busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = new busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization);
            }

            this.ibusCitizenshipApplicationFees = new busCitizenshipApplicationFees();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationFees != null)
            {
                this.ibusCitizenshipApplicationFees.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationFees);
            }

            this.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails = new busCitizenshipApplicationPrimaryCitizenshipCollectionDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryCitizenshipCollectionDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryCitizenshipCollectionDetails);
            }


            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
            {
                foreach (var lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                {
                    busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
                    lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetBus(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                    this.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Add(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                }
            }


            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDeclaration != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDeclaration.Count > 0)
            {
                foreach (var lentCitizenshipApplicationDeclaration in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDeclaration)
                {
                    busCitizenshipApplicationDeclaration lbusCitizenshipApplicationDeclaration = new busCitizenshipApplicationDeclaration();
                    lbusCitizenshipApplicationDeclaration.GetBus(lentCitizenshipApplicationDeclaration);
                    if(this.ilstbusCitizenshipApplicationDeclaration == null)
                    {
                        this.ilstbusCitizenshipApplicationDeclaration = new List<busCitizenshipApplicationDeclaration>();
                    }

                    this.ilstbusCitizenshipApplicationDeclaration.Add(lbusCitizenshipApplicationDeclaration);
                }
            }

            if (aentCitizenshipApplicationPrimaryApplicantDetail.PstentCitizenshipApplicationCharactorDeclaration != null && aentCitizenshipApplicationPrimaryApplicantDetail.PstentCitizenshipApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentCitizenshipApplicationCharactorDeclaration in aentCitizenshipApplicationPrimaryApplicantDetail.PstentCitizenshipApplicationCharactorDeclaration)
                {
                    busCitizenshipApplicationCharactorDeclaration lbusCitizenshipApplicationCharactorDeclaration = new busCitizenshipApplicationCharactorDeclaration();
                    lbusCitizenshipApplicationCharactorDeclaration.GetBus(lentCitizenshipApplicationCharactorDeclaration);
                    if (this.ilstbusCitizenshipApplicationCharactorDeclaration == null)
                    {
                        this.ilstbusCitizenshipApplicationCharactorDeclaration = new List<busCitizenshipApplicationCharactorDeclaration>();
                    }
                    this.ilstbusCitizenshipApplicationCharactorDeclaration.Add(lbusCitizenshipApplicationCharactorDeclaration);
                }
            }

            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (var lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails();
                    lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);

                    if(this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails == null)
                    {
                        this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
                    } 

                    this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails);
                }
            }

            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantLanguageDetails != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantLanguageDetails.Count > 0)
            {
                foreach (var lentCitizenshipApplicationPrimaryApplicantLanguageDetails in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantLanguageDetails)
                {
                    busCitizenshipApplicationPrimaryApplicantLanguageDetails lbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new busCitizenshipApplicationPrimaryApplicantLanguageDetails();
                    lbusCitizenshipApplicationPrimaryApplicantLanguageDetails.GetBus(lentCitizenshipApplicationPrimaryApplicantLanguageDetails);
                    if(this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails == null)
                    {
                        this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
                    }
                    this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails.Add(lbusCitizenshipApplicationPrimaryApplicantLanguageDetails);
                }
            }

            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Count > 0)
            {
                foreach (var lentCitizenshipApplicationPrimaryApplicantLanguageDetails in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
                {
                    busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears();
                    lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.GetBus(lentCitizenshipApplicationPrimaryApplicantLanguageDetails);
                    if(this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears == null)
                    {
                        this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
                    }
                    this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Add(lbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears);
                }
            }


            this.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails = new busCitizenshipApplicantLoosePossessionOfCertificateDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicantLoosePossessionOfCertificateDetails != null)
            {
                this.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicantLoosePossessionOfCertificateDetails);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails = new busCitizenshipApplicationPrimaryApplicantRenunciationDetails();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantRenunciationDetails != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantRenunciationDetails);
            }

            if (aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDocuments != null && aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }

            this.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
            }

            this.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = new busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration();
            if (aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration != null)
            {
                this.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.GetBus(aentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration);
            }
        }

        public entCitizenshipApplicationPrimaryApplicantDetail GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantDetail lentCitizenshipApplicationPrimaryApplicantDetail = new entCitizenshipApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantDetail);


            lentCitizenshipApplicationPrimaryApplicantDetail.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.IentPostalAddress = this.ientPostalAddress;
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = new entCitizenshipApplicationPrimaryApplicantOtherCurrentPassport();
            if (this.ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = this.ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = new entCitizenshipApplicationPrimaryApplicantOtherPreviousPassport();
            if (this.ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = this.ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = new entCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = this.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = new entCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = this.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationCharactorDeclarationComments = new entCitizenshipApplicationCharactorDeclarationComments();
            if (this.ibusCitizenshipApplicationCharactorDeclarationComments != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationCharactorDeclarationComments = this.ibusCitizenshipApplicationCharactorDeclarationComments.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAssistingPersonDetail = new entCitizenshipApplicationAssistingPersonDetail();
            if (this.ibusCitizenshipApplicationAssistingPersonDetail != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAssistingPersonDetail = this.ibusCitizenshipApplicationAssistingPersonDetail.GetProto();
            }


            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAuthorizedRecipientsInformation = new entCitizenshipApplicationAuthorizedRecipientsInformation();
            if (this.ibusCitizenshipApplicationAuthorizedRecipientsInformation != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationAuthorizedRecipientsInformation = this.ibusCitizenshipApplicationAuthorizedRecipientsInformation.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = new entCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail();
            if (this.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = this.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = new entCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = this.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantReferenceDetails = new entCitizenshipApplicationPrimaryApplicantReferenceDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantReferenceDetails = this.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = new entCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = this.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = new entCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization();
            if (this.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = this.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationFees = new entCitizenshipApplicationFees();
            if (this.ibusCitizenshipApplicationFees != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationFees = this.ibusCitizenshipApplicationFees.GetProto();
            }

            if (this.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && this.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
            {
                foreach (busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji obj in this.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Add(obj.GetProto());
                }
            }

            if (this.ilstbusCitizenshipApplicationDeclaration != null && this.ilstbusCitizenshipApplicationDeclaration.Count > 0)
            {
                foreach (busCitizenshipApplicationDeclaration obj in this.ilstbusCitizenshipApplicationDeclaration)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDeclaration.Add(obj.GetProto());
                }
            }

            if (this.ilstbusCitizenshipApplicationCharactorDeclaration != null && this.ilstbusCitizenshipApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busCitizenshipApplicationCharactorDeclaration obj in this.ilstbusCitizenshipApplicationCharactorDeclaration)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PstentCitizenshipApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }

            if (this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails != null && this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails obj in this.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails != null && this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails.Count > 0)
            {
                foreach (busCitizenshipApplicationPrimaryApplicantLanguageDetails obj in this.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantLanguageDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Count > 0)
            {
                foreach (busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears obj in this.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Add(obj.GetProto());
                }
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantRenunciationDetails = new entCitizenshipApplicationPrimaryApplicantRenunciationDetails();
            if (this.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantRenunciationDetails = this.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicantLoosePossessionOfCertificateDetails = new entCitizenshipApplicantLoosePossessionOfCertificateDetails();
            if (this.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicantLoosePossessionOfCertificateDetails = this.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.GetProto();
            }

            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplicationPrimaryApplicantDetail.PlstentCitizenshipApplicationDocuments.Add(obj.GetProto());
                }
            }


            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            if (this.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = this.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryCitizenshipCollectionDetails = new entCitizenshipApplicationPrimaryCitizenshipCollectionDetails();
            if (this.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryCitizenshipCollectionDetails = this.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.GetProto();
            }

            lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = new entCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration();
            if (this.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration != null)
            {
                lentCitizenshipApplicationPrimaryApplicantDetail.PentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = this.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.GetProto();
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantDetail);

            return lentCitizenshipApplicationPrimaryApplicantDetail;
        }
    }
}
