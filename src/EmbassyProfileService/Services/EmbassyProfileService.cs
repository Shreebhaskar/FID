using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Grpc.Core;
using ApplicationUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using InternalBusinessLogics;
using Google.Protobuf;
using Galaxy.DBUtility;
using Galaxy.Common;
using ApplicationConstants;
using ITGAdminServiceContract;
using AdminUtility;
using Galaxy.SecurityServices;

namespace EmbassyProfileService
{
    public class EmbassyProfileInternalService : EmbassyEntityService.EmbassyProfileInternalService.EmbassyProfileInternalServiceBase
    {
        public EmbassyProfileInternalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Embassy

        #region Internal

        #region GetEmbassyInitialData

        public override Task<entDDLData> GetEmbassyInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmbassyConstants.Embassy.industry_type_id + ","
                + EmbassyConstants.Embassy.organization_type_id + "," + EmbassyConstants.Embassy.active_inactive_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyIndustryType", EmbassyConstants.Embassy.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyOrganizationType", EmbassyConstants.Embassy.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyStatus", EmbassyConstants.Embassy.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewEmbassySearch

        public override Task<entEmbassySearch> CreateNewEmbassySearch(Empty empty, ServerCallContext context)
        {
            busEmbassySearch lbusEmbassySearch = new busEmbassySearch();
            return Task.FromResult(lbusEmbassySearch.GetProto());
        }
        #endregion

        #region SearchEmbassy

        public override Task<entEmbassySearchResult> SearchEmbassy(entEmbassySearch lEmbassySearch, ServerCallContext context)
        {
            entEmbassySearchResult lentEmbassySearchResult = new entEmbassySearchResult();
            try
            {
                busEmbassySearch lbusEmbassySearch = new busEmbassySearch();
                lbusEmbassySearch.GetBus(lEmbassySearch);
                if (string.IsNullOrEmpty(lbusEmbassySearch.isortcolumn))
                {
                    lbusEmbassySearch.OrderByColumnName = "EMB.EMBASSY_ID";
                    lbusEmbassySearch.Ascending = false;
                }
                busSearchResultSet<busEmbassySearchSet> result = blBase.SearchResultSetByPage<busEmbassySearchSet, busEmbassySearch>(lbusEmbassySearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmbassySearchResult.PlstentEmbassySearchResultset.Add(obj.GetProto());
                    }
                    lentEmbassySearchResult.TotalCount = result.TotalCount;
                    lentEmbassySearchResult.PageNumber = result.PageNumber;
                    lentEmbassySearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmbassySearchResult);
        }
        #endregion

        #region OpenEmbassyWithChilds

        public override Task<entEmbassy> OpenEmbassyWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmbassy.idoBase.embassy_id = lentlongData.Data;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lblEmbassy.OpenEmbassyWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region SaveEmbassyStatus

        public override Task<entEmbassy> SaveEmbassyStatus(entLongStringData lentLongStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                if (lentLongStringData?.Data > 0 && !string.IsNullOrWhiteSpace(lentLongStringData.Data1))
                {
                    lbusEmbassy.idoBase.embassy_id = lentLongStringData.Data;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lblEmbassy.SaveEmbassyStatus(lentLongStringData.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region SaveEmbassy

        public override Task<entEmbassy> SaveEmbassy(entEmbassy lentEmbassy, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                lbusEmbassy.GetBus(lentEmbassy);
                blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                lblEmbassy.SaveEmbassy();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region LoadEmbassyWithChildsByRefNo

        public override Task<entEmbassy> LoadEmbassyWithChildsByRefNo(entStringData lentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                if (lentStringData != null)
                {
                    lbusEmbassy.idoBase.embassy_no = lentStringData.Data;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lblEmbassy.LoadEmbassyWithChildsByRefNo();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region ViewEmbassyDocument

        public override Task<entByteData> ViewEmbassyDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                lbusEmbassyDocuments.idoBase.embassy_document_id = aDocumentId.Data;
                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                byte[] ViewResult = lblEmbassyDocuments.ViewEmbassyDocument();
                lentByteData.ContentType = lbusEmbassyDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #endregion

        #region Common

        #region OpenEmbassyContact

        public override Task<entEmbassyContacts> OpenEmbassyContact(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                lbusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmbassyContacts.idoBase.embassy_contact_id = lentlongData.Data;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.OpenEmbassyContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassyContacts.GetProto());
        }

        #endregion

        #endregion

        #region Comments TAB

        #region Create New Embassy Comments

        public override Task<entEmbassyComments> CreateNewEmbassyComments(Empty empty, ServerCallContext context)
        {
            busEmbassyComments lbusEmbassyComments = new busEmbassyComments();
            return Task.FromResult(lbusEmbassyComments.GetProto());
        }

        #endregion

        #region Save Embassy Comments
        public override async Task<entEmbassyComments> SaveEmbassyComments(entEmbassyComments aentEmbassyComments, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busEmbassyComments lbusEmbassyComments = new busEmbassyComments();
                lbusEmbassyComments.GetBus(aentEmbassyComments);
                lbusEmbassyComments.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassyComments lblEmbassyComments = new blEmbassyComments(lbusEmbassyComments);
                lblEmbassyComments.Save();
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusEmbassyComments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion

      

        #region DownloadViewEmbassyScreenResultData

        public override Task<entByteData> DownloadViewEmbassyScreenResultData(entEmbassySearch aentEmbassySearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busEmbassySearch lbusEmbassySearch = new busEmbassySearch();
                lbusEmbassySearch.GetBus(aentEmbassySearch);
                lbusEmbassySearch.PageNumber = 0;
                lbusEmbassySearch.PageSize = 0;

                ApplicationWrapper.GenerateViewEmbassySearchResultsAsExcel(lbusEmbassySearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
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

        #endregion

        #region CreateNewPermitApplicationSearch

        //   [AllowAnonymous]
        public override Task<entPermitApplicationSearch> CreateNewPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                return Task.FromResult(lbusPermitApplicationSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region SearchPermitApplication

        //   [AllowAnonymous]
        public override Task<entPermitApplicationSearchResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

                busPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busPermitApplicationSearchSet();
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearch.isortcolumn))
                {
                    lbusPermitApplicationSearch.OrderByColumnName = "pa.PERMIT_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                lbusPermitApplicationSearch.Ascending = false;
                lbusPermitApplicationSearch.SetAgentSourceId();

                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(lbusPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPermitApplicationSearchResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion



    }
}
