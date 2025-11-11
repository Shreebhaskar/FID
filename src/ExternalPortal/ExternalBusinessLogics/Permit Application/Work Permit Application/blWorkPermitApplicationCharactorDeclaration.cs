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
    public class blWorkPermitApplicationCharactorDeclaration : blBase
    {
        public blWorkPermitApplicationCharactorDeclaration(busWorkPermitApplicationCharactorDeclaration abusWorkPermitApplicationCharactorDeclaration) : base(abusWorkPermitApplicationCharactorDeclaration)
        {
            ibusWorkPermitApplicationCharactorDeclaration = abusWorkPermitApplicationCharactorDeclaration;
            iDLBase = new dlBase(abusWorkPermitApplicationCharactorDeclaration.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationCharactorDeclaration ibusWorkPermitApplicationCharactorDeclaration { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveCharacterDeclaration()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveDependentCharacterDeclaration()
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
