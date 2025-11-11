using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationDeclaration : blBase
    {
        public blStudyPermitApplicationDeclaration(busStudyPermitApplicationDeclaration abusStudyPermitApplicationDeclaration) : base(abusStudyPermitApplicationDeclaration)
        {
            ibusStudyPermitApplicationDeclaration = abusStudyPermitApplicationDeclaration;
            iDLBase = new dlBase(abusStudyPermitApplicationDeclaration.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationDeclaration ibusStudyPermitApplicationDeclaration { get; private set; }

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
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
