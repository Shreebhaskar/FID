using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{

    public partial class busExemptionApplicationPrimaryApplicantDetail
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantDetail aentExemptionApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantDetail, this.idoBase);
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDocuments != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDocuments.Count > 0)
            {
                foreach (var lExemptionApplicationDocuments in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationPrimaryApplicantDetail.GetBus(lExemptionApplicationDocuments);
                    this.ilstbusExemptionApplicationDocuments.Add(lbusExemptionApplicationPrimaryApplicantDetail);
                }
            }
            this.ibusExemptionApplicationPrimaryApplicantPreviousPassports = new busExemptionApplicationPrimaryApplicantPreviousPassports();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantPreviousPassports != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantPreviousPassports.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantPreviousPassports);
            }
            this.ibusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantOtherPassports != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantOtherPassports.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantOtherPassports);
            }

           
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantSpouseResidentialDetail != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.Count > 0)
            {
                foreach (var lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
                {
                    busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new busExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
                    lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.GetBus(lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
                    this.ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.Add(lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail);
                }
            }

            this.ientResidentialAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentExemptionApplicationPrimaryApplicantDetail.PentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentPostalAddress != null)
            {
                this.ientPostalAddress = aentExemptionApplicationPrimaryApplicantDetail.PentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress != null)
            {
                this.ientIntendedResidentialAddress = aentExemptionApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentExemptionApplicationPrimaryApplicantDetail.PentIntendedPostalAddress;
            }
            
            this.ibusExemptionApplicationDeclarationComment = new busExemptionApplicationDeclarationComment();
            if (aentExemptionApplicationPrimaryApplicantDetail.IentExemptionApplicationDeclarationComment != null)
            {

                this.ibusExemptionApplicationDeclarationComment.GetBus(aentExemptionApplicationPrimaryApplicantDetail.IentExemptionApplicationDeclarationComment);
            }

            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationCharactorDeclaration != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationCharactorDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationCharactorDeclaration)
                {
                    busExemptionApplicationCharactorDeclaration lbusExemptionApplicationCharactorDeclaration = new busExemptionApplicationCharactorDeclaration();
                    lbusExemptionApplicationCharactorDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstbusExemptionApplicationCharactorDeclaration.Add(lbusExemptionApplicationCharactorDeclaration);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationGuardianDetailsInFiji != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationGuardianDetailsInFiji.Count > 0)
            {
                foreach (var lentExemptionApplicationGuardianDetailsInFiji in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationGuardianDetailsInFiji)
                {
                    busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
                    lbusExemptionApplicationGuardianDetailsInFiji.GetBus(lentExemptionApplicationGuardianDetailsInFiji);
                    this.ilstbusExemptionApplicationGuardianDetailsInFiji.Add(lbusExemptionApplicationGuardianDetailsInFiji);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationParentsDetailsInFiji != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationParentsDetailsInFiji.Count > 0)
            {
                foreach (var lentExemptionApplicationParentsDetailsInFiji in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationParentsDetailsInFiji)
                {
                    busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji = new busExemptionApplicationParentsDetailsInFiji();
                    lbusExemptionApplicationParentsDetailsInFiji.GetBus(lentExemptionApplicationParentsDetailsInFiji);
                    this.ilstbusExemptionApplicationParentsDetailsInFiji.Add(lbusExemptionApplicationParentsDetailsInFiji);
                }
            }
            this.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail = new busExemptionApplicationPrimaryApplicantFamilyMemberDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantFamilyMemberDetail != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantFamilyMemberDetail);
            }
            this.ibusExemptionApplicationAuthorizedPersonDetail = new busExemptionApplicationAuthorizedPersonDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAuthorizedPersonDetail != null)
            {

                this.ibusExemptionApplicationAuthorizedPersonDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAuthorizedPersonDetail);
            }
            this.ibusExemptionApplicationAssistingPersonDetail = new busExemptionApplicationAssistingPersonDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAssistingPersonDetail != null)
            {

                this.ibusExemptionApplicationAssistingPersonDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAssistingPersonDetail);
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDeclaration != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationParentsDetailsInFiji.Count > 0)
            {
                foreach (var lentExemptionApplicationDeclaration in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDeclaration)
                {
                    busExemptionApplicationDeclaration lbusExemptionApplicationDeclaration = new busExemptionApplicationDeclaration();
                    lbusExemptionApplicationDeclaration.GetBus(lentExemptionApplicationDeclaration);
                    this.ilstbusExemptionApplicationDeclaration.Add(lbusExemptionApplicationDeclaration);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantDependentsDetail != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (var lentExemptionApplicationPrimaryApplicantDependentsDetail in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantDependentsDetail)
                {
                    busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
                    lbusExemptionApplicationPrimaryApplicantDependentsDetail.GetBus(lentExemptionApplicationPrimaryApplicantDependentsDetail);
                    this.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail.Add(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                }
            }
            this.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail = new busExemptionApplicationPrimaryApplicantExemptedPersonDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantExemptedPersonDetail != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantExemptedPersonDetail);
            }
            this.ibusExemptionApplicationPrimaryApplicantEmploymentDetail = new busExemptionApplicationPrimaryApplicantEmploymentDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantEmploymentDetail != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantEmploymentDetail);
            }
            this.ibusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantDependentsDetail != null)
            {

                this.ibusExemptionApplicationPrimaryApplicantDependentsDetail.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantDependentsDetail);
            }
            this.ibusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji != null)
            {

                this.ibusExemptionApplicationGuardianDetailsInFiji.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji);
            }
            this.ibusExemptionApplicationDeclaration = new busExemptionApplicationDeclaration();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationDeclaration != null)
            {

                this.ibusExemptionApplicationDeclaration.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationDeclaration);
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationFamilyMemberDocuments != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationFamilyMemberDocuments.Count > 0)
            {
                foreach (var lExemptionApplicationDocuments in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationFamilyMemberDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationPrimaryApplicantDetail.GetBus(lExemptionApplicationDocuments);
                    this.ilstbusExemptionApplicationFijiCitizenParentDocuments.Add(lbusExemptionApplicationPrimaryApplicantDetail);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationAdditionalInfoDocuments != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationAdditionalInfoDocuments.Count > 0)
            {
                foreach (var lExemptionApplicationDocuments in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationAdditionalInfoDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationPrimaryApplicantDetail = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationPrimaryApplicantDetail.GetBus(lExemptionApplicationDocuments);
                    this.ilstbusExemptionApplicationAdditionalInfoDocuments.Add(lbusExemptionApplicationPrimaryApplicantDetail);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionFamilyLineageForPrincipalCitizenFamilyMember != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionFamilyLineageForPrincipalCitizenFamilyMember.Count > 0)
            {
                foreach (var lentExemptionFamilyLineageForPrincipalCitizenFamilyMember in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionFamilyLineageForPrincipalCitizenFamilyMember)
                {
                    busExemptionFamilyLineageForPrincipalCitizenFamilyMember lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new busExemptionFamilyLineageForPrincipalCitizenFamilyMember();
                    lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember.GetBus(lentExemptionFamilyLineageForPrincipalCitizenFamilyMember);
                    this.ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember.Add(lbusExemptionFamilyLineageForPrincipalCitizenFamilyMember);
                }
            }
            if (aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantOtherPassports != null && aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantOtherPassports.Count > 0)
            {
                foreach (var lentExemptionApplicationPrimaryApplicantOtherPassports in aentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantOtherPassports)
                {
                    busExemptionApplicationPrimaryApplicantOtherPassports lbusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
                    lbusExemptionApplicationPrimaryApplicantOtherPassports.GetBus(lentExemptionApplicationPrimaryApplicantOtherPassports);
                    this.ilstbusExemptionApplicationPrimaryApplicantOtherPassports.Add(lbusExemptionApplicationPrimaryApplicantOtherPassports);
                }
            }
            this.ibusExemptionApplicationCurrentPermitCancellationDocuments = new busExemptionApplicationDocuments();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationCurrentPermitCancellationDocuments != null)
            {

                this.ibusExemptionApplicationCurrentPermitCancellationDocuments.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationCurrentPermitCancellationDocuments);
            }
            this.ibusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionExistingPermitApplication != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionExistingPermitApplication.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionExistingPermitApplication);
            }
            this.ibusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            if (aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji != null)
            {
                //  entExemptionApplication aentExemptionApplication = new entExemptionApplication();
                this.ibusExemptionApplicationGuardianDetailsInFiji.GetBus(aentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji);
            }

        }
        public entExemptionApplicationPrimaryApplicantDetail GetProto()
        {
            entExemptionApplicationPrimaryApplicantDetail lentExemptionApplicationPrimaryApplicantDetail = new entExemptionApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantDetail);

            if (this.ilstbusExemptionApplicationDocuments != null && this.ilstbusExemptionApplicationDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDocuments.Add(obj.GetProto());
                }
            }

            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantPreviousPassports = new entExemptionApplicationPrimaryApplicantPreviousPassports();
            if (this.ibusExemptionApplicationPrimaryApplicantPreviousPassports != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantPreviousPassports = this.ibusExemptionApplicationPrimaryApplicantPreviousPassports.GetProto();
            }
            
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantOtherPassports = new entExemptionApplicationPrimaryApplicantOtherPassports();
            if (this.ibusExemptionApplicationPrimaryApplicantOtherPassports != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantOtherPassports = this.ibusExemptionApplicationPrimaryApplicantOtherPassports.GetProto();
            }
           
            if (this.ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail != null && this.ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.Count > 0)
            {
                foreach (busExemptionApplicationPrimaryApplicantSpouseResidentialDetail obj in this.ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantSpouseResidentialDetail.Add(obj.GetProto());
                }
            }

            lentExemptionApplicationPrimaryApplicantDetail.PentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentResidentialAddress = this.ientResidentialAddress;
            }

            lentExemptionApplicationPrimaryApplicantDetail.PentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentPostalAddress = this.ientPostalAddress;
            }

            lentExemptionApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentExemptionApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }

            lentExemptionApplicationPrimaryApplicantDetail.IentExemptionApplicationDeclarationComment = new entExemptionApplicationDeclarationComment();
            if (this.ibusExemptionApplicationDeclarationComment != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.IentExemptionApplicationDeclarationComment = this.ibusExemptionApplicationDeclarationComment.GetProto();
            }

            
            if (this.ilstbusExemptionApplicationCharactorDeclaration != null && this.ilstbusExemptionApplicationCharactorDeclaration.Count > 0)
            {
                foreach (busExemptionApplicationCharactorDeclaration obj in this.ilstbusExemptionApplicationCharactorDeclaration)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationCharactorDeclaration.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionApplicationGuardianDetailsInFiji != null && this.ilstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
            {
                foreach (busExemptionApplicationGuardianDetailsInFiji obj in this.ilstbusExemptionApplicationGuardianDetailsInFiji)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationGuardianDetailsInFiji.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionApplicationParentsDetailsInFiji != null && this.ilstbusExemptionApplicationParentsDetailsInFiji.Count > 0)
            {
                foreach (busExemptionApplicationParentsDetailsInFiji obj in this.ilstbusExemptionApplicationParentsDetailsInFiji)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationParentsDetailsInFiji.Add(obj.GetProto());
                }
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantFamilyMemberDetail = new entExemptionApplicationPrimaryApplicantFamilyMemberDetail();
            if (this.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantFamilyMemberDetail = this.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.GetProto();
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAuthorizedPersonDetail = new entExemptionApplicationAuthorizedPersonDetail();
            if (this.ibusExemptionApplicationAuthorizedPersonDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAuthorizedPersonDetail = this.ibusExemptionApplicationAuthorizedPersonDetail.GetProto();
            }
            
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAssistingPersonDetail = new entExemptionApplicationAssistingPersonDetail();
            if (this.ibusExemptionApplicationAssistingPersonDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationAssistingPersonDetail = this.ibusExemptionApplicationAssistingPersonDetail.GetProto();
            }
            if (this.ilstbusExemptionApplicationDeclaration != null && this.ilstbusExemptionApplicationDeclaration.Count > 0)
            {
                foreach (busExemptionApplicationDeclaration obj in this.ilstbusExemptionApplicationDeclaration)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationDeclaration.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && this.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (busExemptionApplicationPrimaryApplicantDependentsDetail obj in this.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                }
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantExemptedPersonDetail = new entExemptionApplicationPrimaryApplicantExemptedPersonDetail();
            if (this.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantExemptedPersonDetail = this.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.GetProto();
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantEmploymentDetail = new entExemptionApplicationPrimaryApplicantEmploymentDetail();
            if (this.ibusExemptionApplicationPrimaryApplicantEmploymentDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantEmploymentDetail = this.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.GetProto();
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantDependentsDetail = new entExemptionApplicationPrimaryApplicantDependentsDetail();
            if (this.ibusExemptionApplicationPrimaryApplicantDependentsDetail != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationPrimaryApplicantDependentsDetail = this.ibusExemptionApplicationPrimaryApplicantDependentsDetail.GetProto();
            }
          
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationDeclaration = new entExemptionApplicationDeclaration();
            if (this.ibusExemptionApplicationDeclaration != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationDeclaration = this.ibusExemptionApplicationDeclaration.GetProto();
            }
            if (this.ilstbusExemptionApplicationFijiCitizenParentDocuments != null && this.ilstbusExemptionApplicationFijiCitizenParentDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationFijiCitizenParentDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationFamilyMemberDocuments.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionApplicationAdditionalInfoDocuments != null && this.ilstbusExemptionApplicationAdditionalInfoDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationAdditionalInfoDocuments)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationAdditionalInfoDocuments.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember != null && this.ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember.Count > 0)
            {
                foreach (busExemptionFamilyLineageForPrincipalCitizenFamilyMember obj in this.ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionFamilyLineageForPrincipalCitizenFamilyMember.Add(obj.GetProto());
                }
            }
            if (this.ilstbusExemptionApplicationPrimaryApplicantOtherPassports != null && this.ilstbusExemptionApplicationPrimaryApplicantOtherPassports.Count > 0)
            {
                foreach (busExemptionApplicationPrimaryApplicantOtherPassports obj in this.ilstbusExemptionApplicationPrimaryApplicantOtherPassports)
                {
                    lentExemptionApplicationPrimaryApplicantDetail.PlstentExemptionApplicationPrimaryApplicantOtherPassports.Add(obj.GetProto());
                }
            }
            lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationCurrentPermitCancellationDocuments = new entExemptionApplicationDocuments();
            if (this.ibusExemptionApplicationCurrentPermitCancellationDocuments != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationCurrentPermitCancellationDocuments = this.ibusExemptionApplicationCurrentPermitCancellationDocuments.GetProto();
            }
            if (this.ibusExemptionExistingPermitApplication != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionExistingPermitApplication = new entExemptionExistingPermitApplication();
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionExistingPermitApplication = this.ibusExemptionExistingPermitApplication.GetProto();
            }
            else
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionExistingPermitApplication = new entExemptionExistingPermitApplication();
            }
            if (this.ibusExemptionApplicationGuardianDetailsInFiji != null)
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji = this.ibusExemptionApplicationGuardianDetailsInFiji.GetProto();
            }
            else
            {
                lentExemptionApplicationPrimaryApplicantDetail.PentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantDetail);
            return lentExemptionApplicationPrimaryApplicantDetail;
        }
    }
}
