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
    public class blWorkPermitApplicationPersonPreviousEmployment : blBase
    {
        public blWorkPermitApplicationPersonPreviousEmployment(busWorkPermitApplicationPersonPreviousEmployment abusWorkPermitApplicationPersonPreviousEmployment) : base(abusWorkPermitApplicationPersonPreviousEmployment)
        {
            ibusWorkPermitApplicationPersonPreviousEmployment = abusWorkPermitApplicationPersonPreviousEmployment;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonPreviousEmployment.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonPreviousEmployment ibusWorkPermitApplicationPersonPreviousEmployment { get; private set; }

        public List<busWorkPermitApplicationPersonPreviousEmployment> DeleteWorkPermitApplicationPreviousEmploymentDetail()
        {
            List<busWorkPermitApplicationPersonPreviousEmployment> lstbusWorkPermitApplicationPersonPreviousEmployment = new List<busWorkPermitApplicationPersonPreviousEmployment>();
            try
            {
                if (ibusWorkPermitApplicationPersonPreviousEmployment != null && ibusWorkPermitApplicationPersonPreviousEmployment.idoBase != null && ibusWorkPermitApplicationPersonPreviousEmployment.idoBase.work_permit_application_person_previous_employment_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPersonPreviousEmployment = dlBase.Select<busWorkPermitApplicationPersonPreviousEmployment>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPersonPreviousEmployment.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPersonPreviousEmployment;
        }

        internal void SaveWorkPermitApplicationPreviousEmploymentDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPersonPreviousEmployment != null && ibusWorkPermitApplicationPersonPreviousEmployment.idoBase != null)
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
