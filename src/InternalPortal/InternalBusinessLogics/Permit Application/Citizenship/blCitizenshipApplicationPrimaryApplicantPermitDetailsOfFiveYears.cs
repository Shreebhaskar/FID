using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears(busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears) : base(abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
        {
            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> DeleteCitizenshipApplicantPermitDetailsOfFiveYears()
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = LoadCitizenshipApplicantPermitDetailsOfFiveYears(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }

        public void OpenCitizenshipApplicantPermitDetailsOfFiveYears()
        {

            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> SaveCitizenshipApplicantPermitDetailsOfFiveYears()
        {
            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList = new List<uMessage>();
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                        {
                            lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = LoadCitizenshipApplicantPermitDetailsOfFiveYears(ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> LoadCitizenshipApplicantPermitDetailsOfFiveYears(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = dlBase.Select<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }
    }
}
