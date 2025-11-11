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
    public class blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji : blBase
    {
        public busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji { get; set; }
        public blResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji abusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji) : base(abusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = abusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji;
            iDLBase = new dlBase(ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase);
        }

        public List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> DeleteResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji != null && ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase != null 
                    && ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_family_details_outside_fiji_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = LoadResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji;

        }

        public List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> SaveResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji != null && ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = LoadResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji;

        }

        public void OpenResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase != null 
                    && ibusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji.idoBase.resident_permit_application_primary_applicant_family_details_outside_fiji_id > 0)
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

        private List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> LoadResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji(long resident_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji> lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = new List<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = dlBase.Select<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { resident_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji;
        }

    }
}
