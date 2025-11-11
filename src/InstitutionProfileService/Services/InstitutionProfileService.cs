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

namespace InstitutionProfileService
{
    public class InstitutionProfileInternalService : InstitutionEntityService.InstitutionProfileInternalService.InstitutionProfileInternalServiceBase
    {
        public InstitutionProfileInternalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Institution

        #region Internal

        #region GetInstitutionInitialData

        public override Task<entDDLData> GetInstitutionInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = InstitutionConstants.Institution.industry_type_id + ","
                + InstitutionConstants.Institution.organization_type_id + "," + InstitutionConstants.Institution.active_inactive_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionIndustryType", InstitutionConstants.Institution.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionOrganizationType", InstitutionConstants.Institution.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionStatus", InstitutionConstants.Institution.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewInstitutionSearch

        public override Task<entInstitutionSearch> CreateNewInstitutionSearch(Empty empty, ServerCallContext context)
        {
            busInstitutionSearch lbusInstitutionSearch = new busInstitutionSearch();
            return Task.FromResult(lbusInstitutionSearch.GetProto());
        }
        #endregion

        #region SearchInstitution

        public override Task<entInstitutionSearchResult> SearchInstitution(entInstitutionSearch lInstitutionSearch, ServerCallContext context)
        {
            entInstitutionSearchResult lentInstitutionSearchResult = new entInstitutionSearchResult();
            try
            {
                busInstitutionSearch lbusInstitutionSearch = new busInstitutionSearch();
                lbusInstitutionSearch.GetBus(lInstitutionSearch);
                if (string.IsNullOrEmpty(lbusInstitutionSearch.isortcolumn))
                {
                    lbusInstitutionSearch.OrderByColumnName = "INS.INSTITUTION_ID";
                    lbusInstitutionSearch.Ascending = false;
                }
                busSearchResultSet<busInstitutionSearchSet> result = blBase.SearchResultSetByPage<busInstitutionSearchSet, busInstitutionSearch>(lbusInstitutionSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentInstitutionSearchResult.PlstentInstitutionSearchResultset.Add(obj.GetProto());
                    }
                    lentInstitutionSearchResult.TotalCount = result.TotalCount;
                    lentInstitutionSearchResult.PageNumber = result.PageNumber;
                    lentInstitutionSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInstitutionSearchResult);
        }
        #endregion

        #region OpenInstitutionWithChilds

        public override Task<entInstitution> OpenInstitutionWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusInstitution.idoBase.institution_id = lentlongData.Data;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lblInstitution.OpenInstitutionWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region SaveInstitutionStatus

        public override Task<entInstitution> SaveInstitutionStatus(entLongStringData lentLongStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                if (lentLongStringData?.Data > 0 && !string.IsNullOrWhiteSpace(lentLongStringData.Data1))
                {
                    lbusInstitution.idoBase.institution_id = lentLongStringData.Data;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lblInstitution.SaveInstitutionStatus(lentLongStringData.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region SaveInstitution

        public override Task<entInstitution> SaveInstitution(entInstitution lentInstitution, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                lbusInstitution.GetBus(lentInstitution);
                blInstitution lblInstitution = new blInstitution(lbusInstitution);
                lblInstitution.SaveInstitution();
               
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region LoadInstitutionWithChildsByRefNo

        public override Task<entInstitution> LoadInstitutionWithChildsByRefNo(entStringData lentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                if (lentStringData != null)
                {
                    lbusInstitution.idoBase.institution_no = lentStringData.Data;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lblInstitution.LoadInstitutionWithChildsByRefNo();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region ViewInstitutionDocument

        public override Task<entByteData> ViewInstitutionDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                lbusInstitutionDocuments.idoBase.institution_document_id = aDocumentId.Data;
                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                byte[] ViewResult = lblInstitutionDocuments.ViewInstitutionDocument();
                lentByteData.ContentType = lbusInstitutionDocuments.ientDocumentFile.DocumentType;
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

        #region OpenInstitutionContact

        public override Task<entInstitutionContacts> OpenInstitutionContact(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                lbusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusInstitutionContacts.idoBase.institution_contact_id = lentlongData.Data;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.OpenInstitutionContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitutionContacts.GetProto());
        }

        #endregion

        #endregion

        #region Comments TAB

        #region Create New Institution Comments

        public override Task<entInstitutionComments> CreateNewInstitutionComments(Empty empty, ServerCallContext context)
        {
            busInstitutionComments lbusInstitutionComments = new busInstitutionComments();
            return Task.FromResult(lbusInstitutionComments.GetProto());
        }

        #endregion

        #region Save Institution Comments
        public override async Task<entInstitutionComments> SaveInstitutionComments(entInstitutionComments aentInstitutionComments, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busInstitutionComments lbusInstitutionComments = new busInstitutionComments();
                lbusInstitutionComments.GetBus(aentInstitutionComments);
                lbusInstitutionComments.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitutionComments lblInstitutionComments = new blInstitutionComments(lbusInstitutionComments);
                lblInstitutionComments.Save();
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusInstitutionComments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion

      

        #region DownloadViewInstitutionScreenResultData

        public override Task<entByteData> DownloadViewInstitutionScreenResultData(entInstitutionSearch aentInstitutionSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busInstitutionSearch lbusInstitutionSearch = new busInstitutionSearch();
                lbusInstitutionSearch.GetBus(aentInstitutionSearch);
                lbusInstitutionSearch.PageNumber = 0;
                lbusInstitutionSearch.PageSize = 0;

                ApplicationWrapper.GenerateViewInstitutionSearchResultsAsExcel(lbusInstitutionSearch, out string lFileName, out byte[] lbyte);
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
