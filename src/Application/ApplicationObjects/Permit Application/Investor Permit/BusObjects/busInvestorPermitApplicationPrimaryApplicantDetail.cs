using ApplicationEntity;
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
    public partial class busInvestorPermitApplicationPrimaryApplicantDetail : busBase
    {
        public busInvestorPermitApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoInvestorPermitApplicationPrimaryApplicantDetail();
            ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = new List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>();
            ibusInvestorPermitApplicationCompanyDetail= new busInvestorPermitApplicationCompanyDetail();
            ibusInvestorPermitApplicationPrimaryApplicantOtherPassports = new busInvestorPermitApplicationPrimaryApplicantOtherPassports();
            ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports = new busInvestorPermitApplicationPrimaryApplicantPreviousPassports();
            ibusInvestorPermitApplicationAssistingPersonDetail = new busInvestorPermitApplicationAssistingPersonDetail();
            ibusInvestorPermitApplicationAuthorizedPersonDetail = new busInvestorPermitApplicationAuthorizedPersonDetail();
            ibusInvestorPermitApplicationEmployeeDeclarationSummary = new busInvestorPermitApplicationEmployeeDeclarationSummary();
            ientPostalAddress = new entAddress();
            ientResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ilstbusInvestorPermitApplicationShareHoldingStructureDetail = new List<busInvestorPermitApplicationShareHoldingStructureDetail>();
            ilstbusInvestorPermitApplicationDocuments= new List<busInvestorPermitApplicationDocuments>();
            ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment=new busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            ilstbusInvestorPermitApplicationCharacterDeclaration=new List<busInvestorPermitApplicationCharacterDeclaration>();
            ilstbusInvestorPermitApplicationDeclaration = new List<busInvestorPermitApplicationDeclaration>();
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail=new busInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            ibusInvestorPermitApplicationDeclarationComment = new busInvestorPermitApplicationDeclarationComment();
            ilstbusInvestorPermitApplicationDeclarationComment = new List<busInvestorPermitApplicationDeclarationComment>();
            ilstbusInvestorPermitApplicationAssistingPersonDetail = new List<busInvestorPermitApplicationAssistingPersonDetail>();
            ilstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            
        }

        [DataMember]
        public cdoInvestorPermitApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationCompanyDetail ibusInvestorPermitApplicationCompanyDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantPreviousPassports ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports { get; set; }

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantOtherPassports ibusInvestorPermitApplicationPrimaryApplicantOtherPassports { get; set; }
        [DataMember]
        public List<busInvestorPermitApplicationShareHoldingStructureDetail> ilstbusInvestorPermitApplicationShareHoldingStructureDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationAssistingPersonDetail ibusInvestorPermitApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationAuthorizedPersonDetail ibusInvestorPermitApplicationAuthorizedPersonDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationEmployeeDeclarationSummary ibusInvestorPermitApplicationEmployeeDeclarationSummary { get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }
        [DataMember]
        public List<busInvestorPermitApplicationDocuments> ilstbusInvestorPermitApplicationDocuments { get; set; }
        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment { get; set; }

        [DataMember]
        public busInvestorPermitApplicationDeclarationComment ibusInvestorPermitApplicationDeclarationComment { get; set; }
        [DataMember]
        public List<busInvestorPermitApplicationCharacterDeclaration> ilstbusInvestorPermitApplicationCharacterDeclaration { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDeclaration> ilstbusInvestorPermitApplicationDeclaration { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDeclarationComment> ilstbusInvestorPermitApplicationDeclarationComment { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationAssistingPersonDetail> ilstbusInvestorPermitApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDocumentsDetail> ilstbusInvestorPermitApplicationDocumentsDetail { get; set; }

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantDependentsDetail ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail { get; set; }

        

    }
}
