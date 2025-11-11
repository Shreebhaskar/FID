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
    public class blEmployerPersonEmployedPositionDetail : blBase
    {
        public blEmployerPersonEmployedPositionDetail(busEmployerPersonEmployedPositionDetails abusEmployerPersonEmployedPositionDetails) : base(abusEmployerPersonEmployedPositionDetails)
        {
            ibusEmployerPersonEmployedPositionDetails = abusEmployerPersonEmployedPositionDetails;
            iDLBase = new dlBase(abusEmployerPersonEmployedPositionDetails.idoBase);
        }

        [DataMember]
        public busEmployerPersonEmployedPositionDetails ibusEmployerPersonEmployedPositionDetails { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePersonEmployedPositionDetail()
        {
            try
            {
                if (ibusEmployerPersonEmployedPositionDetails != null && ibusEmployerPersonEmployedPositionDetails.idoBase != null)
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

        internal List<busEmployerPersonEmployedPositionDetails> LoadDetailBasedOnEmployerDetailId(long EmployeDetailId)
        {
            List<busEmployerPersonEmployedPositionDetails> lstbusEmployerPersonEmployedPositionDetails = new List<busEmployerPersonEmployedPositionDetails>();
            try
            {
                lstbusEmployerPersonEmployedPositionDetails = dlBase.Select<busEmployerPersonEmployedPositionDetails>(new string[] { "WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID" }, new string[] { "=" }, new object[] { EmployeDetailId }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmployerPersonEmployedPositionDetails;
        }

        public List<busEmployerPersonEmployedPositionDetails> DeleteEmployerPersonEmployedPositionDetail()
        {
            List<busEmployerPersonEmployedPositionDetails> lstbusEmployerPersonEmployedPositionDetails = new List<busEmployerPersonEmployedPositionDetails>();
            try
            {
                if (ibusEmployerPersonEmployedPositionDetails != null && ibusEmployerPersonEmployedPositionDetails.idoBase != null && ibusEmployerPersonEmployedPositionDetails.idoBase.employer_person_employed_position_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusEmployerPersonEmployedPositionDetails = dlBase.Select<busEmployerPersonEmployedPositionDetails>(new string[] { "WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusEmployerPersonEmployedPositionDetails.idoBase.work_permit_application_employer_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmployerPersonEmployedPositionDetails;
        }
    }
}
