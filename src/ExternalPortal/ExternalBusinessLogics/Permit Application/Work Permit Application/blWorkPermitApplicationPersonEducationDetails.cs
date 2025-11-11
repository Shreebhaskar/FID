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
    public class blWorkPermitApplicationPersonEducationDetails : blBase
    {
        public blWorkPermitApplicationPersonEducationDetails(busWorkPermitApplicationPersonEducationDetails abusWorkPermitApplicationPersonEducationDetails) : base(abusWorkPermitApplicationPersonEducationDetails)
        {
            ibusWorkPermitApplicationPersonEducationDetails = abusWorkPermitApplicationPersonEducationDetails;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonEducationDetails.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonEducationDetails ibusWorkPermitApplicationPersonEducationDetails { get; private set; }

        public List<busWorkPermitApplicationPersonEducationDetails> DeleteWorkPermitApplicationPersonEducationDetail()
        {
            List<busWorkPermitApplicationPersonEducationDetails> lstbusWorkPermitApplicationPersonPreviousEmployment = new List<busWorkPermitApplicationPersonEducationDetails>();
            try
            {
                if (ibusWorkPermitApplicationPersonEducationDetails != null && ibusWorkPermitApplicationPersonEducationDetails.idoBase != null && ibusWorkPermitApplicationPersonEducationDetails.idoBase.work_permit_application_person_education_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPersonPreviousEmployment = dlBase.Select<busWorkPermitApplicationPersonEducationDetails>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPersonEducationDetails.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPersonPreviousEmployment;
        }

        internal void SaveWorkPermitApplicationPersonEducationDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPersonEducationDetails != null && ibusWorkPermitApplicationPersonEducationDetails.idoBase != null)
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
