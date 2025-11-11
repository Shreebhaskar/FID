using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busUserAdminMessage
    {
        public void GetBus(entUserAdminMessage aentUserAdminMessage)
        {
            Mapper.GetBus(aentUserAdminMessage, this.idoBase);

        }

        public entUserAdminMessage GetProto()
        {
            entUserAdminMessage lentUserAdminMessage = new entUserAdminMessage();
            Mapper.GetProto(this.idoBase, lentUserAdminMessage);

            CommonMapper.SetMessages(this, lentUserAdminMessage);
            return lentUserAdminMessage;
        }
    }
}
