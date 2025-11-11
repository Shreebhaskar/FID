using DMSRestAPIIntegration;
using ExternalEntity;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace PortalRegistrationService
{
    [Authorize]
    public class DMSService : ExternalEntity.DMSService.DMSServiceBase
    {
        public DMSService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> GetLoginSessionID(Empty empty, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.GetLoginSessionID();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> GetTheFolderDetailsByFolderName(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.GetTheFolderDetailsByFolderName(aentPassingParams.StrData1, aentPassingParams.StrData2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> CheckWhetherPermissionsForUserInFolder(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.CheckWhetherPermissionsForUserInFolder(aentPassingParams.StrData1, aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> GetAllDocumentTypes(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.GetAllDocumentTypes(aentPassingParams.StrData1, aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> GetAllIndicesOfDocumentType(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.GetAllIndicesOfDocumentType(aentPassingParams.StrData1, aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> LogOutTheLoggedInUserBySessionId(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.LogOutTheLoggedInUserBySessionId(aentPassingParams.StrData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> SaveDocumentInContentVerse(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                busIndiceValue lbusIndiceValue = new busIndiceValue();
                lentStringData.Data = blDMS.SaveDocumentInContentVerse(aentPassingParams.StrData1, aentPassingParams.LngData1, aentPassingParams.LngData2, aentPassingParams.StrData2, aentPassingParams.StrData3, aentPassingParams.StrArrData1.ToList(), lbusIndiceValue);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> SaveDocumentInContentVerseInSingleMethod(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                busIndiceValue lbusIndiceValue = new busIndiceValue();
                lbusIndiceValue.expiry_date = DateTime.Now;
                lbusIndiceValue.document_no = aentPassingParams.StrData3;
                lentStringData.Data = blDMS.SaveDocumentInContentVerseInSingleMethod(aentPassingParams.StrData1, aentPassingParams.StrArrData1.ToList(), aentPassingParams.StrData2, aentPassingParams.LngData1, lbusIndiceValue);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> DownloadDocumentFromContentVerse(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.DownloadDocumentFromContentVerse(aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> CreateNewNode(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.CreateNewNode(aentPassingParams.LngData1, aentPassingParams.StrData1, aentPassingParams.StrData2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> RenameNode(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.RenameNode(aentPassingParams.LngData1, aentPassingParams.StrData1, aentPassingParams.StrData2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> UpdateDocumentMetaDataValues(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.UpdateDocumentMetaDataValues(aentPassingParams.LngData1, aentPassingParams.LngData2, aentPassingParams.LngData3, aentPassingParams.StrData1, aentPassingParams.IntData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> DeleteDocument(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.DeleteDocument(aentPassingParams.StrData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> DeleteNode(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.DeleteNode(aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> MoveDocumentToAnotherFolder(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.MoveDocumentToAnotherFolder(aentPassingParams.StrData1, aentPassingParams.LngData1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> CopyDocumentandFoldertoAnotherFolder(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.CopyDocumentandFoldertoAnotherFolder(aentPassingParams.LngData1, aentPassingParams.LngData2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> MoveFolderToAnotherFolder(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.MoveFolderToAnotherFolder(aentPassingParams.LngData1, aentPassingParams.LngData2);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }

        [AllowAnonymous]
        public override Task<entStringDataDMS> GetNodeData(entPassingParamsDMS aentPassingParams, ServerCallContext context)
        {
            entStringDataDMS lentStringData = new entStringDataDMS();
            try
            {
                lentStringData.Data = blDMS.GetNodeData(aentPassingParams.LngData1, aentPassingParams.LngData2, aentPassingParams.LngData3);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lentStringData);

        }
    }
}
