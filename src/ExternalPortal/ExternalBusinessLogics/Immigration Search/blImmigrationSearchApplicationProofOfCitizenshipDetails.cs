using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationProofOfCitizenshipDetails : blBase
    {
        public blImmigrationSearchApplicationProofOfCitizenshipDetails(busImmigrationSearchApplicationProofOfCitizenshipDetails abusImmigrationSearchApplicationProofOfCitizenshipDetails) : base(abusImmigrationSearchApplicationProofOfCitizenshipDetails)
        {
            ibusImmigrationSearchApplicationProofOfCitizenshipDetails = abusImmigrationSearchApplicationProofOfCitizenshipDetails;
            iDLBase = new dlBase(abusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationProofOfCitizenshipDetails ibusImmigrationSearchApplicationProofOfCitizenshipDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busImmigrationSearchApplicationProofOfCitizenshipDetails> DeleteImmigrationSearchApplicationProofOfCitizenshipDetails()
        {
            List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
            try
            {
                if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails != null && ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase != null && ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_proof_of_citizenship_details_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = LoadProofOfCitizenshipDetails(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusImmigrationSearchApplicationProofOfCitizenshipDetails;
        }

        public void OpenImmigrationSearchApplicationProofOfCitizenshipDetails()
        {
            try
            {
                if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase != null && ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_proof_of_citizenship_details_id > 0)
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

        public List<busImmigrationSearchApplicationProofOfCitizenshipDetails> SavePrimaryApplicantProofOfCitizenshipDetails()
        {
            ibusImmigrationSearchApplicationProofOfCitizenshipDetails.errorMsgList = new List<uMessage>();
            List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
            try
            {
                if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails != null && ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails.errorMsgList != null || ibusImmigrationSearchApplicationProofOfCitizenshipDetails.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_primary_applicant_detail_id > 0)
                        {
                            lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = LoadProofOfCitizenshipDetails(ibusImmigrationSearchApplicationProofOfCitizenshipDetails.idoBase.immigration_search_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusImmigrationSearchApplicationProofOfCitizenshipDetails;
        }

        public List<busImmigrationSearchApplicationProofOfCitizenshipDetails> LoadProofOfCitizenshipDetails(long immigration_search_application_primary_applicant_detail_id)
        {
            List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = new List<busImmigrationSearchApplicationProofOfCitizenshipDetails>();
            try
            {
                lstbusImmigrationSearchApplicationProofOfCitizenshipDetails = dlBase.Select<busImmigrationSearchApplicationProofOfCitizenshipDetails>(new string[] { "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { immigration_search_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusImmigrationSearchApplicationProofOfCitizenshipDetails;
        }


        //public void SavePrimaryApplicantPreviousVisitToFijiDetail()
        //{
        //    try
        //    {
        //        if (ibusImmigrationSearchApplicationProofOfCitizenshipDetails != null && ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase != null)
        //        {
        //            Save();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //}
    }
}
