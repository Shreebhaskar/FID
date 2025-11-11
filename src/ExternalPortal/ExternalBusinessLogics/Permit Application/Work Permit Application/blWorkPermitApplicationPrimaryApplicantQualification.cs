using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
   
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantQualification : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantQualification(busWorkPermitApplicationPrimaryApplicantQualification abusWorkPermitApplicationPrimaryApplicantQualification) : base(abusWorkPermitApplicationPrimaryApplicantQualification)
        {
            ibusWorkPermitApplicationPrimaryApplicantQualification = abusWorkPermitApplicationPrimaryApplicantQualification;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantQualification.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantQualification ibusWorkPermitApplicationPrimaryApplicantQualification { get; private set; }


        public void CreateWorkPermitApplicationPrimaryApplicantQualification()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public List<busWorkPermitApplicationPrimaryApplicantQualification> DeleteWorkPermitApplicationPrimaryApplicantQualification()
        {
            List<busWorkPermitApplicationPrimaryApplicantQualification> lstbusWorkPermitApplicationPrimaryApplicantQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();

            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_qualification_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantQualification = dlBase.Select<busWorkPermitApplicationPrimaryApplicantQualification>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "QUALIFICATION_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_detail_id,PermitApplicationConstants.PermitApplication.applicant_qua_value }).ToList();

                }              

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantQualification;

        }

        public List<busWorkPermitApplicationPrimaryApplicantQualification> DeleteWorkPermitApplicationRequiredQualification()
        {
            List<busWorkPermitApplicationPrimaryApplicantQualification> lstbusWorkPermitApplicationPrimaryApplicantQualification = new List<busWorkPermitApplicationPrimaryApplicantQualification>();

            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_qualification_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantQualification = dlBase.Select<busWorkPermitApplicationPrimaryApplicantQualification>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "QUALIFICATION_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantQualification.idoBase.work_permit_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.required_qua_value }).ToList();

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantQualification;

        }


        internal void SaveWorkPermitApplicationPrimaryApplicationQualification()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantQualification != null && ibusWorkPermitApplicationPrimaryApplicantQualification.idoBase != null)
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
