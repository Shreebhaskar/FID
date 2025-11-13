using ApplicationConstants;
using ApplicationObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{ 
    public class blSecondmentWorkPermitApplication : blWorkPermitApplication
    {
        public blSecondmentWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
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
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.PrimryApplicant:
                            {
                                base.SaveWorkPermitPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.PassportrDetail:
                            {
                                SaveSecondmentPassportDetails();
                                break;
                            }
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.PRrimaryApplicantAddressDetail:
                            {
                                base.SavePrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.ApplcatoinEmployer:
                            {
                                SaveEmployerDetail();
                                break;
                            }
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.EmployeeContract:
                            {
                                SaveEmployementDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                            {
                                base.SaveWorkPermitPiUpliftDocumentInfo();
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

        private void SaveEmployerDetail()
        {
            try
            {
                base.SaveWorkPemitEmployerDetails();
                base.SaveLocalEmployePersonEmployedPositionDetail();
                base.SaveExpatriateEmployePersonEmployedPositionDetail();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void SaveEmployementDetail()
        {
            try
            {
                base.SaveWorkPermitApplicationPrimaryApplicantPositionDetail();
                base.SaveWorkPermitApplicationEmployeeContractDetail();
                base.SaveWorkPermitApplicationPrimaryApplicantQualification();
                base.SaveWorkPermitApplicationPrimaryApplicantExperience();
                base.SaveWorkPermitApplicationReqExperience();
                base.SaveWorkPermitApplicationReqQualification();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveSecondmentPassportDetails()
        {
            try
            {
                base.SaveWorkPermitPrimaryApplicantpassportDetail();
                base.SaveWorkPermitPreviousPassportDetail();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
