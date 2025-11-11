using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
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
    public partial class busPermitApplication : busBase
    {
        public busPermitApplication()
        {
            idoBase = new cdoPermitApplication();
            ilstbusPermitApplicationRecommendation = new List<busPermitApplicationRecommendation>();
            ibusWorkPermitApplication= new busWorkPermitApplication();
            ilstbusPermitApplicationAssignedOfficerHistory = new List<busPermitApplicationAssignedOfficerHistory>();
            ilstbusPermitApplicationEmailHistory = new List<busPermitApplicationEmailHistory>();
            ilstbusPermitApplicationStatusHistory = new List<busPermitApplicationStatusHistory>();
            ilstbusPermitApplicationChecklist = new List<busPermitApplicationChecklist>();
            ibusInvestorPermitApplication = new busInvestorPermitApplication();
            ibusAppealApplicationRequiredInformation = new busAppealApplicationRequiredInformation();
            lstbusInvestorPermitApplication = new List<busInvestorPermitApplication>();
            ibusWorkflow =new busWorkflow();
            ibusReceipt = new busReceipt();
            ibusVisitorsVisaApplication = new busVisitorsVisaApplication();
            ibusStudyPermitApplication = new busStudyPermitApplication();
            ibusResidentPermitApplication= new busResidentPermitApplication();
            ibusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
            ibusExemptionApplication= new busExemptionApplication();
            ibusCitizenshipApplication = new busCitizenshipApplication();
            ibusPiUpliftApplication = new busPiUpliftApplication();
            ibusImmigrationSearchApplication = new busImmigrationSearchApplication();
            ibusPermitApplicationRecommendation = new busPermitApplicationRecommendation();


        }

        [DataMember]
        public cdoPermitApplication idoBase { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendation> ilstbusPermitApplicationRecommendation { get; set; }

        [DataMember]
        public busWorkPermitApplication ibusWorkPermitApplication { get; set; }

        [DataMember]
        public List<busPermitApplicationAssignedOfficerHistory> ilstbusPermitApplicationAssignedOfficerHistory { get; set; }

        [DataMember]
        public List<busPermitApplicationEmailHistory> ilstbusPermitApplicationEmailHistory { get; set; }

        [DataMember]
        public List<busPermitApplicationStatusHistory> ilstbusPermitApplicationStatusHistory { get; set; }

        [DataMember]
        public List<busPermitApplicationChecklist> ilstbusPermitApplicationChecklist { get; set; }

        [DataMember]
        public busInvestorPermitApplication ibusInvestorPermitApplication { get; set; }  
        
        [DataMember]
        public busAppealApplicationRequiredInformation ibusAppealApplicationRequiredInformation { get; set; }  
        
        [DataMember]
        public busWorkflow ibusWorkflow { get; set; }

        [DataMember]
        public busReceipt ibusReceipt { get; set; }


        [DataMember]
        public entListString lstrejectionreason { get; set; }

        [DataMember]
        public List<busInvestorPermitApplication> lstbusInvestorPermitApplication { get; set; }


        [DataMember]
        public busVisitorsVisaApplication ibusVisitorsVisaApplication { get; set; }

        [DataMember]

        public busStudyPermitApplication ibusStudyPermitApplication { get; set; }
        [DataMember]

        public busResidentPermitApplication ibusResidentPermitApplication { get; set; }
        [DataMember]

        public busOfflinePaymentTransaction ibusOfflinePaymentTransaction { get; set; }
        [DataMember]

        public busExemptionApplication ibusExemptionApplication { get; set; }

        [DataMember]
        public busCitizenshipApplication ibusCitizenshipApplication { get; set; }

        [DataMember]
        public busPiUpliftApplication ibusPiUpliftApplication { get; set; }

        [DataMember]
        public busImmigrationSearchApplication ibusImmigrationSearchApplication { get; set; }

        [DataMember]
        public busPermitApplicationRecommendation ibusPermitApplicationRecommendation { get; set; }
    }
}
