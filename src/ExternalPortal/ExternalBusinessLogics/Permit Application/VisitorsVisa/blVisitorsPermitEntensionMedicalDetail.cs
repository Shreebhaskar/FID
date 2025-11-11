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

namespace ExternalBusinessLogics
{
    public class blVisitorsPermitEntensionMedicalDetail : blBase
    {
        public blVisitorsPermitEntensionMedicalDetail(busVisitorsPermitEntensionMedicalDetail abusVisitorsPermitEntensionMedicalDetail) : base(abusVisitorsPermitEntensionMedicalDetail)
        {
            ibusVisitorsPermitEntensionMedicalDetail = abusVisitorsPermitEntensionMedicalDetail;
            iDLBase = new dlBase(abusVisitorsPermitEntensionMedicalDetail.idoBase);
        }
        public busVisitorsPermitEntensionMedicalDetail ibusVisitorsPermitEntensionMedicalDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public  void SaveVisitorsPermitEntensionMedicalDetail()
        {
            try
            {
                if (ibusVisitorsPermitEntensionMedicalDetail != null && ibusVisitorsPermitEntensionMedicalDetail.idoBase != null)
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
