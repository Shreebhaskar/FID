using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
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
    }
}
