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
    public partial class busVisitorsVisaApplicationPrimaryApplicantDetail : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantDetail();
            ibusVisitorsVisaApplicationPrimaryApplicantStayDetail = new busVisitorsVisaApplicationPrimaryApplicantStayDetail();
            ientHomeAddress = new entAddress();
            ientOccupaionAddress = new entAddress();
            ibusVisitorsVisaApplicationPrimaryApplicantPreviousPassports = new busVisitorsVisaApplicationPrimaryApplicantPreviousPassports();
            ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports = new busVisitorsVisaApplicationPrimaryApplicantOtherPassports();
            ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = new List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji>();
            ibusVisitorsPermitEntensionApplicationDetail = new busVisitorsPermitEntensionApplicationDetail();
            ibusVisitorsPermitEntensionFinancialDetail = new busVisitorsPermitEntensionFinancialDetail();
            ientIntendedEntensionResidentialFijiAddress = new entAddress();
            ientPostalHomeAddress = new entAddress();
            ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            ilstbusVisitorsVisaApplicationCharactorDeclaration = new List<busVisitorsVisaApplicationCharactorDeclaration>();
            ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new busVisitorsVisaApplicationPrimaryApplicantDependentsDetail();
            ilstbusVisitorsVisaApplicationDeclaration = new List<busVisitorsVisaApplicationDeclaration>();
            ibusVisitorsVisaApplicationCharactorDeclarationComments = new busVisitorsVisaApplicationCharactorDeclarationComments();
            ilstbusVisitorsVisaApplicationDocuments = new List<busVisitorsVisaApplicationDocuments>();
            ibusVisitorsPermitEntensionMedicalDetail = new busVisitorsPermitEntensionMedicalDetail();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> ilstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationPrimaryApplicantStayDetail ibusVisitorsVisaApplicationPrimaryApplicantStayDetail { get; set; }

        [DataMember]
        public entAddress ientHomeAddress { get; set; }


        [DataMember]
        public entAddress ientPostalHomeAddress { get; set; }

        [DataMember]
        public entAddress ientOccupaionAddress { get; set; }
    
        [DataMember]
        public entAddress ientIntendedEntensionResidentialFijiAddress { get; set; }

        [DataMember]
        public busVisitorsVisaApplicationPrimaryApplicantPreviousPassports ibusVisitorsVisaApplicationPrimaryApplicantPreviousPassports { get; set; }

        [DataMember]

        public busVisitorsVisaApplicationPrimaryApplicantOtherPassports ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports { get; set; }


        [DataMember]
        public List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji> ilstbusVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji { get; set; }

        [DataMember]
        public busVisitorsPermitEntensionApplicationDetail ibusVisitorsPermitEntensionApplicationDetail { get; set; }

        [DataMember]
        public busVisitorsPermitEntensionFinancialDetail ibusVisitorsPermitEntensionFinancialDetail { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationCharactorDeclaration> ilstbusVisitorsVisaApplicationCharactorDeclaration { get; set; }


        [DataMember]
        public busVisitorsVisaApplicationCharactorDeclarationComments ibusVisitorsVisaApplicationCharactorDeclarationComments { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDeclaration> ilstbusVisitorsVisaApplicationDeclaration {  get; set; }

        [DataMember]

        public busVisitorsVisaApplicationPrimaryApplicantDependentsDetail ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail { get; set; }

        [DataMember]
        public List<busVisitorsVisaApplicationDocuments> ilstbusVisitorsVisaApplicationDocuments { get; set; }

        [DataMember]
        public entAddress ientResidingResidentialAddress { get; set; }

        [DataMember]
        public entAddress ientResidingPostalAddress { get; set; }

        [DataMember]

        public busVisitorsPermitEntensionMedicalDetail ibusVisitorsPermitEntensionMedicalDetail { get; set; }
    }
}
