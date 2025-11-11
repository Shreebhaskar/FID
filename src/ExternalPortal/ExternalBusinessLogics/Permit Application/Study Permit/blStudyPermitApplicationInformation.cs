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
    public class blStudyPermitApplicationInformation : blBase
    {
         public busStudyPermitApplication ibusStudyPermitApplication { get; set; }
        public blStudyPermitApplicationInformation(busStudyPermitApplication abusStudyPermitApplication) : base(abusStudyPermitApplication)
        {
            ibusStudyPermitApplication = abusStudyPermitApplication;
            iDLBase = new dlBase(ibusStudyPermitApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusStudyPermitApplication.idoBase.old_value = string.Empty;
            ibusStudyPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusStudyPermitApplication.idoBase);


            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationApplication()
        {
            try
            {
                if (ibusStudyPermitApplication != null && ibusStudyPermitApplication.idoBase != null)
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
