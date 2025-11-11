using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationPrimaryApplicantOtherPassports : blBase
    {
        public busExemptionApplicationPrimaryApplicantOtherPassports ibusExemptionApplicationPrimaryApplicantOtherPassports { get; set; }
        public blExemptionApplicationPrimaryApplicantOtherPassports(busExemptionApplicationPrimaryApplicantOtherPassports abusExemptionApplicationPrimaryApplicantOtherPassports) : base(abusExemptionApplicationPrimaryApplicantOtherPassports)
        {
            ibusExemptionApplicationPrimaryApplicantOtherPassports = abusExemptionApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase);
        }
        public void SaveExemptionApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantOtherPassports != null && ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busExemptionApplicationPrimaryApplicantOtherPassports> DeleteExemptionApplicationPrimaryApplicantOtherPassports()
        {
            List<busExemptionApplicationPrimaryApplicantOtherPassports> lstbusExemptionApplicationPrimaryApplicantOtherPassports = new List<busExemptionApplicationPrimaryApplicantOtherPassports>();
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantOtherPassports != null && ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase != null && ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase.exemption_application_primary_applicant_other_passports_id > 0)
                {
                    Open();
                    long exemption_application_primary_applicant_detail_id = ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase.exemption_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusExemptionApplicationPrimaryApplicantOtherPassports = LoadExemptionApplicationPrimaryApplicantOtherPassports(exemption_application_primary_applicant_detail_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationPrimaryApplicantOtherPassports;
        }
        private List<busExemptionApplicationPrimaryApplicantOtherPassports> LoadExemptionApplicationPrimaryApplicantOtherPassports(long exemption_application_primary_applicant_detail_id)
        {
            List<busExemptionApplicationPrimaryApplicantOtherPassports> lstbusExemptionApplicationPrimaryApplicantOtherPassports = new List<busExemptionApplicationPrimaryApplicantOtherPassports>();
            try
            {
                lstbusExemptionApplicationPrimaryApplicantOtherPassports = dlBase.Select<busExemptionApplicationPrimaryApplicantOtherPassports>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { exemption_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationPrimaryApplicantOtherPassports;
        }
    }
}
