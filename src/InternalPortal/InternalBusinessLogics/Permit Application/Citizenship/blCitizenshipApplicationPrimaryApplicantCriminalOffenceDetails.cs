using ApplicationObjects;
using Galaxy.BaseObjectLogics;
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
    public class blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails(busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails) : base(abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> DeleteCitizenshipApplicantCriminalOffenceDetails()
        {
            List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_criminal_offence_details_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = LoadCitizenshipApplicantCriminalOffenceDetails(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public void OpenCitizenshipApplicantCriminalOffenceDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_criminal_offence_details_id > 0)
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

        public List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> SaveCitizenshipApplicantCriminalOffenceDetails()
        {
            ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList = new List<uMessage>();
            List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                        {
                            lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = LoadCitizenshipApplicantCriminalOffenceDetails(ibusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.citizenship_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> LoadCitizenshipApplicantCriminalOffenceDetails(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails> lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = new List<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = dlBase.Select<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails;
        }
    }
}
