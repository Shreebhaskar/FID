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
    public class blCitizenshipApplicationPrimaryApplicantLanguageDetails : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantLanguageDetails(busCitizenshipApplicationPrimaryApplicantLanguageDetails abusCitizenshipApplicationPrimaryApplicantLanguageDetails) : base(abusCitizenshipApplicationPrimaryApplicantLanguageDetails)
        {
            ibusCitizenshipApplicationPrimaryApplicantLanguageDetails = abusCitizenshipApplicationPrimaryApplicantLanguageDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantLanguageDetails ibusCitizenshipApplicationPrimaryApplicantLanguageDetails { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> DeleteCitizenshipApplicantLanguageDetails()
        {
            List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantLanguageDetails != null && ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_language_details_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = LoadCitizenshipApplicantLanguageDetails(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails;
        }

        public void OpenCitizenshipApplicantLanguageDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_language_details_id > 0)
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

        public List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> SaveCitizenshipApplicantLanguageDetails()
        {
            ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.errorMsgList = new List<uMessage>();
            List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantLanguageDetails != null && ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                        {
                            lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = LoadCitizenshipApplicantLanguageDetails(ibusCitizenshipApplicationPrimaryApplicantLanguageDetails.idoBase.citizenship_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails;
        }

        public List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> LoadCitizenshipApplicantLanguageDetails(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantLanguageDetails> lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = new List<busCitizenshipApplicationPrimaryApplicantLanguageDetails>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = dlBase.Select<busCitizenshipApplicationPrimaryApplicantLanguageDetails>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantLanguageDetails;
        }
    }
}
