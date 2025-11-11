using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails) : base(abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails { get; private set; }


        public List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> DeleteStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_criminal_offence_details_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = LoadStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public void OpenStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_criminal_offence_details_id > 0)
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

        public List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> SaveStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList != null || ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = LoadStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        private List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> LoadStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = dlBase.Select<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }
    }
}
