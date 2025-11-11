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
    public class blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails) : base(abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails { get; private set; }

        public List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> SaveResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = LoadResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> DeleteResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails != null && ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_criminal_offence_details_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = LoadResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }

        public void OpenResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase.resident_permit_application_primary_applicant_criminal_offence_details_id > 0)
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


        private List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> LoadResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails(long resident_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails> lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = new List<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = dlBase.Select<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { resident_permit_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails;
        }
    }
}
