using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blOneYearOrLessWorkPermitApplication : blWorkPermitApplication
    {
        public blOneYearOrLessWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
          
        }

        public void ValidateOneYearOrLessWorkPermitApplication()
        {
            base.ValidateWorkPermitApplication();
            /// Specific to one year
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
                                SaveEmployerDetail();
                                break;
                            }
                        case PermitApplicationConstants.WorkPermitSteps.OneYearOrLess.EmployeeContract:
                            {
                                SAveEmployementDetail();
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
            catch(Exception ex)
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

        public override void ValidatePermitApplicationSave()
        {
            try
            {
                base.ValidatePermitApplicationSave();
                //base.ValidateWorkPermitApplication();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SAveEmployementDetail()
        {
            try
            {
                base.SaveWorkPermitApplicationPrimaryApplicantPositionDetail();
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

    }
}
