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
    public class blPermit : blBase
    {
        public blPermit(busPermit abusPermit) : base(abusPermit)
        {
            ibusPermit = abusPermit;
            iDLBase = new dlBase(abusPermit.idoBase);
        }

        [DataMember]
        public busPermit ibusPermit { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePermit()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenPermit()
        {
            try
            {
               Open();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenPermitBasedonPermitNo()
        {
            try
            {
                if(!string.IsNullOrWhiteSpace(ibusPermit.idoBase.permit_number))
                {
                    cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PERMIT_NUMBER" }, new string[] { "=" }, new object[] { ibusPermit.idoBase.permit_number }).FirstOrDefault();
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
