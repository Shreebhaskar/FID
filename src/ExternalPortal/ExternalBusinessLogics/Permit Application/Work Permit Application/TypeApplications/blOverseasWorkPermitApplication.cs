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
    public class blOverseasWorkPermitApplication : blWorkPermitApplication
    {
        public blOverseasWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {

        }

        public override void SavePermitApplication()
        {
            try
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
                            base.SaveWorkPermitPrimaryApplicantpassportDetail();
                            break;
                        }
                    case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.PRrimaryApplicantAddressDetail:
                        {
                            base.SavePrimaryApplicantAddressDetails();
                            break;
                        }
                    case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.ApplcatoinEmployer:
                        {
                            base.SaveWorkPemitEmployerDetails();
                            break;
                        }
                    case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.EmployeeContract:
                        {
                            base.SaveWorkPermitApplicationPrimaryApplicantPositionDetail();
                            base.SaveWorkPermitApplicationPrimaryApplicantQualification();
                            base.SaveWorkPermitApplicationPrimaryApplicantExperience();
                            base.SaveWorkPermitApplicationReqExperience();
                            base.SaveWorkPermitApplicationReqQualification();
                            break;
                        }
                    case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.OverSeasEmployer:
                        {
                            SaveOverseasEmployer();
                            break;
                        }
                    case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                        {
                            base.SaveWorkPermitPiUpliftDocumentInfo();
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }        
        private void SaveOverseasEmployer()
        {
            try
            {
                base.SaveWorkPemitOverseasEmployerDetails();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
