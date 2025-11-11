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
    public class blVisitorsVisaApplicationFees : blBase
    {
        public blVisitorsVisaApplicationFees(busVisitorsVisaApplicationFees abusVisitorsVisaApplicationFees) : base(abusVisitorsVisaApplicationFees)
        {
            ibusVisitorsVisaApplicationFees = abusVisitorsVisaApplicationFees;
            iDLBase = new dlBase(abusVisitorsVisaApplicationFees.idoBase);
        }
        public busVisitorsVisaApplicationFees ibusVisitorsVisaApplicationFees { get; private set; }


        public override busBase BeforeSave()
        {
            ibusVisitorsVisaApplicationFees.userInfo = DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveVisitorsVisaApplicationFees()
        {
            try
            {
                if(ibusVisitorsVisaApplicationFees != null && ibusVisitorsVisaApplicationFees.idoBase != null)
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
