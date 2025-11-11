using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busWorkPermitApplicationGroup
    {
        public void GetBus(entWorkPermitApplicationGroup aentWorkPermitApplicationGroup)
        {
            Mapper.GetBus(aentWorkPermitApplicationGroup, this.idoBase);
        }

        public entWorkPermitApplicationGroup GetProto()
        {
            entWorkPermitApplicationGroup lentWorkPermitApplicationGroup = new entWorkPermitApplicationGroup();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationGroup);

           CommonMapper.SetMessages(this, lentWorkPermitApplicationGroup);

            return lentWorkPermitApplicationGroup;
        }
    }
}
