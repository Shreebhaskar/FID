using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationCharactorDeclaration : blBase
    {
        public blStudyPermitApplicationCharactorDeclaration(busStudyPermitApplicationCharactorDeclaration abusStudyPermitApplicationCharactorDeclaration) : base(abusStudyPermitApplicationCharactorDeclaration)
        {
            ibusStudyPermitApplicationCharactorDeclaration = abusStudyPermitApplicationCharactorDeclaration;
            iDLBase = new dlBase(abusStudyPermitApplicationCharactorDeclaration.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationCharactorDeclaration ibusStudyPermitApplicationCharactorDeclaration { get; private set; }

        public void SaveCharacterDeclaration()
        {
            try
            {
                if (ibusStudyPermitApplicationCharactorDeclaration != null && ibusStudyPermitApplicationCharactorDeclaration.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
