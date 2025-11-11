using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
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
    public class blWorkPermitApplicationPrimaryApplicantExperience : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantExperience(busWorkPermitApplicationPrimaryApplicantExperience abusWorkPermitApplicationPrimaryApplicantExperience) : base(abusWorkPermitApplicationPrimaryApplicantExperience)
        {
            ibusWorkPermitApplicationPrimaryApplicantExperience = abusWorkPermitApplicationPrimaryApplicantExperience;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantExperience.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantExperience ibusWorkPermitApplicationPrimaryApplicantExperience { get; private set; }

        public  void CreateWorkPermitApplicationPrimaryApplicantQualification()
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busWorkPermitApplicationPrimaryApplicantExperience> DeleteWorkPermitApplicationPrimaryApplicantExperience()
        {
            List<busWorkPermitApplicationPrimaryApplicantExperience> lstbusWorkPermitApplicationPrimaryApplicantExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();

            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_experience_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantExperience = dlBase.Select<busWorkPermitApplicationPrimaryApplicantExperience>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "EXPERIENCE_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_detail_id,PermitApplicationConstants.PermitApplication.applicant_exp_value }).ToList();

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantExperience;
        }

        public List<busWorkPermitApplicationPrimaryApplicantExperience> DeleteWorkPermitApplicationRequiredExperience()
        {
            List<busWorkPermitApplicationPrimaryApplicantExperience> lstbusWorkPermitApplicationPrimaryApplicantExperience = new List<busWorkPermitApplicationPrimaryApplicantExperience>();

            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_experience_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantExperience = dlBase.Select<busWorkPermitApplicationPrimaryApplicantExperience>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "EXPERIENCE_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantExperience.idoBase.work_permit_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.required_exp_value }).ToList();

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantExperience;
        }

        internal void SaveWorkPermitApplicationPrimaryApplicationExperience()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantExperience != null && ibusWorkPermitApplicationPrimaryApplicantExperience.idoBase != null)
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
    }
}
