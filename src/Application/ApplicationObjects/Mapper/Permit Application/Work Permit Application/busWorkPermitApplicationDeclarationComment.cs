using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationDeclarationComment
    {
        public void GetBus(entWorkPermitApplicationDeclarationComment aentWorkPermitApplicationDeclarationComment)
        {
            Mapper.GetBus(aentWorkPermitApplicationDeclarationComment, this.idoBase);
        }
        public entWorkPermitApplicationDeclarationComment GetProto()
        {
            entWorkPermitApplicationDeclarationComment lentWorkPermitApplicationDeclarationComment = new entWorkPermitApplicationDeclarationComment();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDeclarationComment);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationDeclarationComment);
            return lentWorkPermitApplicationDeclarationComment;
        }
    }
}
