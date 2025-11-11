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
    public class blWorkPermitApplicationEmployerDeclaration : blBase
    {
        public blWorkPermitApplicationEmployerDeclaration(busWorkPermitApplicationEmployerDeclaration abusWorkPermitApplicationEmployerDeclaration) : base(abusWorkPermitApplicationEmployerDeclaration)
        {
            ibusWorkPermitApplicationEmployerDeclaration = abusWorkPermitApplicationEmployerDeclaration;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployerDeclaration.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployerDeclaration ibusWorkPermitApplicationEmployerDeclaration { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveWorkPermitApplicationEmployerDeclaration()
        {
            try
            {
                if(ibusWorkPermitApplicationEmployerDeclaration != null && ibusWorkPermitApplicationEmployerDeclaration.idoBase != null)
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
