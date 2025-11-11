using Galaxy.APIUtility;
using Galaxy.Common;
using IBMSIntegrationEntity;

namespace IBMS_BatchService
{
    public class IBMSServiceEndPoint
    {
        private gRPCMetadata _gRPCMetadata;
        public IBMSServiceEndPoint()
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

        public entCreatePermitApplicationResponse CreatePermitApplication(entCreatePermitApplicationRequest input)
        {
            entCreatePermitApplicationResponse lentCreatePermitApplicationResponse = new entCreatePermitApplicationResponse();
            try
            {
                using(var channel = gRPCChannel.GetChannel("IBMSIntegrationServiceEndPoint"))
                {
                    var client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel);
                    lentCreatePermitApplicationResponse = client.CreatePermitApplication(input);
                }
            }
            catch(Exception e)
            {
                throw e;
            }
            return lentCreatePermitApplicationResponse;
        }
        public entCreateOrUpdatePermitResponse CreateOrUpdatePermit(entCreateOrUpdatePermitRequest input)
        {
            entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = new entCreateOrUpdatePermitResponse();
            try
            {
                using (var channel = gRPCChannel.GetChannel("IBMSIntegrationServiceEndPoint"))
                {
                    var client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel);
                    lentCreateOrUpdatePermitResponse = client.updatePermit(input);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentCreateOrUpdatePermitResponse;
        }


        public entPermitInfo GetPermitDetails(entPermitInfoInput input)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                using (var channel = gRPCChannel.GetChannel("IBMSIntegrationServiceEndPoint"))
                {
                    var client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel);
                    lentPermitInfo = client.GetPermitDetails(input);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentPermitInfo;
        }
    }
}
