using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{

    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busExemptionApplicationPrimaryApplicantDetail : busBase
    {
        public busExemptionApplicationPrimaryApplicantDetail()
        {
            idoBase = new cdoExemptionApplicationPrimaryApplicantDetail();
            ilstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            ibusExemptionApplicationPrimaryApplicantPreviousPassports = new busExemptionApplicationPrimaryApplicantPreviousPassports();
            ibusExemptionApplicationPrimaryApplicantOtherPassports = new busExemptionApplicationPrimaryApplicantOtherPassports();
            ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail>();
            ientResidentialAddress = new entAddress();
            ientPostalAddress = new entAddress();
            ientIntendedResidentialAddress = new entAddress();
            ientIntendedPostalAddress = new entAddress();
            ibusExemptionApplicationDeclarationComment = new busExemptionApplicationDeclarationComment();
            ilstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();
            ilstbusExemptionApplicationGuardianDetailsInFiji = new List<busExemptionApplicationGuardianDetailsInFiji>();
            ilstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail = new busExemptionApplicationPrimaryApplicantFamilyMemberDetail();
            ibusExemptionApplicationAuthorizedPersonDetail = new busExemptionApplicationAuthorizedPersonDetail();
            ibusExemptionApplicationAssistingPersonDetail = new busExemptionApplicationAssistingPersonDetail();
            ilstbusExemptionApplicationDeclaration = new List<busExemptionApplicationDeclaration>();
            ilstbusExemptionApplicationPrimaryApplicantDependentsDetail = new List<busExemptionApplicationPrimaryApplicantDependentsDetail>();
            ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail = new busExemptionApplicationPrimaryApplicantExemptedPersonDetail();
            ibusExemptionApplicationPrimaryApplicantEmploymentDetail=new busExemptionApplicationPrimaryApplicantEmploymentDetail();
            ibusExemptionApplicationPrimaryApplicantDependentsDetail = new busExemptionApplicationPrimaryApplicantDependentsDetail();
            //ilstbusExemptionApplicationGuardianDocuments = new List<busExemptionApplicationDocuments>();
            ilstbusExemptionApplicationFijiCitizenParentDocuments = new List<busExemptionApplicationDocuments>();
            //ilstbusExemptionApplicationAssistingPersonDocuments = new List<busExemptionApplicationDocuments>();
            //ilstbusExemptionApplicationExemptedPersonDocuments = new List<busExemptionApplicationDocuments>();
            //ilstbusExemptionApplicationEmployemnetPersonDocuments = new List<busExemptionApplicationDocuments>();
            ibusExemptionApplicationGuardianDetailsInFiji = new busExemptionApplicationGuardianDetailsInFiji();
            ibusExemptionApplicationDeclaration = new busExemptionApplicationDeclaration();
            ilstbusExemptionApplicationAdditionalInfoDocuments = new List<busExemptionApplicationDocuments>();
            ilstbusExemptionApplicationPrimaryApplicantOtherPassports = new List<busExemptionApplicationPrimaryApplicantOtherPassports>();
            ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = new List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>();
            ibusExemptionApplicationCurrentPermitCancellationDocuments = new busExemptionApplicationDocuments();


        }
        [DataMember]
        public cdoExemptionApplicationPrimaryApplicantDetail idoBase { get; set; }

        [DataMember]
        public busExemptionExistingPermitApplication ibusExemptionExistingPermitApplication { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationDocuments { get; set; }

        [DataMember]
        public busExemptionApplicationDocuments ibusExemptionApplicationCurrentPermitCancellationDocuments { get; set; }
        [DataMember]
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationAdditionalInfoDocuments { get; set; }
        [DataMember]
        public List<busExemptionFamilyLineageForPrincipalCitizenFamilyMember> ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember { get; set; }


        [DataMember]
        public List<busExemptionApplicationPrimaryApplicantOtherPassports> ilstbusExemptionApplicationPrimaryApplicantOtherPassports { get; set; }


        [DataMember]
        public busExemptionApplicationGuardianDetailsInFiji ibusExemptionApplicationGuardianDetailsInFiji { get; set; }

        [DataMember]
        public busExemptionApplicationDeclaration ibusExemptionApplicationDeclaration { get; set; }

        //  [DataMember]
        //public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationExemptedPersonDocuments { get; set; }
        //[DataMember]
        //public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationEmployemnetPersonDocuments { get; set; }

        [DataMember]
      
        public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationFijiCitizenParentDocuments { get; set; }
        //[DataMember]
        // public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationAssistingPersonDocuments { get; set; }

        //  [DataMember]
        //   public List<busExemptionApplicationDocuments> ilstbusExemptionApplicationGuardianDocuments { get; set; }

        [DataMember]
        public busExemptionApplicationPrimaryApplicantDependentsDetail ibusExemptionApplicationPrimaryApplicantDependentsDetail { get; set; }

        [DataMember]
        public busExemptionApplicationPrimaryApplicantPreviousPassports ibusExemptionApplicationPrimaryApplicantPreviousPassports { get; set; }
        [DataMember]
        public busExemptionApplicationPrimaryApplicantOtherPassports ibusExemptionApplicationPrimaryApplicantOtherPassports { get; set; }
        [DataMember]
        public List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> ilstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail { get; set; }
        [DataMember]
        public entAddress ientResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientPostalAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedResidentialAddress { get; set; }
        [DataMember]
        public entAddress ientIntendedPostalAddress { get; set; }
        [DataMember]
        public busExemptionApplicationDeclarationComment ibusExemptionApplicationDeclarationComment { get; set; }

        [DataMember]
        public List<busExemptionApplicationCharactorDeclaration> ilstbusExemptionApplicationCharactorDeclaration { get; set; }
        [DataMember]
        public List<busExemptionApplicationGuardianDetailsInFiji> ilstbusExemptionApplicationGuardianDetailsInFiji { get; set; }
        [DataMember]
        public List<busExemptionApplicationParentsDetailsInFiji> ilstbusExemptionApplicationParentsDetailsInFiji { get; set; }

        [DataMember]
        public busExemptionApplicationPrimaryApplicantFamilyMemberDetail ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail { get; set; }

        [DataMember]
        public busExemptionApplicationAuthorizedPersonDetail ibusExemptionApplicationAuthorizedPersonDetail { get; set; }

        [DataMember]
        public busExemptionApplicationAssistingPersonDetail ibusExemptionApplicationAssistingPersonDetail { get; set; }

        [DataMember]
        public List<busExemptionApplicationDeclaration> ilstbusExemptionApplicationDeclaration { get; set; }

        [DataMember]
        public List<busExemptionApplicationPrimaryApplicantDependentsDetail> ilstbusExemptionApplicationPrimaryApplicantDependentsDetail { get; set; }

        [DataMember]
        public busExemptionApplicationPrimaryApplicantExemptedPersonDetail ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail { get; set; }

        [DataMember]
         public busExemptionApplicationPrimaryApplicantEmploymentDetail ibusExemptionApplicationPrimaryApplicantEmploymentDetail { get; set; }

    }
}
