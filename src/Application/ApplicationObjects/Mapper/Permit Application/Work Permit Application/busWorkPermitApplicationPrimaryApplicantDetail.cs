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
    public partial class busWorkPermitApplicationPrimaryApplicantDetail
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantDetail aentWorkPermitApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail, this.idoBase);

            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDocuments != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (var lWorkPermitApplicationDocuments in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDocuments)
                {
                    busWorkPermitApplicationDocuments lbusWorkPermitApplicationPrimaryApplicantDetail = new busWorkPermitApplicationDocuments();
                    lbusWorkPermitApplicationPrimaryApplicantDetail.GetBus(lWorkPermitApplicationDocuments);
                    this.ilstbusWorkPermitApplicationDocuments.Add(lbusWorkPermitApplicationPrimaryApplicantDetail);
                }
            }
            this.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports = new busWorkPermitApplicationPrimaryApplicantPreviousPassports();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPreviousPassports != null)
            {
             
                this.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPreviousPassports);
            }
            this.ibusWorkPermitApplicationPrimaryApplicantOtherPassports = new busWorkPermitApplicationPrimaryApplicantOtherPassports();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantOtherPassports != null)
            {
             
                this.ibusWorkPermitApplicationPrimaryApplicantOtherPassports.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantOtherPassports);
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
                {
                    busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail();
                    lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.GetBus(lPentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.Add(lbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail);
                }
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
                {
                    busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
                    lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.GetBus(lPentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.Add(lbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail);
                }
            }

            this.ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail = new busWorkPermitApplicationPrimaryApplicantShareHoldingDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantShareHoldingDetail != null)
            {

                this.ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantShareHoldingDetail);
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationPrimaryApplicantDependentsDetail in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail)
                {
                    busWorkPermitApplicationPrimaryApplicantDependentsDetail lbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
                    lbusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetBus(lPentWorkPermitApplicationPrimaryApplicantDependentsDetail);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusWorkPermitApplicationPrimaryApplicantDependentsDetail);
                }
            }
            this.ibusWorkPermitApplicationAuthorisedRecipientDetail = new busWorkPermitApplicationAuthorisedRecipientDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationAuthorisedRecipientDetail != null)
            {

                this.ibusWorkPermitApplicationAuthorisedRecipientDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationAuthorisedRecipientDetail);
            }
            this.ibusWorkPermitApplicationEmployerDetail = new busWorkPermitApplicationEmployerDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployerDetail != null)
            {

                this.ibusWorkPermitApplicationEmployerDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployerDetail);
            }
            this.ibusWorkPermitApplicationPrimaryApplicantPositionDetail = new busWorkPermitApplicationPrimaryApplicantPositionDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPositionDetail != null)
            {

                this.ibusWorkPermitApplicationPrimaryApplicantPositionDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPositionDetail);
            }
            this.ibusWorkPermitApplicationEmployeeContractDetail = new busWorkPermitApplicationEmployeeContractDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeContractDetail != null)
            {

                this.ibusWorkPermitApplicationEmployeeContractDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeContractDetail);
            }
            this.ibusWorkPermitApplicationEmployeeDeclarationSummary = new busWorkPermitApplicationEmployeeDeclarationSummary();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeDeclarationSummary != null)
            {

                this.ibusWorkPermitApplicationEmployeeDeclarationSummary.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeDeclarationSummary);
            }
            this.ibusWorkPermitApplicationPersonCurrentEmployment = new busWorkPermitApplicationPersonCurrentEmployment();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPersonCurrentEmployement != null)
            {

                this.ibusWorkPermitApplicationPersonCurrentEmployment.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPersonCurrentEmployement);
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonPreviousEmployment != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonPreviousEmployment.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPersonPreviousEmployment in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonPreviousEmployment)
                {
                    busWorkPermitApplicationPersonPreviousEmployment lbusWorkPermitApplicationPersonPreviousEmployment = new busWorkPermitApplicationPersonPreviousEmployment();
                    lbusWorkPermitApplicationPersonPreviousEmployment.GetBus(lentWorkPermitApplicationPersonPreviousEmployment);
                    this.ilstbusWorkPermitApplicationPersonPreviousEmployment.Add(lbusWorkPermitApplicationPersonPreviousEmployment);
                }
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonEducationDetails != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonEducationDetails.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPersonEducationDetails in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonEducationDetails)
                {
                    busWorkPermitApplicationPersonEducationDetails lbusWorkPermitApplicationPersonEducationDetails = new busWorkPermitApplicationPersonEducationDetails();
                    lbusWorkPermitApplicationPersonEducationDetails.GetBus(lentWorkPermitApplicationPersonEducationDetails);
                    this.ilstbusWorkPermitApplicationPersonEducationDetails.Add(lbusWorkPermitApplicationPersonEducationDetails);
                }
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
                {
                    busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
                    lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.GetBus(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.Add(lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail);
                }
            }

            this.ientResidentialAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentWorkPermitApplicationPrimaryApplicantDetail.PentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentPostalAddress != null)
            {
                this.ientPostalAddress = aentWorkPermitApplicationPrimaryApplicantDetail.PentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress != null)
            {
                this.ientIntendedResidentialAddress = aentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress;
            }
            this.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = new busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
            {

                this.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            }
            this.ibusWorkPermitApplicationDeclarationComment = new busWorkPermitApplicationDeclarationComment();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationDeclarationComment != null)
            {

                this.ibusWorkPermitApplicationDeclarationComment.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationDeclarationComment);
            }

            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationCharactorDeclaration != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationCharactorDeclaration)
                {
                    busWorkPermitApplicationCharactorDeclaration lbusWorkPermitApplicationCharactorDeclaration = new busWorkPermitApplicationCharactorDeclaration();
                    lbusWorkPermitApplicationCharactorDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration.Add(lbusWorkPermitApplicationCharactorDeclaration);
                }
            }
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDeclaration != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDeclaration)
                {
                    busWorkPermitApplicationDeclaration lbusWorkPermitApplicationDeclaration = new busWorkPermitApplicationDeclaration();
                    lbusWorkPermitApplicationDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstbusWorkPermitApplicationDeclaration.Add(lbusWorkPermitApplicationDeclaration);
                }
            }
            this.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail = new busWorkPermitApplicationPrimaryApplicantDependentsDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantDependentsDetail != null)
            {

                this.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantDependentsDetail);
            }

            this.ibusWorkPermitApplicationOverseasEmployerDetail = new busWorkPermitApplicationOverseasEmployerDetail();
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationOverseasEmployerDetail != null)
            {

                this.ibusWorkPermitApplicationOverseasEmployerDetail.GetBus(aentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationOverseasEmployerDetail);
            }


            //Applicant Qualification & Experience
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantQualification != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantQualification.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPrimaryApplicantQualification in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantQualification)
                {
                    busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification = new busWorkPermitApplicationPrimaryApplicantQualification();
                    lbusWorkPermitApplicationPrimaryApplicantQualification.GetBus(lentWorkPermitApplicationPrimaryApplicantQualification);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantQualification.Add(lbusWorkPermitApplicationPrimaryApplicantQualification);
                }
            }


            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantExperience != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantExperience.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPrimaryApplicantExperience in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantExperience)
                {
                    busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience = new busWorkPermitApplicationPrimaryApplicantExperience();
                    lbusWorkPermitApplicationPrimaryApplicantExperience.GetBus(lentWorkPermitApplicationPrimaryApplicantExperience);
                    this.ilstbusWorkPermitApplicationPrimaryApplicantExperience.Add(lbusWorkPermitApplicationPrimaryApplicantExperience);
                }
            }

            //Required Qualification & experience
            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredQualification != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredQualification.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPrimaryApplicantQualification in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredQualification)
                {
                    busWorkPermitApplicationPrimaryApplicantQualification lbusWorkPermitApplicationPrimaryApplicantQualification = new busWorkPermitApplicationPrimaryApplicantQualification();
                    lbusWorkPermitApplicationPrimaryApplicantQualification.GetBus(lentWorkPermitApplicationPrimaryApplicantQualification);
                    this.ilstbusWorkPermitApplicationRequiredQualification.Add(lbusWorkPermitApplicationPrimaryApplicantQualification);
                }
            }


            if (aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredExperience != null && aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredExperience.Count > 0)
            {
                foreach (var lentWorkPermitApplicationPrimaryApplicantExperience in aentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredExperience)
                {
                    busWorkPermitApplicationPrimaryApplicantExperience lbusWorkPermitApplicationPrimaryApplicantExperience = new busWorkPermitApplicationPrimaryApplicantExperience();
                    lbusWorkPermitApplicationPrimaryApplicantExperience.GetBus(lentWorkPermitApplicationPrimaryApplicantExperience);
                    this.ilstbusWorkPermitApplicationRequiredExperience.Add(lbusWorkPermitApplicationPrimaryApplicantExperience);
                }
            }




        }
        public entWorkPermitApplicationPrimaryApplicantDetail GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantDetail lentWorkPermitApplicationPrimaryApplicantDetail = new entWorkPermitApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantDetail);

            if (this.ilstbusWorkPermitApplicationDocuments != null && this.ilstbusWorkPermitApplicationDocuments.Count > 0)
            {
                foreach (busWorkPermitApplicationDocuments obj in this.ilstbusWorkPermitApplicationDocuments)
                {
                    if(obj != null)
                    {
                        lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDocuments.Add(obj.GetProto());
                    }        
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPreviousPassports = new entWorkPermitApplicationPrimaryApplicantPreviousPassports();
            if (this.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPreviousPassports = this.ibusWorkPermitApplicationPrimaryApplicantPreviousPassports.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantDependentsDetail = new entWorkPermitApplicationPrimaryApplicantDependentsDetail();
            if (this.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantDependentsDetail = this.ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantOtherPassports = new entWorkPermitApplicationPrimaryApplicantOtherPassports();
            if (this.ibusWorkPermitApplicationPrimaryApplicantOtherPassports != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantOtherPassports = this.ibusWorkPermitApplicationPrimaryApplicantOtherPassports.GetProto();
            }
            if (this.ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail != null && this.ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail obj in this.ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.Add(obj.GetProto());
                }
            }
            if (this.ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail != null && this.ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail obj in this.ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantShareHoldingDetail = new entWorkPermitApplicationPrimaryApplicantShareHoldingDetail();
            if (this.ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantShareHoldingDetail = this.ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail.GetProto();
            }
            if (this.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && this.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantDependentsDetail obj in this.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationAuthorisedRecipientDetail = new entWorkPermitApplicationAuthorisedRecipientDetail();
            if (this.ibusWorkPermitApplicationAuthorisedRecipientDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationAuthorisedRecipientDetail = this.ibusWorkPermitApplicationAuthorisedRecipientDetail.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployerDetail = new entWorkPermitApplicationEmployerDetail();
            if (this.ibusWorkPermitApplicationEmployerDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployerDetail = this.ibusWorkPermitApplicationEmployerDetail.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPositionDetail = new entWorkPermitApplicationPrimaryApplicantPositionDetail();
            if (this.ibusWorkPermitApplicationPrimaryApplicantPositionDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPrimaryApplicantPositionDetail = this.ibusWorkPermitApplicationPrimaryApplicantPositionDetail.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeContractDetail = new entWorkPermitApplicationEmployeeContractDetail();
            if (this.ibusWorkPermitApplicationEmployeeContractDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeContractDetail = this.ibusWorkPermitApplicationEmployeeContractDetail.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeDeclarationSummary = new entWorkPermitApplicationEmployeeDeclarationSummary();
            if (this.ibusWorkPermitApplicationEmployeeDeclarationSummary != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationEmployeeDeclarationSummary = this.ibusWorkPermitApplicationEmployeeDeclarationSummary.GetProto();
            }
            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPersonCurrentEmployement = new entWorkPermitApplicationPersonCurrentEmployement();
            if (this.ibusWorkPermitApplicationPersonCurrentEmployment != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationPersonCurrentEmployement = this.ibusWorkPermitApplicationPersonCurrentEmployment.GetProto();
            }
            if (this.ilstbusWorkPermitApplicationPersonPreviousEmployment != null && this.ilstbusWorkPermitApplicationPersonPreviousEmployment.Count > 0)
            {
                foreach (busWorkPermitApplicationPersonPreviousEmployment obj in this.ilstbusWorkPermitApplicationPersonPreviousEmployment)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonPreviousEmployment.Add(obj.GetProto());
                }
            }
            if (this.ilstbusWorkPermitApplicationPersonEducationDetails != null && this.ilstbusWorkPermitApplicationPersonEducationDetails.Count > 0)
            {
                foreach (busWorkPermitApplicationPersonEducationDetails obj in this.ilstbusWorkPermitApplicationPersonEducationDetails)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPersonEducationDetails.Add(obj.GetProto());
                }
            }
            if (this.ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail != null && this.ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail obj in this.ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentResidentialAddress = this.ientResidentialAddress;
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentPostalAddress = this.ientPostalAddress;
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationDeclarationComment = new entWorkPermitApplicationDeclarationComment();
            if (this.ibusWorkPermitApplicationDeclarationComment != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationDeclarationComment = this.ibusWorkPermitApplicationDeclarationComment.GetProto();
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = new entWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            if (this.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.IentWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = this.ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment.GetProto();
            }

            if (this.ilstbusWorkPermitApplicationDeclaration != null && this.ilstbusWorkPermitApplicationDeclaration.Count > 0)
            {
                foreach (busWorkPermitApplicationDeclaration obj in this.ilstbusWorkPermitApplicationDeclaration)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationDeclaration.Add(obj.GetProto());
                }
            }
            if (this.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration != null && this.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busWorkPermitApplicationCharactorDeclaration obj in this.ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }

            lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationOverseasEmployerDetail = new entWorkPermitApplicationOverseasEmployerDetail();
            if (this.ibusWorkPermitApplicationOverseasEmployerDetail != null)
            {
                lentWorkPermitApplicationPrimaryApplicantDetail.PentWorkPermitApplicationOverseasEmployerDetail = this.ibusWorkPermitApplicationOverseasEmployerDetail.GetProto();
            }


            //Applicant Qualification & Experience
            if (this.ilstbusWorkPermitApplicationPrimaryApplicantQualification != null && this.ilstbusWorkPermitApplicationPrimaryApplicantQualification.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantQualification obj in this.ilstbusWorkPermitApplicationPrimaryApplicantQualification)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantQualification.Add(obj.GetProto());
                }
            }

            if (this.ilstbusWorkPermitApplicationPrimaryApplicantExperience != null && this.ilstbusWorkPermitApplicationPrimaryApplicantExperience.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantExperience obj in this.ilstbusWorkPermitApplicationPrimaryApplicantExperience)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationPrimaryApplicantExperience.Add(obj.GetProto());
                }
            }

            //Required Qualification & Experience
            if (this.ilstbusWorkPermitApplicationRequiredQualification != null && this.ilstbusWorkPermitApplicationRequiredQualification.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantQualification obj in this.ilstbusWorkPermitApplicationRequiredQualification)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredQualification.Add(obj.GetProto());
                }
            }

            if (this.ilstbusWorkPermitApplicationRequiredExperience != null && this.ilstbusWorkPermitApplicationRequiredExperience.Count > 0)
            {
                foreach (busWorkPermitApplicationPrimaryApplicantExperience obj in this.ilstbusWorkPermitApplicationRequiredExperience)
                {
                    lentWorkPermitApplicationPrimaryApplicantDetail.PlstentWorkPermitApplicationRequiredExperience.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantDetail);
            return lentWorkPermitApplicationPrimaryApplicantDetail;
        }
    }
}
