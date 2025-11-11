using ApplicationEntity;
using Galaxy.APIUtility;
using Galaxy.Common;
using Grpc.Net.Client;
using ITGCommonServiceContract;
using Master.Entity;
using PermitApplicationEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalServiceLogics
{
    public class srvWorkPermitApproval
    {
        private gRPCMetadata gRPCMetadata;

        public srvWorkPermitApproval()
        {
            try
            {
                string token = Galaxy.SecurityServices.JsonToken.Instance.CurrentUserToken;
                gRPCMetadata = new gRPCMetadata(token);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void UpdateWorkPermitApplicationStatus(long workPermitApplicationId)
        {
            entPermitApplication lentPermitApplication = new entPermitApplication();
            try
            {
                entLongData request = new entLongData() { Data = workPermitApplicationId };
                using GrpcChannel channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint");
                {
                    var client = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    client.UpdatePermitApplicationAfterPayment(request, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
