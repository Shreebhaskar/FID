using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busQualifiedEmployer  
    {
        public void GetBus(entQualifiedEmployer aentQualifiedEmployer)
        {
            Mapper.GetBus(aentQualifiedEmployer, this.idoBase);
        }
        public entQualifiedEmployer GetProto()
        {
            entQualifiedEmployer aentQualifiedEmployer = new entQualifiedEmployer();
            Mapper.GetProto(this.idoBase, aentQualifiedEmployer);
            CommonMapper.SetMessages(this, aentQualifiedEmployer);
            return aentQualifiedEmployer;
        }
    }
}
