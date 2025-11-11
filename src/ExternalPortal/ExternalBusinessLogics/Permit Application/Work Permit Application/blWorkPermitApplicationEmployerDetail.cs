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
    public class blWorkPermitApplicationEmployerDetail : blBase
    {
        public blWorkPermitApplicationEmployerDetail(busWorkPermitApplicationEmployerDetail abusWorkPermitApplicationEmployerDetail) : base(abusWorkPermitApplicationEmployerDetail)
        {
            ibusWorkPermitApplicationEmployerDetail = abusWorkPermitApplicationEmployerDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployerDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployerDetail ibusWorkPermitApplicationEmployerDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveWorkPermitApplicationEmployerDetail()
        {
            try
            {
                if(ibusWorkPermitApplicationEmployerDetail != null && ibusWorkPermitApplicationEmployerDetail.idoBase != null)
                {
                    Save();
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
