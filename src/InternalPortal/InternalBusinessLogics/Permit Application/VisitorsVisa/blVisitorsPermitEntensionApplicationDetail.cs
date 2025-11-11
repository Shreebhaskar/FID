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
    public class blVisitorsPermitEntensionApplicationDetail : blBase
    {
        public blVisitorsPermitEntensionApplicationDetail(busVisitorsPermitEntensionApplicationDetail abusVisitorsPermitEntensionApplicationDetail) : base(abusVisitorsPermitEntensionApplicationDetail)
        {
            ibusVisitorsPermitEntensionApplicationDetail = abusVisitorsPermitEntensionApplicationDetail;
            iDLBase = new dlBase(abusVisitorsPermitEntensionApplicationDetail.idoBase);
        }
        public busVisitorsPermitEntensionApplicationDetail ibusVisitorsPermitEntensionApplicationDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveVisitorsPermitEntensionApplicationDetail()
        {
            try
            {
                if (ibusVisitorsPermitEntensionApplicationDetail != null && ibusVisitorsPermitEntensionApplicationDetail.idoBase != null)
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
