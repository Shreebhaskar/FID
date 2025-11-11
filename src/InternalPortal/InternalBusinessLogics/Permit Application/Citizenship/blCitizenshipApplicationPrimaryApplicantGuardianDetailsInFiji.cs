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
    public class blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji(busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji) : base(abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> DeletePrimaryApplicantGuardianDetailsInFiji()
        {
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = LoadCitizenshipApplicantCriminalOffenceDetails(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }

        public void OpenPrimaryApplicantGuardianDetailsInFiji()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id > 0)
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

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> SavePrimaryApplicantGuardianDetailsInFiji()
        {
            ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList = new List<uMessage>();
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                        {
                            lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = LoadCitizenshipApplicantCriminalOffenceDetails(ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }

        public List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> LoadCitizenshipApplicantCriminalOffenceDetails(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = dlBase.Select<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }
    }
}
