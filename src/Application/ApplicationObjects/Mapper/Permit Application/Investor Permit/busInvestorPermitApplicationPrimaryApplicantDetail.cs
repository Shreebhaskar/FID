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
    public partial class busInvestorPermitApplicationPrimaryApplicantDetail
    {
        public void GetBus(entInvestorPermitApplicationPrimaryApplicantDetail aentInvestorPermitApplicationPrimaryApplicantDetail)
        {
            Mapper.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail, this.idoBase);

            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDocuments != null && aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (var lInvestorPermitApplicationDocuments in aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDocuments)
                {
                    busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationPrimaryApplicantDetail = new busInvestorPermitApplicationDocuments();
                    lbusInvestorPermitApplicationPrimaryApplicantDetail.GetBus(lInvestorPermitApplicationDocuments);
                    this.ilstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationPrimaryApplicantDetail);
                }
            }
            this.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports = new busInvestorPermitApplicationPrimaryApplicantPreviousPassports();
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantPreviousPassports != null)
            {

                this.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantPreviousPassports);
            }
            this.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports = new busInvestorPermitApplicationPrimaryApplicantOtherPassports();
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantOtherPassports != null)
            {

                this.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantOtherPassports);
            }
           

           
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (var lPentInvestorPermitApplicationPrimaryApplicantDependentsDetail in aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                {
                    busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
                    lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetBus(lPentInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                    this.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Add(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                }
            }
            this.ibusInvestorPermitApplicationAuthorizedPersonDetail = new busInvestorPermitApplicationAuthorizedPersonDetail();
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAuthorizedPersonDetail != null)
            {

                this.ibusInvestorPermitApplicationAuthorizedPersonDetail.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAuthorizedPersonDetail);
            }
            this.ibusInvestorPermitApplicationCompanyDetail = new busInvestorPermitApplicationCompanyDetail();
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationCompanyDetail != null)
            {

                this.ibusInvestorPermitApplicationCompanyDetail.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationCompanyDetail);
            }
            
            
            this.ibusInvestorPermitApplicationEmployeeDeclarationSummary = new busInvestorPermitApplicationEmployeeDeclarationSummary();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationEmployeeDeclarationSummary != null)
            {

                this.ibusInvestorPermitApplicationEmployeeDeclarationSummary.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationEmployeeDeclarationSummary);
            }
           
           

            this.ientResidentialAddress = new entAddress();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentInvestorPermitApplicationPrimaryApplicantDetail.PentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentPostalAddress != null)
            {
                this.ientPostalAddress = aentInvestorPermitApplicationPrimaryApplicantDetail.PentPostalAddress;
            }

            this.ientIntendedResidentialAddress = new entAddress();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress != null)
            {
                this.ientIntendedResidentialAddress = aentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress;
            }

            this.ientIntendedPostalAddress = new entAddress();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress != null)
            {
                this.ientIntendedPostalAddress = aentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress;
            }
            
            this.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = new busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
            {

                this.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment);
            }
            
            this.ibusInvestorPermitApplicationDeclarationComment = new busInvestorPermitApplicationDeclarationComment();
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationDeclarationComment != null)
            {

                this.ibusInvestorPermitApplicationDeclarationComment.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationDeclarationComment);
            }

            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationCharacterDeclaration != null && aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationCharacterDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationCharacterDeclaration)
                {
                    busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharactorDeclaration = new busInvestorPermitApplicationCharacterDeclaration();
                    lbusInvestorPermitApplicationCharactorDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstbusInvestorPermitApplicationCharacterDeclaration.Add(lbusInvestorPermitApplicationCharactorDeclaration);
                }
            }
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDeclaration != null && aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDeclaration.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDeclaration)
                {
                    busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationDeclaration = new busInvestorPermitApplicationDeclaration();
                    lbusInvestorPermitApplicationDeclaration.GetBus(lentCharcterdeclaration);
                    this.ilstbusInvestorPermitApplicationDeclaration.Add(lbusInvestorPermitApplicationDeclaration);
                }
            }

            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationShareHoldingStructureDetail != null && aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationShareHoldingStructureDetail.Count > 0)
            {
                foreach (var lentCharcterdeclaration in aentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationShareHoldingStructureDetail)
                {
                    busInvestorPermitApplicationShareHoldingStructureDetail lbusInvestorPermitApplicationShareHoldingStructureDetail = new busInvestorPermitApplicationShareHoldingStructureDetail();
                    lbusInvestorPermitApplicationShareHoldingStructureDetail.GetBus(lentCharcterdeclaration);
                    this.ilstbusInvestorPermitApplicationShareHoldingStructureDetail.Add(lbusInvestorPermitApplicationShareHoldingStructureDetail);
                }
            }


            this.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            
            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantDependentsDetail != null)
            {

                this.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantDependentsDetail);
            }

            this.ibusInvestorPermitApplicationAssistingPersonDetail = new busInvestorPermitApplicationAssistingPersonDetail();

            if (aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAssistingPersonDetail != null)
            {

                this.ibusInvestorPermitApplicationAssistingPersonDetail.GetBus(aentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAssistingPersonDetail);
            }
        }

        public entInvestorPermitApplicationPrimaryApplicantDetail GetProto()
        {
            entInvestorPermitApplicationPrimaryApplicantDetail lentInvestorPermitApplicationPrimaryApplicantDetail = new entInvestorPermitApplicationPrimaryApplicantDetail();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationPrimaryApplicantDetail);


            if (this.ilstbusInvestorPermitApplicationDocuments != null && this.ilstbusInvestorPermitApplicationDocuments.Count > 0)
            {
                foreach (busInvestorPermitApplicationDocuments obj in this.ilstbusInvestorPermitApplicationDocuments)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDocuments.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantPreviousPassports = new entInvestorPermitApplicationPrimaryApplicantPreviousPassports();
            if (this.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantPreviousPassports = this.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports.GetProto();
            }
            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantDependentsDetail = new entInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            if (this.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantDependentsDetail = this.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.GetProto();
            }
            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantOtherPassports = new entInvestorPermitApplicationPrimaryApplicantOtherPassports();
            if (this.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationPrimaryApplicantOtherPassports = this.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.GetProto();
            }


            if (this.ilstbusInvestorPermitApplicationShareHoldingStructureDetail != null && this.ilstbusInvestorPermitApplicationShareHoldingStructureDetail.Count > 0)
            {
                foreach (busInvestorPermitApplicationShareHoldingStructureDetail obj in this.ilstbusInvestorPermitApplicationShareHoldingStructureDetail)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationShareHoldingStructureDetail.Add(obj.GetProto());
                }
            }
            if (this.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && this.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
            {
                foreach (busInvestorPermitApplicationPrimaryApplicantDependentsDetail obj in this.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationPrimaryApplicantDependentsDetail.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAuthorizedPersonDetail = new entInvestorPermitApplicationAuthorizedPersonDetail();
            if (this.ibusInvestorPermitApplicationAuthorizedPersonDetail != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAuthorizedPersonDetail = this.ibusInvestorPermitApplicationAuthorizedPersonDetail.GetProto();
            }
            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationCompanyDetail = new entInvestorPermitApplicationCompanyDetail();
            if (this.ibusInvestorPermitApplicationCompanyDetail != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationCompanyDetail = this.ibusInvestorPermitApplicationCompanyDetail.GetProto();
            }           
            
            lentInvestorPermitApplicationPrimaryApplicantDetail.PentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentResidentialAddress = this.ientResidentialAddress;
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentPostalAddress = this.ientPostalAddress;
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = new entAddress();
            if (this.ientIntendedResidentialAddress != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedResidentialAddress = this.ientIntendedResidentialAddress;
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = new entAddress();
            if (this.ientIntendedPostalAddress != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentIntendedPostalAddress = this.ientIntendedPostalAddress;
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationDeclarationComment = new entInvestorPermitApplicationDeclarationComment();
            if (this.ibusInvestorPermitApplicationDeclarationComment != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationDeclarationComment = this.ibusInvestorPermitApplicationDeclarationComment.GetProto();
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = new entInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            if (this.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.IentInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = this.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment.GetProto();
            }

            if (this.ilstbusInvestorPermitApplicationDeclaration != null && this.ilstbusInvestorPermitApplicationDeclaration.Count > 0)
            {
                foreach (busInvestorPermitApplicationDeclaration obj in this.ilstbusInvestorPermitApplicationDeclaration)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationDeclaration.Add(obj.GetProto());
                }
            }
            if (this.ilstbusInvestorPermitApplicationCharacterDeclaration != null && this.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
            {
                foreach (busInvestorPermitApplicationCharacterDeclaration obj in this.ilstbusInvestorPermitApplicationCharacterDeclaration)
                {
                    lentInvestorPermitApplicationPrimaryApplicantDetail.PlstentInvestorPermitApplicationCharacterDeclaration.Add(obj.GetProto());
                }
            }

            lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAssistingPersonDetail = new entInvestorPermitApplicationAssistingPersonDetail();
            if (this.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports != null)
            {
                lentInvestorPermitApplicationPrimaryApplicantDetail.PentInvestorPermitApplicationAssistingPersonDetail = this.ibusInvestorPermitApplicationAssistingPersonDetail.GetProto();
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantDetail);
            return lentInvestorPermitApplicationPrimaryApplicantDetail;
        }
    }
}
