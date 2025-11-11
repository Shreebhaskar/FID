using PayGalax.BusinessObjects;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public static class PaymentTransactionFactory
    {
        public static IPaymentProcessing? GetPaymentTransactionByProvider(string provider_type_value)
        {
            IPaymentProcessing? iPaymentProcessing = null;
            switch (provider_type_value)
            {
                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYP_MPISA:
                    iPaymentProcessing = new blMPaisaTransaction(new busMPaisaTransaction());
                    break;

                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_MYCASH:
                    iPaymentProcessing = new blMyCashTransaction(new busMyCashTransaction());
                    break;

                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_BSP_DEB_CRD:
                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_VISA:
                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_MASTER:
                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_AME_EXP:
                case PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_DIN_CLB:
                    iPaymentProcessing = new blBSPTransaction(new busBSPTransaction());
                    break;

                default:
                    throw new ArgumentNullException("Please select provider type.");
            }
            return iPaymentProcessing;
        }
    }
}
