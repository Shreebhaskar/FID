using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics.Permit_Application.Work_Permit_Application
{
   
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationDeclaration : blBase
    {
        public blWorkPermitApplicationDeclaration(busWorkPermitApplicationDeclaration abusWorkPermitApplicationDeclaration) : base(abusWorkPermitApplicationDeclaration)
        {
            ibusWorkPermitApplicationDeclaration = abusWorkPermitApplicationDeclaration;
            iDLBase = new dlBase(abusWorkPermitApplicationDeclaration.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationDeclaration ibusWorkPermitApplicationDeclaration { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveApplicationDeclaration()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
