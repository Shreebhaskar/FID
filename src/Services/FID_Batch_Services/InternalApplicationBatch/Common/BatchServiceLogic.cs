

using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.APIUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Grpc.Net.Client;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using PermitApplicationEntityService;
using static InternalApplicationBatch.InterAppBatchConstants.Common;

namespace InternalApplicationBatch
{
    public class BatchServiceLogic
    {
        private gRPCMetadata gRPCMetadata;
        private AdminService.AdminServiceClient? _admin_service_client = null;

        public BatchServiceLogic(string batch_user_name)
        {
            JWTUserData lJWTUserData = new JWTUserData();

            try
            {
                lJWTUserData = GetLoginInfoHardCore(batch_user_name);
                string gtr = JsonUtility.SerializeObject(lJWTUserData);
                JsonToken.Instance.CurrentUserToken = StorageService.GenerateJWT(gtr, lJWTUserData.user_login_id);
                gRPCMetadata = new gRPCMetadata(JsonToken.Instance.CurrentUserToken);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        public JWTUserData GetLoginInfoHardCore(string batch_user_name = null)
        {
            JWTUserData lJWTUserData = new JWTUserData();
            if (!string.IsNullOrWhiteSpace(batch_user_name))
            {
                lJWTUserData.user_login_id = batch_user_name;
            }
            else
            {
                lJWTUserData.user_login_id = "BatchUser";
            }
            return lJWTUserData;
        }

        #region Admin
        public entconfigValueList GetAllConfigValuesByConfigId(int aintConfigId)
        {
            entconfigValueList lentConfigValueList = new entconfigValueList();
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                {
                    entIntData lentIntData = new entIntData();
                    lentIntData.Data = aintConfigId;
                    _admin_service_client = new AdminService.AdminServiceClient(channel1);
                    lentConfigValueList = _admin_service_client.GetConfigValuesonConfigID(lentIntData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigValueList;
        }
        public entConfigMetaDataList GetConfigMetaDataByConfigIdConfigValue(int configid, string configconst)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entIntStringData lentIntStringData = new entIntStringData();
            lentIntStringData.Data1 = configid;
            lentIntStringData.Data2 = configconst;

            try
            {
                if (lentIntStringData.Data1 > 0)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigMetaDataList;
        }

        public entConfigMetaDataList SaveConfigMetaData(entConfigMetaData lentConfigMetaData)
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();

            try
            {
                if (lentConfigMetaData != null)
                {
                    using GrpcChannel channel1 = gRPCChannel.GetChannel("AdminService");
                    {
                        _admin_service_client = new AdminService.AdminServiceClient(channel1);
                        lentConfigMetaDataList = _admin_service_client.SaveConfigMetaData(lentConfigMetaData, gRPCMetadata.metadata);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentConfigMetaDataList;
        }

        #endregion
    }
}
