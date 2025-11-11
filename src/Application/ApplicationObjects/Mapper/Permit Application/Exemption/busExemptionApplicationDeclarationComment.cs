using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationDeclarationComment
    {
        public void GetBus(entExemptionApplicationDeclarationComment aentExemptionApplicationDeclarationComment)
        {
            Mapper.GetBus(aentExemptionApplicationDeclarationComment, this.idoBase);
        }
        public entExemptionApplicationDeclarationComment GetProto()
        {
            entExemptionApplicationDeclarationComment lentExemptionApplicationDeclarationComment = new entExemptionApplicationDeclarationComment();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationDeclarationComment);
            CommonMapper.SetMessages(this, lentExemptionApplicationDeclarationComment);
            return lentExemptionApplicationDeclarationComment;
        }
    }
}
