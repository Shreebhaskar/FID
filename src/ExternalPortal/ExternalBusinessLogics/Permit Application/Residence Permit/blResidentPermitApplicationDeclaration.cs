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
    public class blResidentPermitApplicationDeclaration : blBase
    {
        public blResidentPermitApplicationDeclaration(busResidentPermitApplicationDeclaration abusResidentPermitApplicationDeclaration) : base(abusResidentPermitApplicationDeclaration)
        {
            ibusResidentPermitApplicationDeclaration = abusResidentPermitApplicationDeclaration;
            iDLBase = new dlBase(abusResidentPermitApplicationDeclaration.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationDeclaration ibusResidentPermitApplicationDeclaration { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveApplicationDeclaration()
        {
            try
            {
                if(ibusResidentPermitApplicationDeclaration != null && ibusResidentPermitApplicationDeclaration.idoBase != null)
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
