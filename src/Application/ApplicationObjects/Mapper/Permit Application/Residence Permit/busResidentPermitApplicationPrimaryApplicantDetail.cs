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

    public partial class busResidentPermitApplicationPrimaryApplicantDetail
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantDetail aentResidentPermitApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail, this.idoBase);
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationCharactorDeclaration != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentResidentPermitApplicationCharactorDeclaration in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationCharactorDeclaration)
                {
                    busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration = new busResidentPermitApplicationCharactorDeclaration();
                    lbusResidentPermitApplicationCharactorDeclaration.GetBus(lentResidentPermitApplicationCharactorDeclaration);
                    this.ilstbusResidentPermitApplicationCharactorDeclaration.Add(lbusResidentPermitApplicationCharactorDeclaration);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (var PentResidentPermitApplicationPrimaryApplicantContactDetailInFiji in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
                {
                    busResidentPermitApplicationPrimaryApplicantContactDetailInFiji lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new busResidentPermitApplicationPrimaryApplicantContactDetailInFiji();
                    lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.GetBus(PentResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Add(lbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
            {
                foreach (var PentResidentPermitApplicationPrimaryApplicantDependentDetails in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails)
                {
                    busResidentPermitApplicationPrimaryApplicantDependentDetails lbusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
                    lbusResidentPermitApplicationPrimaryApplicantDependentDetails.GetBus(PentResidentPermitApplicationPrimaryApplicantDependentDetails);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Add(lbusResidentPermitApplicationPrimaryApplicantDependentDetails);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
            {
                foreach (var PentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                {
                    busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication();
                    lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.GetBus(PentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(lbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.Count > 0)
            {
                foreach (var PentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
                {
                    busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji();
                    lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.GetBus(PentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(lbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Count > 0)
            {
                foreach (var PentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
                {
                    busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
                    lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetBus(PentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Add(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
                }
            }

            this.ientResidentialAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentResidentPermitApplicationPrimaryApplicantDetail.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentResidentPermitApplicationPrimaryApplicantDetail.IentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.IntendedFijiResidentialAddressId != null)
            {
                this.ientIntendedResidentialAddress = aentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress;
            }

            this.ibusResidentPermitApplicationCharactorDeclarationComments = new busResidentPermitApplicationCharactorDeclarationComments();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationCharactorDeclarationComments != null)
            {
                this.ibusResidentPermitApplicationCharactorDeclarationComments.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationCharactorDeclarationComments);
            }          
            this.ibusResidentPermitApplicationPrimaryApplicantOtherPassports = new busResidentPermitApplicationPrimaryApplicantOtherPassports();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantOtherPassports != null)
            {
                this.ibusResidentPermitApplicationPrimaryApplicantOtherPassports.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantOtherPassports);
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationTermsAndConditions != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationTermsAndConditions.Count > 0)
            {
                foreach (var lentResidentPermitApplicationTermsAndConditions in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationTermsAndConditions)
                {
                    busResidentPermitApplicationTermsAndConditions lbusResidentPermitApplicationTermsAndConditions = new busResidentPermitApplicationTermsAndConditions();
                    lbusResidentPermitApplicationTermsAndConditions.GetBus(lentResidentPermitApplicationTermsAndConditions);
                    this.ilstbusResidentPermitApplicationTermsAndConditions.Add(lbusResidentPermitApplicationTermsAndConditions);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PstentResidentPermitApplicationDeclaration != null && aentResidentPermitApplicationPrimaryApplicantDetail.PstentResidentPermitApplicationDeclaration.Count > 0)
            {
                foreach (var LentResidentPermitApplicationDeclaration in aentResidentPermitApplicationPrimaryApplicantDetail.PstentResidentPermitApplicationDeclaration)
                {
                    busResidentPermitApplicationDeclaration lbusResidentPermitApplicationDeclaration = new busResidentPermitApplicationDeclaration();
                    lbusResidentPermitApplicationDeclaration.GetBus(LentResidentPermitApplicationDeclaration);
                    this.ilstbusResidentPermitApplicationDeclaration.Add(lbusResidentPermitApplicationDeclaration);
                }
            }

            this.ibusResidentPermitApplicationPrimaryApplicantDependentDetails = new busResidentPermitApplicationPrimaryApplicantDependentDetails();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDependentDetails != null)
            {
                this.ibusResidentPermitApplicationPrimaryApplicantDependentDetails.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDependentDetails);
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.Count > 0)
            {
                foreach (var lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
                {
                    busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();
                    lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.GetBus(lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.Add(lbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails);
                }
            }


            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.Count > 0)
            {
                foreach (var LentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
                {
                    busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji();
                    lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.GetBus(LentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.Add(lbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji);
                }
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.Count > 0)
            {
                foreach (var lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
                {
                    busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji();
                    lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.GetBus(lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
                    this.ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.Add(lbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji);
                }
            }

            this.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = new busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji != null)
            {
                this.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji);
            }

            this.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = new busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();
            if (aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails != null)
            {
                this.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.GetBus(aentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails);
            }

            if (aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (var lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails in aentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails();
                    lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.GetBus(lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                    this.ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(lbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails);
                }
            }
        }

        public entResidentPermitApplicationPrimaryApplicantDetail GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantDetail lentResidentPermitApplicationPrimaryApplicantDetail = new entResidentPermitApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantDetail);

            if (this.ilstbusResidentPermitApplicationCharactorDeclaration != null && this.ilstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busResidentPermitApplicationCharactorDeclaration obj in this.ilstbusResidentPermitApplicationCharactorDeclaration)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }


            if (this.ilstbusResidentPermitApplicationDeclaration != null && this.ilstbusResidentPermitApplicationDeclaration.Count > 0)
            {
                foreach (busResidentPermitApplicationDeclaration obj in this.ilstbusResidentPermitApplicationDeclaration)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PstentResidentPermitApplicationDeclaration.Add(obj.GetProto());
                }
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.IentPostalAddress = this.ientPostalAddress;
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.IentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }



            if (this.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && this.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantContactDetailInFiji obj in this.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null && this.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantDependentDetails obj in this.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDependentDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && this.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication obj in this.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && this.ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji obj in this.ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.Add(obj.GetProto());
                }
            }
            if (this.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades != null && this.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade obj in this.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Add(obj.GetProto());
                }
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationCharactorDeclarationComments = new entResidentPermitApplicationCharactorDeclarationComments();
            if (this.ibusResidentPermitApplicationCharactorDeclarationComments != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationCharactorDeclarationComments = this.ibusResidentPermitApplicationCharactorDeclarationComments.GetProto();
            }
            lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantOtherPassports = new entResidentPermitApplicationPrimaryApplicantOtherPassports();
            if (this.ibusResidentPermitApplicationCharactorDeclarationComments != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantOtherPassports = this.ibusResidentPermitApplicationPrimaryApplicantOtherPassports.GetProto();
            }

            if (this.ilstbusResidentPermitApplicationTermsAndConditions != null && this.ilstbusResidentPermitApplicationTermsAndConditions.Count > 0)
            {
                foreach (busResidentPermitApplicationTermsAndConditions obj in this.ilstbusResidentPermitApplicationTermsAndConditions)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationTermsAndConditions.Add(obj.GetProto());
                }
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDependentDetails = new entResidentPermitApplicationPrimaryApplicantDependentDetails();
            if (this.ibusResidentPermitApplicationPrimaryApplicantDependentDetails != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDependentDetails = this.ibusResidentPermitApplicationPrimaryApplicantDependentDetails.GetProto();
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails != null && this.ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails obj in this.ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji != null && this.ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji obj in this.ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji != null && this.ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji obj in this.ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.Add(obj.GetProto());
                }
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = new entResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();
            if (this.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = this.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.GetProto();
            }

            lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = new entResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();
            if (this.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji != null)
            {
                lentResidentPermitApplicationPrimaryApplicantDetail.PentResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = this.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.GetProto();
            }

            if (this.ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && this.ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.Count > 0)
            {
                foreach (busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails obj in this.ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.Add(obj.GetProto());
                }
            }

            if (this.ilstbusResidentPermitApplicationDocuments != null && this.ilstbusResidentPermitApplicationDocuments.Count > 0)
            {
                foreach (busResidentPermitApplicationDocuments obj in this.ilstbusResidentPermitApplicationDocuments)
                {
                    lentResidentPermitApplicationPrimaryApplicantDetail.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantDetail);
            return lentResidentPermitApplicationPrimaryApplicantDetail;
        }
    }
}
