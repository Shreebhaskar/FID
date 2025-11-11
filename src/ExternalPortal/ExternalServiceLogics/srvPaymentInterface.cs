using Galaxy.APIUtility;
using Galaxy.Common;
using ITGCommonServiceContract;
using PaymentInterface.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalServiceLogics
{
    public class srvPaymentInterface
    {
        private gRPCMetadata _gRPCMetadata;
        private PaymentTransactionService.PaymentTransactionServiceClient _client;

        public srvPaymentInterface()
        {
            try
            {
                string token = Galaxy.SecurityServices.JsonToken.Instance.CurrentUserToken;
                _gRPCMetadata = new gRPCMetadata(token);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public entStringData UpdateOnlinePaymentStatusForManualVerification(long onlinePaymentId, string status)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                entLongStringData lentLongStringData = new entLongStringData()
                {
                    Data = onlinePaymentId,
                    Data1 = status
                };
                using var channel = gRPCChannel.GetChannel("PaymentInterfaceEndPoint");
                _client = new PaymentInterface.Entity.PaymentTransactionService.PaymentTransactionServiceClient(channel);
                lentStringData = _client.UpdateOnlinePaymentResponseCodeByManually(lentLongStringData, _gRPCMetadata.metadata);
            }
            catch (Exception e)
            {
                throw;
            }
            return lentStringData;
        }
    }
}
