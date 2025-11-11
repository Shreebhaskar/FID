using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationTermsAndConditions
    {
        public void GetBus(entResidentPermitApplicationTermsAndConditions aentResidentPermitApplicationTermsAndConditions)
        {
            Mapper.GetBus(aentResidentPermitApplicationTermsAndConditions, this.idoBase);
        }

        public entResidentPermitApplicationTermsAndConditions GetProto()
        {
            entResidentPermitApplicationTermsAndConditions lentResidentPermitApplicationTermsAndConditions = new entResidentPermitApplicationTermsAndConditions();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationTermsAndConditions);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationTermsAndConditions);
            return lentResidentPermitApplicationTermsAndConditions;
        }
    }
}
