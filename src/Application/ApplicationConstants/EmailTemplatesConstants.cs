using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.PermitApplicationConstants;
using static System.Net.Mime.MediaTypeNames;

namespace ApplicationConstants
{
    public static class EmailTemplatesConstants
    {
        public const int EmailTemplate_Id = 9;


        // Institution
        //public const string InstitutionApplicationSubmittedMail = "EASEM";
        public const string InstitutionApplicationSubmittedMail = "INSEM";
        public const string InstitutionApplicationApprovedMail = "INAEM";
        public const string InstitutionPrimaryContactApprovedMail = "INCAM";
        public const string InstitutionApplicationRejectedMail = "INREM";



        public const string InstitutionContactResetpasswordMail = "EBCRP";

        public const string Institution2FSCode = "IN2FA";
        public const string InstitutionResent2FSCode = "INRST";
        public const string InstitutionPrimaryContactInternalApprovedMail = "INAAM";
        public const string InstitutionApplicationRejectedMailToPrmiaryContact = "INCRM";


        // Embassy
        public const string EmbassyApplicationSubmittedMail = "EBSEM";
        //public const string EmbassyApplicationSubmittedMail = "EMSFP";
        public const string EmbassyApplicationApprovedMail = "EBAEM";
        public const string EmbassyPrimaryContactApprovedMail = "EBCAM";
        public const string EmbassyApplicationRejectedMail = "EBREM";

        public const string EmbassyPrimaryContactInternalApprovedMail = "EBAAM";
        public const string EmbassyApplicationRejectedMailToPrmiaryContact = "EBCRM";
        public const string Embassy2FSCode = "EB2FA";
        public const string EmbassyResent2FSCode = "EBRST";


        public const string EmbassyContactResetpasswordMail = "EBCRP";
       
     
   

        // Employer
        //public const string EmployerApplicationSubmittedMail = "EASEM";
        public const string EmployerApplicationSubmittedMail = "ERSFP";
        public const string EmployerApplicationApprovedMail = "EAAEM";
        public const string EmployerPrimaryContactApprovedMail = "EPCAM";
        public const string EmployerApplicationRejectedMail = "EAREM";
        public const string EmployerContactResetpasswordMail = "ECRPA";

        public const string Employer2FSCode = "ETSFA";
        public const string EmployerResent2FSCode = "EROTC";
        public const string EmployerPrimaryContactInternalApprovedMail = "EPIAM";
        public const string EmployerApplicationRejectedMailToPrmiaryContact = "EARPM";
        

        // Agent
        //public const string AgentApplicationSubmittedMail = "AASEM";
        public const string AgentApplicationSubmittedMail = "ARSFP";
        public const string AgentApplicationApprovedMail = "AAAEM";
        public const string AgentPrimaryContactApprovedMail = "APCAM";
        public const string AgentApplicationRejectedMail = "AAREM";
        public const string AgentContactResetpasswordMail = "ACRPA";

        public const string Agent2FSCode = "ATFAR";
        public const string AgentResent2FSCode = "EROTC";
        public const string AgentPrimaryContactApprovedInternalMail = "APIAM";
        public const string AgentApplicationRejectedInternalMail = "AARIM";


        // INdividual User

        public const string IndividualUserOTPMail = "INDUS";
        public const string IndividualUserContactResetpasswordMail = "IVRTP";

        public const string Individual2FSCode = "ITFVA";
        public const string IndividualResent2FSCode = "IROAC";

        // 2 FA

        public const string TwoFActorAuthentication = "LTWFA";

        // Forget Password

        public const string LoginForgetPassword = "FRPAS";

        public const string EmployerRegistrationResentOTP = "EROFR";
        public const string AgentRegistrationResentOTP = "AROFR";
        //Embassy
        public const string EmbassyRegistrationResentOTP = "EMROR";
        //Institution
        public const string InstitutionRegistrationResentOTP = "EMROR";


        public const string SentOTPForgetPassword = "ELAFP";
        public const string SentOTPForgetPasswordAgent = "ALAFR";
        public const string SentOTPForgetPasswordIndividual = "ILAFP";
        public const string SentOTPForgetPasswordEmbassy = "EMBFP";
        public const string SentOTPForgetPasswordInstitution = "INSFP";


        // Resent otp of 2fa code Password

        public const string ReSentOTPor2FACODE = "RSNOP";

        public const string IndividualUserRegistration = "ISOFR";
        public const string IndividualUserRegistrationResenOTP = "IROFR";

        //VerificationEmailForLogin Common for employer agent individual

        public const string VerificationEmailForLogin = "RPFLV";

        //MailForSuccessfullyLogin

        public const string MailForSucessfullyLogin = "MFSLN";

        //MailForForgotReferenceNUmber

        public const string MailForForgotReferenceNumber = "MFREN";

        public const string PermitPaymentReceiptMail = "PERRC";

        public const string CitizenshipPaymentReceiptMail = "CIPAY";

        //MailForPermitApplicationRecommendation

        public const string ApprovedMailToEmployerOrAgentPrimaryContact = "PAAPC";

        public const string ApprovedMailToPrimaryApplicant = "PAAPA";

        public const string RejectedMailToEmployerOrAgentPrimaryContact = "PARPC";

        public const string RejectedMailToPrimaryApplicant = "PARPA";

        public const string OnHoldMailToEmployerOrAgentPrimaryContact = "PAOPC";
        public const string Employer_PermitApplicationsumbited = "EMSUB";
        public const string Individual_PermitApplicationsumbited = "IPASD";
        public const string Individual_PermitBalanceApplicationsumbited = "INBAL";
        public const string ExemptionApplicationsumbited = "EXSUB";
        public const string studyPermitSubmitted = "STPRS";
        public const string StudyPermitPaymentExempedApplicationsubmitted = "STEXS";


        //Approved on Condition
        public const string ApprovedOnConditionMailToAppliedContact = "AOCMC";
        public const string Customer_Responce_Mail= "CUSRS";



        public const string ApprovedMailToIndividual = "PAIPC";
        public const string OnHoldMailToIndividual = "TOHEM";
        public const string OnHoldMailToExemption = "OHMTE";
        public const string RejectedMailToIndividual= "RMFIE";
        ///// New contact
        public const string New_EmployerContact = "EULCE";
        public const string New_VerifyemailContact = "EVELC";

        ///// New contact - Embassy
        public const string New_EmbassyContact = "EULCE";

        ///// New contact - Institution
        public const string New_InstitutionContact = "EULCE";

        ///// New contact
        public const string New_AgentContact = "AULCA";
        public const string New_AgentVerifyemailContact = "AVELC";

        public const string IndividualUserVerifyemailContact = "ILVYE";

        public const string MailForEmployerlinkingAnAgent = "MFELA";

        public const string Customer_Responce_After_Mail_Send = "CUSMA";

        // Officer Report
        public const string OFFICER_TASK_REPORT = "OFTAR";

        public const string customer_not_responded_mail = "CUNRM";
        public const string customer_approvedonCondition_not_responded_mail = "CUSON";
        public const string visitorsVisaApplicationSubmmitted = "VVSUB";

        public const string VisaApplicationApproved = "VVAPD";
        public const string VisitorsPermitExtensionApplicationApproved = "VEAPD";

        public const string VisaApplicationRejected = "VVRJD";
        public const string VisitorsPermitExtensionApplicationRejected = "VERJD";
        public const string VisitorsVisaOnholdMail = "VONLD";

        public const string StudyPermitLetterForApproval = "STYPR";
        public const string ExemptionLetterForApproval = "EXAPL";
        public const string StudyPermitRejectionLetter = "STRRJ";
        public const string ExemptionRejectionLetter = "EXRJL";

        public const string ResidentPermitApplicationSubmmitted = "REPRS";

        // InvestorBalanceRemainderMail

        public const string InvestorBalanceRemainderMail = "IBRMT";

        // Mail For Application Cancelled

        public const string ApplicationCancelledMail = "APCAN";
        public const string ApplicationCancelledMailphase2 = "PECAN";


        //RejectMailForAppeal

        public const string RejectMailForAppealToEmployer = "RMFAE";
        public const string RejectMailForAppealToIndividual = "RMFAI";

        // AppealApplicationRemainderMail

        public const string AppealApplicationRemainderMail = "AARMT";
        public const string PermitApplicationRemainderMail = "PEMAL";

        // PaymentRemainderMail

        public const string PaymentRemainderMail = "PYRMT";

        public const string ApprovedMailToResidentPermitIndividual = "REYPR";
        public const string RejectedMailToResidentPermitIndividual = "RSRRJ";

        //StudentStatus Change
        public const string Student_Status_Changed_Mail = "SSCMA";


        public const string ChangeofDecisionApprovalMail = "CHAPL";
        public const string ChangeofDecisionRejection = "CHRJT";
        public const string ChangeofDecisionCancelled = "CHCAN";


        public const string ChangeofDecisionApprovalMailForExemption = "CDFEA";
        public const string ChangeofDecisionRejectionForExemption = "CDFER";
        public const string ChangeofDecisionCancelledForExemption = "CDFEC";


        public const string CitizenshipApplicationSubmittedMail = "CITSU";
        public const string CitizenshipApprovalMail = "CIAPL";
        public const string CitizenshipReissuanceApprovalMail = "CREAP";
        public const string CitizenshipRenunciationApproval = "CRUAP";
        public const string CitizenshipScheduleInterviewMail = "CRTSI";
        public const string CitizenshipRejectedMail = "CRTRJ";
        public const string CitizenshipSubmissionwithoutPaymentMail = "CRSBP";
        public const string RevisedPermitMail = "REPTM";
        public const string RevisedExemptionMail = "REEXM";
        public const string OnHoldMailToCitizenshipIndividual = "CITON";
        public const string ScheduleInterviewCustomerResponse = "CISCU";
        public const string CitizenshipApplicationCancelled = "CITCL";
        public const string PoliceReportDocumentRejectedMail = "PPRDM";
        public const string PIUpliftSubmittedMail = "PISUB";
        public const string PIUpliftApprovalMail = "PIAPP";
        public const string PIUpliftRejectionMail = "PIRJT";
        public const string PIUpliftCancelled = "PICAN";
        public const string PIUpliftonhold = "PIOND";
        public const string PIUpliftPayment = "PIPAY";
        public const string PaymentPayment = "VVPAY";

        public const string ImmigrationSearchSubmittedMail = "IMMIS";
        public const string ImmigrationSearchOnholdMail = "IMMON";
        public const string ImmigrationSearchApprovedMail = "IMMAP";
        public const string ImmigrationPermitLetterAmendmentApproval = "IMMEN";


        public const string ChangeofDecisionApprovalMailForVisa = "CHAPV";
        public const string ChangeofDecisionRejectionForVisa = "CHRJV";
        public const string ChangeofDecisionCancelledForVisa = "CHREJ";
        public const string ChangeofDecisionReveciedForVisa = "REVSA";
        public const string MailForPIUpliftRejectionRemainderForComplianceOfficer = "REMCO";
    }
}
