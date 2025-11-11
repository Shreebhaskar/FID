using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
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
    public class blStudyPermitApplicationFees : blBase
    {
        public blStudyPermitApplicationFees(busStudyPermitApplicationFees abusStudyPermitApplicationFees) : base(abusStudyPermitApplicationFees)
        {
            ibusStudyPermitApplicationFees = abusStudyPermitApplicationFees;
            iDLBase = new dlBase(ibusStudyPermitApplicationFees.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationFees ibusStudyPermitApplicationFees { get; private set; }

        public override busBase BeforeSave()
        {
            ibusStudyPermitApplicationFees.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationFees()
        {
            try
            {
                if (ibusStudyPermitApplicationFees != null && ibusStudyPermitApplicationFees.idoBase != null)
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
