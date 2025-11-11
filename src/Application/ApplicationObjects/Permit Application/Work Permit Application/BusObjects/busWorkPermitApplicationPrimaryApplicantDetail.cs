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
    public partial class busWorkPermitApplicationPrimaryApplicantDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantDetail();
            ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
            ibusWorkPermitApplicationPrimaryApplicantPreviousPassports = new busWorkPermitApplicationPrimaryApplicantPreviousPassports();
            ibusWorkPermitApplicationPrimaryApplicantOtherPassports = new busWorkPermitApplicationPrimaryApplicantOtherPassports();
            ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail>();
            ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail>();
            ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail = new busWorkPermitApplicationPrimaryApplicantShareHoldingDetail();
            ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail = new List<busWorkPermitApplicationPrimaryApplicantDependentsDetail>();
            ibusWorkPermitApplicationAuthorisedRecipientDetail = new busWorkPermitApplicationAuthorisedRecipientDetail();
            ibusWorkPermitApplicationEmployerDetail = new busWorkPermitApplicationEmployerDetail();
            ibusWorkPermitApplicationPrimaryApplicantPositionDetail = new busWorkPermitApplicationPrimaryApplicantPositionDetail();
            ibusWorkPermitApplicationEmployeeDeclarationSummary = new busWorkPermitApplicationEmployeeDeclarationSummary();
            ibusWorkPermitApplicationPersonCurrentEmployment = new busWorkPermitApplicationPersonCurrentEmployment();
            ilstbusWorkPermitApplicationPersonPreviousEmployment = new List<busWorkPermitApplicationPersonPreviousEmployment>();
            ilstbusWorkPermitApplicationPersonEducationDetails = new List<busWorkPermitApplicationPersonEducationDetails>();
            ibusWorkPermitApplicationEmployeeContractDetail = new busWorkPermitApplicationEmployeeContractDetail();
            ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail>();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment = new busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment();
            ibusWorkPermitApplicationDeclarationComment = new busWorkPermitApplicationDeclarationComment();
            ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration = new List<busWorkPermitApplicationCharactorDeclaration>();
            ilstbusWorkPermitApplicationDeclaration = new List<busWorkPermitApplicationDeclaration>();

            ibusWorkPermitApplicationOverseasEmployerDetail = new busWorkPermitApplicationOverseasEmployerDetail();

            ilstbusWorkPermitApplicationPrimaryApplicantQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();
            ilstbusWorkPermitApplicationPrimaryApplicantExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();            
            
            ilstbusWorkPermitApplicationRequiredQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();
            ilstbusWorkPermitApplicationRequiredExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();



        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantDetail idoBase { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationDocuments> ilstbusWorkPermitApplicationDocuments { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPreviousPassports ibusWorkPermitApplicationPrimaryApplicantPreviousPassports { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantOtherPassports ibusWorkPermitApplicationPrimaryApplicantOtherPassports { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> ilstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> ilstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantShareHoldingDetail ibusWorkPermitApplicationPrimaryApplicantShareHoldingDetail { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantDependentsDetail> ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationAuthorisedRecipientDetail ibusWorkPermitApplicationAuthorisedRecipientDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationEmployerDetail ibusWorkPermitApplicationEmployerDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDependentsDetail ibusWorkPermitApplicationPrimaryApplicantDependentsDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPositionDetail ibusWorkPermitApplicationPrimaryApplicantPositionDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationEmployeeContractDetail ibusWorkPermitApplicationEmployeeContractDetail { get; set; }
        [DataMember]
        public busWorkPermitApplicationEmployeeDeclarationSummary ibusWorkPermitApplicationEmployeeDeclarationSummary { get; set; }
        [DataMember]
        public busWorkPermitApplicationPersonCurrentEmployment ibusWorkPermitApplicationPersonCurrentEmployment { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationPersonPreviousEmployment> ilstbusWorkPermitApplicationPersonPreviousEmployment { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationPersonEducationDetails> ilstbusWorkPermitApplicationPersonEducationDetails { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> ilstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail { get; set; }
        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment ibusWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment { get; set; }

        [DataMember]
        public busWorkPermitApplicationDeclarationComment ibusWorkPermitApplicationDeclarationComment { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationCharactorDeclaration> ilstPrimaryApplicantbusWorkPermitApplicationCharactorDeclaration { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationDeclaration> ilstbusWorkPermitApplicationDeclaration { get; set; }

        [DataMember]
        public busWorkPermitApplicationOverseasEmployerDetail ibusWorkPermitApplicationOverseasEmployerDetail { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantQualification> ilstbusWorkPermitApplicationPrimaryApplicantQualification { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantExperience> ilstbusWorkPermitApplicationPrimaryApplicantExperience { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantQualification> ilstbusWorkPermitApplicationRequiredQualification { get; set; }

        [DataMember]
        public List<busWorkPermitApplicationPrimaryApplicantExperience> ilstbusWorkPermitApplicationRequiredExperience { get; set; }



    }
}
