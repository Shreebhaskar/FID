using Galaxy.APIUtility;
using Galaxy.Common;
using Grpc.Net.Client;
using Google.Protobuf.WellKnownTypes;
using Galaxy.SecurityServices;
using Master.Entity;
using System;
using Newtonsoft.Json;
using System.Security.Policy;
using Galaxy.DBUtility;
using ApplicationConstants;



namespace PolicePortalServiceUtility
{
    public class PolicePortalServiceUtility
    {
        private gRPCMetadata gRPCMetadata;
        private MasterService.MasterServiceClient? _master_service_client = null; 
        private ITGAdminServiceContract.AdminService.AdminServiceClient? _admin_service_client = null;

        public PolicePortalServiceUtility()
        {
            try
            {
                JWTUserData lJWTUserData = new JWTUserData();
                lJWTUserData = SetStaticUserInfo();
                lJWTUserData.client_code = Galaxy.Common.ConfigurationManager.AppSettings["clientCode"];
                string jsonuser = JsonUtility.SerializeObject(lJWTUserData);
                using var Channel = gRPCChannel.GetChannel("AdminService");
                _admin_service_client = new ITGAdminServiceContract.AdminService.AdminServiceClient(Channel);
                ITGCommonServiceContract.entStringData lentStringData = _admin_service_client.GenerateJWTTokenForService(new ITGCommonServiceContract.entStringData1 { Data = jsonuser, Data1 = lJWTUserData.client_code });
                gRPCMetadata = new gRPCMetadata(lentStringData.Data);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static JWTUserData SetStaticUserInfo()
        {
            JWTUserData lJWTUserData = new JWTUserData();
            DBInfo.iDBInfo.iUserInfo = new UserInfo();
            if (DBInfo.iDBInfo.iUserInfo.userLoginID == null)
            {
                lJWTUserData.user_login_id = "Portal Registration User";
            }

            return lJWTUserData;
        }


        public entDocumentFile SavePortalDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentDocumentFile = _master_service_client.SavePortalDocumentFile(aentDocumentFile, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return aentDocumentFile;
        }
    }
}
