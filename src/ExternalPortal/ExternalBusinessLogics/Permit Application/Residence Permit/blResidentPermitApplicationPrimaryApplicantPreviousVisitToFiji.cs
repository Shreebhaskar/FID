using AdminUtility;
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
    public class blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji) : base(abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePrimaryApplicantPreviousVisitToFijiDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        public List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> LoadResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(long study_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = dlBase.Select<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }
        public List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> SavePrimaryApplicantPreviousVisitToFijiDetails()
        {
            ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = LoadResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }
        public void OpenPrimaryApplicantPreviousVisitToFijiDetails()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_previous_visit_to_fiji_id > 0)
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
        public List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> DeletePrimaryApplicantPreviousVisitToFijiDetails()
        {
            List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_previous_visit_to_fiji_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = LoadResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }

    }
}
