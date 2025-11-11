using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji) : base(abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }



        public List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> DeletePrimaryApplicantPreviousVisitToFijiDetails()
        {
            List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_previous_visit_to_fiji_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = LoadStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }

        public void OpenPrimaryApplicantPreviousVisitToFijiDetails()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_previous_visit_to_fiji_id > 0)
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

        public List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> SavePrimaryApplicantPreviousVisitToFijiDetails()
        {
            ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList != null || ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = LoadStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }

        public List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> LoadStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji> lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = new List<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = dlBase.Select<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
        }


        public void SavePrimaryApplicantPreviousVisitToFijiDetail()
        {
            try
            {
                if(ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

    }
}
