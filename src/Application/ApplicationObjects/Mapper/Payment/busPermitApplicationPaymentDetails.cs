using ApplicationEntity;
using Galaxy.Common;
using PaymentEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationPaymentDetails
    {
        public entPermitApplicationPaymentDetails GetProt()
        {
            entPermitApplicationPaymentDetails lentPermitApplicationPaymentDetails = new entPermitApplicationPaymentDetails();
            Mapper.GetProto(this, lentPermitApplicationPaymentDetails);
            return lentPermitApplicationPaymentDetails;
        }
    }
}
