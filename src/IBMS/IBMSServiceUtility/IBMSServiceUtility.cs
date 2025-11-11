using Galaxy.APIUtility;
using Galaxy.Common;
using Grpc.Net.Client;
using IBMSIntegrationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBMSServiceUtility
{
    public class IBMSServiceUtility
    {
        private gRPCMetadata gRPCMetadata;
        private IBMSIntegrationService.IBMSIntegrationServiceClient? _ibmsintegration_service_client = null;
        public IBMSServiceUtility()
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

        public entGetActiveControversiallist GetControversialList(entGetActiveControversiallistInput aentGetActiveControversiallistInput)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entGetActiveControversiallist lentGetActiveControversiallist = _ibmsintegration_service_client.GetControversialList(aentGetActiveControversiallistInput, gRPCMetadata.metadata);
                    return lentGetActiveControversiallist;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entTravelhistory GetTravelHistory(entTravelhistoryInput aentTravelhistoryInput)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entTravelhistory lentTravelhistory = _ibmsintegration_service_client.GetTravelHistory(aentTravelhistoryInput, gRPCMetadata.metadata);
                    return lentTravelhistory;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entLastTravelRecord CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entLastTravelRecord lentLastTravelRecord = _ibmsintegration_service_client.CheckifPersonLeftCountry(aentLastTravelRecordInput, gRPCMetadata.metadata);
                    return lentLastTravelRecord;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entGetListOfPassportInfo GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entGetListOfPassportInfo lentGetListOfPassportInfo = _ibmsintegration_service_client.GetPassportList(aentGetListOfPassportInfoInput, gRPCMetadata.metadata);
                    return lentGetListOfPassportInfo;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entPermitInfo GetPermitDetails(entPermitInfoInput aentPermitInfoInput)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entPermitInfo lentPermitInfo = _ibmsintegration_service_client.GetPermitDetails(aentPermitInfoInput, gRPCMetadata.metadata);
                    return lentPermitInfo;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entCreateOrUpdatePermitResponse UpdatePermitDetails(entCreateOrUpdatePermitRequest aentCreateOrUpdatePermitRequest)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                {
                    _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
                    entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = _ibmsintegration_service_client.updatePermit(aentCreateOrUpdatePermitRequest, gRPCMetadata.metadata);
                    return lentCreateOrUpdatePermitResponse;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        //public entCreatePermit CreatePermit(entCreatePermitInput aentCreatePermitInput)
        //{
        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("IBMSServiceEndPoint");
        //        {
        //            _ibmsintegration_service_client = new IBMSIntegrationService.IBMSIntegrationServiceClient(channel1);
        //            entCreatePermit lentCreatePermit = _ibmsintegration_service_client.CreatePermitApplication(aentCreatePermitInput, gRPCMetadata.metadata);
        //            return lentCreatePermit;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}


