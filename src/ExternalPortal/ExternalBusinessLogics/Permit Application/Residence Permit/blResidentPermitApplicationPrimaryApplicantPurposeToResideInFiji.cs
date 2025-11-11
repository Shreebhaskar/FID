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
    public class blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji : blBase
    {
        public busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji { get; set; }
        public blResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji abusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji) : base(abusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = abusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji;
            iDLBase = new dlBase(ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase);
        }

        public List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> DeleteResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji()
        {
            List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji != null && ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase != null
                    && ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_purpose_to_reside_in_fiji_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = LoadResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji;

        }

        public void OpenResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase != null 
                    && ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_purpose_to_reside_in_fiji_id > 0)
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

        public List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> SaveResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji()
        {
            ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji != null && ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = LoadResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(ibusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji;

        }

        private List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> LoadResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji(long resident_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji> lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = new List<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = dlBase.Select<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { resident_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji;
        }

    }
}
