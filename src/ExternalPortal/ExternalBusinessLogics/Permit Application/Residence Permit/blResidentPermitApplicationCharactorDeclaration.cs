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

namespace ExternalBusinessLogics
{
  
    [DataContract]
    [Serializable]
    public class blResidentPermitApplicationCharactorDeclaration : blBase
    {
        public blResidentPermitApplicationCharactorDeclaration(busResidentPermitApplicationCharactorDeclaration abusResidentPermitApplicationCharactorDeclaration) : base(abusResidentPermitApplicationCharactorDeclaration)
        {
            ibusResidentPermitApplicationCharactorDeclaration = abusResidentPermitApplicationCharactorDeclaration;
            iDLBase = new dlBase(abusResidentPermitApplicationCharactorDeclaration.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclaration ibusResidentPermitApplicationCharactorDeclaration { get; private set; }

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
    }
}
