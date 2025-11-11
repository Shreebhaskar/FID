using Grpc.Core;
using ITGCommonServiceContract;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Google.Protobuf.WellKnownTypes;
using Google.Protobuf;
using Microsoft.AspNetCore.Authorization;
using ITGAdminServiceContract;
using Galaxy.SecurityServices;
using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using AdminUtility;
using PolicePortal.Entity;
using PolicePortal.BusinessObject;
using ApplicationUtility;
using PolicePortal.BusinessLogic;
using PolicePortalServiceLogics;
using JWTUserData = ApplicationConstants.JWTUserData;

namespace PolicePortalService
{
    public class PolicePortalService :PolicePortal.Entity.PolicePortalService.PolicePortalServiceBase
    {
        public PolicePortalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region JWT Token

        [AllowAnonymous]
        public override Task<entStringData> GetJwt(entCredential aentCredentials, ServerCallContext aServerCallContext)
        {
            JWTUserData userdata = new JWTUserData
            {
                user_login_id = aentCredentials.UserLoginId,
                user_serial_id = aentCredentials.UserSerialId,
                user_code = aentCredentials.Clientcode
            };
            string gtr = JsonUtility.SerializeObject(userdata);
            entStringData lStringData = new entStringData();
            lStringData.Data = StorageService.GenerateJWT(gtr, aentCredentials.UserLoginId);
            return Task.FromResult(lStringData);
        }

        #endregion

        #region Police Portal Search

        #region Get Initial Detail For Police Portal Search
        public override Task<entDDLData> GetPolicePortalInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = PolicePortalConstants.PolicePortal.nationality_id + ","     + PolicePortalConstants.PolicePortal.uploaded_document_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", PolicePortalConstants.PolicePortal.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLUploadDocumentStatus", PolicePortalConstants.PolicePortal.uploaded_document_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);             
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region Get Police Portal Search
        public override Task<entPolicePortalSearch> CreateNewPolicePortalSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busPolicePortalSearch lbusPolicePortalSearch = new busPolicePortalSearch();
                return Task.FromResult(lbusPolicePortalSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Search Police Portal
        public override Task<entPolicePortalSearchResult> SearchPolicePortal(entPolicePortalSearch aentPolicePortalSearch, ServerCallContext aServerCallContext)
        {
            entPolicePortalSearchResult lentPolicePortalSearchResult = new entPolicePortalSearchResult();
            try
            {
                busPolicePortalSearch lbusPolicePortalSearch = new busPolicePortalSearch();
                lbusPolicePortalSearch.GetBus(aentPolicePortalSearch);

                busPolicePortalSearchSet lbusPolicePortalSearchSet = new busPolicePortalSearchSet();
                busSearchResultSet<busPolicePortalSearchSet> result = new busSearchResultSet<busPolicePortalSearchSet>();

                if (string.IsNullOrEmpty(lbusPolicePortalSearch.isortcolumn))
                {
                    lbusPolicePortalSearch.OrderByColumnName = "PPUD.POLICE_PORTAL_UPLOAD_DOCUMENT_ID";
                    lbusPolicePortalSearch.Ascending = false;
                }
                result = blBase.SearchResultSetByPage<busPolicePortalSearchSet, busPolicePortalSearch>(lbusPolicePortalSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPolicePortalSearchResult.PlstentPolicePortalSearchResultSet.Add(obj.GetProto());
                    }
                    lentPolicePortalSearchResult.TotalCount = result.TotalCount;
                    lentPolicePortalSearchResult.PageNumber = result.PageNumber;
                    lentPolicePortalSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPolicePortalSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region Download ExportExcel

        public override Task<entByteData> DownloadPolicePortalSearchResultData(entPolicePortalSearch aentPolicePortalSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busPolicePortalSearch lbusPolicePortalSearch = new busPolicePortalSearch();
                blPolicePortalUploadDocument lblPermitApplication = new blPolicePortalUploadDocument(new busPolicePortalUploadDocument());
                lbusPolicePortalSearch.GetBus(aentPolicePortalSearch);
                lbusPolicePortalSearch.PageNumber = 0;
                lbusPolicePortalSearch.PageSize = 0;

                lblPermitApplication.GeneratePolicePortalSearchResultsAsExcel(lbusPolicePortalSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = ApplicationUtility.FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }
                else
                {
                    // Failed to download the CS Code Report. Please try again in a while.
                    lentByteData.Msg = ApplicationWrapper.Messages.SetentErrorMessages(2461);
                }
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion

        #region Create Police Report
        public override Task<entPolicePortalUploadDocument> CreatePoliceReport(Empty request, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
                blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                lblPolicePortalUploadDocument.CreatePoliceReport();
                return Task.FromResult(lbusPolicePortalUploadDocument.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #region Upload Police Report
        public override Task<entPolicePortalUploadDocument> UploadPoliceReport(entPolicePortalUploadDocument aentPolicePortalUploadDocument, ServerCallContext aServerCallContext)
        {
            busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
            try
            {
                ApplicationWrapper.SetUserInfo();
                lbusPolicePortalUploadDocument.GetBus(aentPolicePortalUploadDocument);
                blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                lblPolicePortalUploadDocument.UploadPoliceReport();
                
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPolicePortalUploadDocument.GetProto());
        }
        #endregion

        #region OpenPoliceReport

        public override Task<entPolicePortalUploadDocument> OpenPoliceReport(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
            try
            {               
                if(aentLongData.Data>0)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = aentLongData.Data;
                    blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                    lblPolicePortalUploadDocument.OpenPoliceReport();                    
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPolicePortalUploadDocument.GetProto());
        }

        #endregion

        #region View Police Report

        public override Task<entByteData> ViewPoliceReport(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {

                busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
                lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = aDocumentId.Data;
                blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                byte[] ViewResult = lblPolicePortalUploadDocument.ViewPoliceReport();
                lentByteData.ContentType = lbusPolicePortalUploadDocument.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region DeletePoliceReport

        public override Task<entPolicePortalUploadDocument> DeletePoliceReport(entLongData aentLongData, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
            try
            {
                if (aentLongData.Data > 0)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = aentLongData.Data;
                    blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                    lblPolicePortalUploadDocument.DeletePoliceReport();
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPolicePortalUploadDocument.GetProto());
        }

        #endregion


        public override Task<entUser> AuthenticatePolicePortalUserwithCaptcha(entCredential request, ServerCallContext context)
        {
            entUser lentUser = new entUser();
            try
            {
                PolicePortalServiceLogic lPolicePortalServiceLogic = new PolicePortalServiceLogic();
                lentUser = lPolicePortalServiceLogic.AuthenticateUser(request);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentUser);

        }
        #endregion



    }
}
