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

namespace ExternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails) : base(abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;
            iDLBase = new dlBase(ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();     
            return base.BeforeSave();
        }

        public List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> DeleteResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails != null && ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase != 
                    null && ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_assured_income_details_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = LoadResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;

        }

        public void OpenResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase != null
                    && ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_assured_income_details_id > 0)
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

        public List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> SaveResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails != null && ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = LoadResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;
        }


        private List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> LoadResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(long resident_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails> lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = new List<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = dlBase.Select<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { resident_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;
        }

        public void SavePermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            try
            {
                if(ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails != null && ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception)
            {

                throw;
            }
            throw new NotImplementedException();
        }
    }
}
