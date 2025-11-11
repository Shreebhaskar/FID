using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.Common;
using IBMSIntegrationEntity;

namespace ExternalBusinessLogics
{
 
    public class blChildofaFijiCitizenExemptionApplication : blExemptionApplication
    {
        public blChildofaFijiCitizenExemptionApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {

        }
        public override void SavePermitApplication()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                {

                    switch (ibusPermitApplication.idoBase.step_no)
                    {
                        case PermitApplicationConstants.ExemptionSteps.steps.PrimryApplicant:
                            {
                                base.SaveExemptionPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.PassportrDetail:
                            {
                                SaveExemptionPrimaryApplicantpassportDetail();
                                SaveExemptionApplicationPrimaryApplicantDetail();
                               
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.PRrimaryApplicantAddressDetail:
                            {
                                base.SaveExemptionPrimaryApplicantAddressDetails();
                                
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.GuardianDetails:
                            {
                                SaveExemptionApplicationPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.current_permit:
                            {
                                base.SaveExemptionApplications();
                                //base.SaveExemptionApplicationCurrentPermit();
                                base.LoadExemptionApplicationCurrentPermit();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.FamilyMemberDetail:
                            {
                               base.SaveExemptionPrimaryApplicantFamilyMemberDetails();
                                SaveExemptionApplicationPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.AuthorizedReceiptInformation:
                            {
                                base.SaveExemptionPrimaryApplicantAuthorizedReceiptInformation();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.AssistancePerson:
                            {
                                base.SaveExemptionPrimaryApplicantAssistancePerson();
                                break;
                            }
                        case PermitApplicationConstants.ExemptionSteps.steps.AdditionalInfo:
                            {
                                SaveExemptionAdditionalInfo();
                                break;
                            }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SaveExemptionPrimaryApplicantpassportDetail()
        {
            try
            {
                base.SaveExemptionPrimaryApplicantpassportDetail();
                base.SaveExemptionPreviousPassportDetail();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SaveExemptionApplicationPrimaryApplicantDetail()
        {
            try
            {
                //ValidateMandatoryFieldsOfResidentPermitApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blExemptionApplicationPrimaryApplicantDetail lblExemptionApplicationPrimaryApplicantDetail = new blExemptionApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail);
                    lblExemptionApplicationPrimaryApplicantDetail.SaveExemptionApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SaveExemptionApplication()
        {
            try
            {
                //ValidateMandatoryFieldsOfResidentPermitApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusExemptionApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blExemptionApplicationInformation lblExemptionApplication = new blExemptionApplicationInformation(ibusPermitApplication.ibusExemptionApplication);
                    lblExemptionApplication.SaveExemptionApplication();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
       public void SaveExemptionAdditionalInfo()
        {
            try
            {
                blExemptionApplicationInformation lblExemptionApplicationInformation = new blExemptionApplicationInformation(ibusPermitApplication.ibusExemptionApplication);
                lblExemptionApplicationInformation.SaveExemptionApplication();

                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.exemption_category;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.exemption_application_id = ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id;

                    blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments);
                    lblExemptionApplicationDocuments.SaveExemptionApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

    }
}
