using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantDetail
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantDetail aentStudyPermitApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail, this.idoBase);

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationCharactorDeclaration != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentStudyPermitApplicationCharactorDeclaration in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationCharactorDeclaration)
                {
                    busStudyPermitApplicationCharactorDeclaration lbusStudyPermitApplicationCharactorDeclaration = new busStudyPermitApplicationCharactorDeclaration();
                    lbusStudyPermitApplicationCharactorDeclaration.GetBus(lentStudyPermitApplicationCharactorDeclaration);
                    this.ilstbusStudyPermitApplicationCharactorDeclaration.Add(lbusStudyPermitApplicationCharactorDeclaration);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (var PentStudyPermitApplicationPrimaryApplicantContactDetailInFiji in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
                {
                    busStudyPermitApplicationPrimaryApplicantContactDetailInFiji lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new busStudyPermitApplicationPrimaryApplicantContactDetailInFiji();
                    lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.GetBus(PentStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Add(lbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDependentDetails != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
            {
                foreach (var PentStudyPermitApplicationPrimaryApplicantDependentDetails in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDependentDetails)
                {
                    busStudyPermitApplicationPrimaryApplicantDependentDetails lbusStudyPermitApplicationPrimaryApplicantDependentDetails = new busStudyPermitApplicationPrimaryApplicantDependentDetails();
                    lbusStudyPermitApplicationPrimaryApplicantDependentDetails.GetBus(PentStudyPermitApplicationPrimaryApplicantDependentDetails);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Add(lbusStudyPermitApplicationPrimaryApplicantDependentDetails);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
            {
                foreach (var PentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                {
                    busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                    lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetBus(PentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(lbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.Count > 0)
            {
                foreach (var PentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
                {
                    busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji();
                    lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetBus(PentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(lbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Count > 0)
            {
                foreach (var PentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
                {
                    busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                    lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetBus(PentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Add(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                }
            }

            this.ientResidentialAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentStudyPermitApplicationPrimaryApplicantDetail.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentStudyPermitApplicationPrimaryApplicantDetail.IentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.IntendedFijiResidentialAddressId != null)
            {
                this.ientIntendedResidentialAddress = aentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress;
            }

            this.ibusStudyPermitApplicationCharactorDeclarationComments = new busStudyPermitApplicationCharactorDeclarationComments();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationCharactorDeclarationComments != null)
            {
                this.ibusStudyPermitApplicationCharactorDeclarationComments.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationCharactorDeclarationComments);
            }


            this.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails = new busStudyPermitApplicationPrimaryApplicantInstitutionDetails();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationCharactorDeclarationComments != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantInstitutionDetails);
            }


            this.ibusStudyPermitApplicationPrimaryApplicantOtherPassports = new busStudyPermitApplicationPrimaryApplicantOtherPassports();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantOtherPassports != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantOtherPassports.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantOtherPassports);
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationTermsAndConditions != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationTermsAndConditions.Count > 0)
            {
                foreach (var lentStudyPermitApplicationTermsAndConditions in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationTermsAndConditions)
                {
                    busStudyPermitApplicationTermsAndConditions lbusStudyPermitApplicationTermsAndConditions = new busStudyPermitApplicationTermsAndConditions();
                    lbusStudyPermitApplicationTermsAndConditions.GetBus(lentStudyPermitApplicationTermsAndConditions);
                    this.ilstbusStudyPermitApplicationTermsAndConditions.Add(lbusStudyPermitApplicationTermsAndConditions);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PstentStudyPermitApplicationDeclaration != null && aentStudyPermitApplicationPrimaryApplicantDetail.PstentStudyPermitApplicationDeclaration.Count > 0)
            {
                foreach (var LentStudyPermitApplicationDeclaration in aentStudyPermitApplicationPrimaryApplicantDetail.PstentStudyPermitApplicationDeclaration)
                {
                    busStudyPermitApplicationDeclaration lbusStudyPermitApplicationDeclaration = new busStudyPermitApplicationDeclaration();
                    lbusStudyPermitApplicationDeclaration.GetBus(LentStudyPermitApplicationDeclaration);
                    this.ilstbusStudyPermitApplicationDeclaration.Add(lbusStudyPermitApplicationDeclaration);
                }
            }

            if (aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (var lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails in aentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                    lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    this.ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                }
            }

           
            this.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = new busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies);
            }

            this.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = new busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
            if (aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.GetBus(aentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies);
            }

        }
        public entStudyPermitApplicationPrimaryApplicantDetail GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantDetail lentStudyPermitApplicationPrimaryApplicantDetail = new entStudyPermitApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantDetail);

            if (this.ilstbusStudyPermitApplicationCharactorDeclaration != null && this.ilstbusStudyPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busStudyPermitApplicationCharactorDeclaration obj in this.ilstbusStudyPermitApplicationCharactorDeclaration)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }


            if (this.ilstbusStudyPermitApplicationDeclaration != null && this.ilstbusStudyPermitApplicationDeclaration.Count > 0)
            {
                foreach (busStudyPermitApplicationDeclaration obj in this.ilstbusStudyPermitApplicationDeclaration)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PstentStudyPermitApplicationDeclaration.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationTermsAndConditions != null && this.ilstbusStudyPermitApplicationTermsAndConditions.Count > 0)
            {
                foreach (busStudyPermitApplicationTermsAndConditions obj in this.ilstbusStudyPermitApplicationTermsAndConditions)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationTermsAndConditions.Add(obj.GetProto());
                }
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.IentPostalAddress = this.ientPostalAddress;
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }



            if (this.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && this.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantContactDetailInFiji obj in this.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails != null && this.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantDependentDetails obj in this.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDependentDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && this.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication obj in this.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && this.ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji obj in this.ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(obj.GetProto());
                }
            }

            if (this.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades != null && this.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade obj in this.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Add(obj.GetProto());
                }
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationCharactorDeclarationComments = new entStudyPermitApplicationCharactorDeclarationComments();
            if (this.ibusStudyPermitApplicationCharactorDeclarationComments != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationCharactorDeclarationComments = this.ibusStudyPermitApplicationCharactorDeclarationComments.GetProto();
            }


            lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantInstitutionDetails = new entStudyPermitApplicationPrimaryApplicantInstitutionDetails();
            if (this.ibusStudyPermitApplicationCharactorDeclarationComments != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantInstitutionDetails = this.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.GetProto();
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantOtherPassports = new entStudyPermitApplicationPrimaryApplicantOtherPassports();
            if (this.ibusStudyPermitApplicationCharactorDeclarationComments != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantOtherPassports = this.ibusStudyPermitApplicationPrimaryApplicantOtherPassports.GetProto();
            }


            if (this.ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && this.ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails obj in this.ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    lentStudyPermitApplicationPrimaryApplicantDetail.PlstentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(obj.GetProto());
                }
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = new entStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
            if (this.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = this.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.GetProto();
            }

            lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = new entStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
            if (this.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetail.PentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = this.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.GetProto();
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantDetail);
            return lentStudyPermitApplicationPrimaryApplicantDetail;
        }
    }
}
