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
    public class blVisitorsPermitEntensionFinancialDetail : blBase
    {
        public blVisitorsPermitEntensionFinancialDetail(busVisitorsPermitEntensionFinancialDetail abusVisitorsPermitEntensionFinancialDetail) : base(abusVisitorsPermitEntensionFinancialDetail)
        {
            ibusVisitorsPermitEntensionFinancialDetail = abusVisitorsPermitEntensionFinancialDetail;
            iDLBase = new dlBase(abusVisitorsPermitEntensionFinancialDetail.idoBase);
        }
        public busVisitorsPermitEntensionFinancialDetail ibusVisitorsPermitEntensionFinancialDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveVisitorsPermitEntensionFinancialDetail()
        {
            try
            {
                if (ibusVisitorsPermitEntensionFinancialDetail != null && ibusVisitorsPermitEntensionFinancialDetail.idoBase != null)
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
