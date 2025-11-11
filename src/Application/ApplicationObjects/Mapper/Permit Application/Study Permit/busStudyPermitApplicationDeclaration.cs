using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationDeclaration 
    {
        public void GetBus(entStudyPermitApplicationDeclaration aentStudyPermitApplicationDeclaration)
        {
            Mapper.GetBus(aentStudyPermitApplicationDeclaration, this.idoBase);
        }

        public entStudyPermitApplicationDeclaration GetProto()
        {
            entStudyPermitApplicationDeclaration lentStudyPermitApplicationDeclaration = new entStudyPermitApplicationDeclaration();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationDeclaration);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationDeclaration);
            return lentStudyPermitApplicationDeclaration;
        }
    }
}
