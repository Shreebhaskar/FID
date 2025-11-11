using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blVisitorsVisaApplicationInformation : blBase
    {
        public busVisitorsVisaApplication ibusVisitorsVisaApplication { get; set; }
        public blVisitorsVisaApplicationInformation(busVisitorsVisaApplication abusVisitorsVisaApplication) : base(abusVisitorsVisaApplication)
        {
            ibusVisitorsVisaApplication = abusVisitorsVisaApplication;
            iDLBase = new dlBase(ibusVisitorsVisaApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        internal void SaveVisitorsVisaApplication()
        {
            try
            {
                if (ibusVisitorsVisaApplication != null && ibusVisitorsVisaApplication.idoBase != null)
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
