using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using ApplicationEntity;
using Galaxy.Common;
using Google.Protobuf;
using Galaxy.BaseModules;
using AdminUtility;
using ApplicationUtility;
using InternalBusinessLogics;

namespace EmployerProfileService
{
    public class EmployerProfileInternalService :EmployerEntityService.EmployerProfileInternalService.EmployerProfileInternalServiceBase
    {
        public EmployerProfileInternalService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Employer

        #region Internal

        #region GetEmployerInitialData

        public override Task<entDDLData> GetEmployerInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerConstants.Employer.industry_type_id + ","
                + EmployerConstants.Employer.organization_type_id + "," + EmployerConstants.Employer.active_inactive_status_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustryType", EmployerConstants.Employer.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerOrganizationType", EmployerConstants.Employer.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerStatus", EmployerConstants.Employer.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewEmployerSearch

        public override Task<entEmployerSearch> CreateNewEmployerSearch(Empty empty, ServerCallContext context)
        {
            busEmployerSearch lbusEmployerSearch = new busEmployerSearch();
            return Task.FromResult(lbusEmployerSearch.GetProto());
        }
        #endregion

        #region SearchEmployer

        public override Task<entEmployerSearchResult> SearchEmployer(entEmployerSearch lEmployerSearch, ServerCallContext context)
        {
            entEmployerSearchResult lentEmployerSearchResult = new entEmployerSearchResult();
            try
            {
                busEmployerSearch lbusEmployerSearch = new busEmployerSearch();
                lbusEmployerSearch.GetBus(lEmployerSearch);
                if (string.IsNullOrEmpty(lbusEmployerSearch.isortcolumn))
                {
                    lbusEmployerSearch.OrderByColumnName = "EMP.EMPLOYER_ID";
                    lbusEmployerSearch.Ascending = false;
                }
                busSearchResultSet<busEmployerSearchSet> result = blBase.SearchResultSetByPage<busEmployerSearchSet, busEmployerSearch>(lbusEmployerSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerSearchResult.PlstentEmployerSearchResultset.Add(obj.GetProto());
                    }
                    lentEmployerSearchResult.TotalCount = result.TotalCount;
                    lentEmployerSearchResult.PageNumber = result.PageNumber;
                    lentEmployerSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerSearchResult);
        }
        #endregion

        #region OpenEmployerWithChilds

        public override Task<entEmployer> OpenEmployerWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmployer.idoBase.employer_id = lentlongData.Data;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lblEmployer.OpenEmployerWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region SaveEmployerStatus

        public override Task<entEmployer> SaveEmployerStatus(entLongStringData lentLongStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                if (lentLongStringData?.Data > 0 && !string.IsNullOrWhiteSpace(lentLongStringData.Data1))
                {
                    lbusEmployer.idoBase.employer_id = lentLongStringData.Data;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lblEmployer.SaveEmployerStatus(lentLongStringData.Data1);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region LoadEmployerWithChildsByRefNo

        public override Task<entEmployer> LoadEmployerWithChildsByRefNo(entStringData lentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                if (lentStringData != null)
                {
                    lbusEmployer.idoBase.employer_no = lentStringData.Data;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lblEmployer.LoadEmployerWithChildsByRefNo();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region ViewEmployerDocument

        public override Task<entByteData> ViewEmployerDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetUserInfo();
            try
            {
                busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                lbusEmployerDocuments.idoBase.employer_document_id = aDocumentId.Data;
                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                byte[] ViewResult = lblEmployerDocuments.ViewEmployerDocument();
                lentByteData.ContentType = lbusEmployerDocuments.ientDocumentFile.DocumentType;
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

        #region OpenEmployerContact

        public override Task<entEmployerContacts> OpenEmployerContact(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployerContacts.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmployerContacts.idoBase.employer_contact_id = lentlongData.Data;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.OpenEmployerContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

        #endregion

        #endregion

        #region Comments TAB

        #region Create New Employer Comments

        public override Task<entEmployerComments> CreateNewEmployerComments(Empty empty, ServerCallContext context)
        {
            busEmployerComments lbusEmployerComments = new busEmployerComments();
            return Task.FromResult(lbusEmployerComments.GetProto());
        }

        #endregion

        #region Save Employer Comments
        public override async Task<entEmployerComments> SaveEmployerComments(entEmployerComments aentEmployerComments, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busEmployerComments lbusEmployerComments = new busEmployerComments();
                lbusEmployerComments.GetBus(aentEmployerComments);
                lbusEmployerComments.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerComments lblEmployerComments = new blEmployerComments(lbusEmployerComments);
                lblEmployerComments.Save();
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusEmployerComments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion


        //#region Employer Resend Link

        //public override async Task<entEmployer> EmployerResendLink(entEmployer aentEmployer, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        DBInfo.iDBInfo.BeginTransaction();
        //        busEmployer lbusEmployer = new busEmployer();
        //        lbusEmployer.GetBus(aentEmployer);
        //        lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
        //        blEmployer lblEmployer = new blEmployer(lbusEmployer);
        //        lblEmployer.EmployerResendLink();
        //        DBInfo.iDBInfo.EndTransaction();
        //        return await Task.FromResult(lbusEmployer.GetProto());
        //    }
        //    catch (Exception ex)
        //    {
        //        DBInfo.iDBInfo.RollbackTransaction();
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Qualified Employer

        #region Create  New Qualified EmployerSearch
        public override Task<entQualifiedEmployerSearch> CreateNewQualifiedEmployerSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new busQualifiedEmployerSearch().GetProto());
        }
        #endregion

        #region Search Qualified Employer
        public override Task<entQualifiedEmployerSearchResult> SearchQualifiedEmployer(entQualifiedEmployerSearch request, ServerCallContext context)
        {
          
            busSearchResultSet<busQualifiedEmployerSearchResultSet> result = new busSearchResultSet<busQualifiedEmployerSearchResultSet>();
            try
            {
                busQualifiedEmployerSearch lbusQualifiedEmployerSearch = new busQualifiedEmployerSearch();

                if (string.IsNullOrEmpty(lbusQualifiedEmployerSearch.istrSortColumn))
                {
                    lbusQualifiedEmployerSearch.GetBus(request);
                    lbusQualifiedEmployerSearch.OrderByColumnName = "QE.QUALIFIED_EMPLOYER_ID";
                    lbusQualifiedEmployerSearch.Ascending = false;
                }

                result = blBase.SearchResultSetByPage<busQualifiedEmployerSearchResultSet, busQualifiedEmployerSearch>(lbusQualifiedEmployerSearch);
               
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(new busQualifiedEmployerSearchResult().GetProto(result));
        }
        #endregion

        #region Create New Qualified Employer

        public override Task<entQualifiedEmployer> CreateNewQualifiedEmployer(Empty empty, ServerCallContext context)
        {
            busQualifiedEmployer lbusQualifiedEmployer = new busQualifiedEmployer();
            try
            {
                blQualifiedEmployer lblQualifiedEmployer = new blQualifiedEmployer(lbusQualifiedEmployer);
                lblQualifiedEmployer.CreateNewQualifiedEmployer();
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusQualifiedEmployer.GetProto());
        }
        #endregion

        #region Save Employer Comments
        public override  Task<entQualifiedEmployer> SaveQualifiedEmployer(entQualifiedEmployer aentQualifiedEmployer, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            busQualifiedEmployer lbusQualifiedEmployer = new busQualifiedEmployer();

            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lbusQualifiedEmployer.GetBus(aentQualifiedEmployer);
                lbusQualifiedEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                blQualifiedEmployer lblQualifiedEmployer = new blQualifiedEmployer(lbusQualifiedEmployer);
                lblQualifiedEmployer.SaveQualifiedEmployer();
                if (lbusQualifiedEmployer.errorMsgList == null || lbusQualifiedEmployer.errorMsgList.Count == 0)
                {
                    DBInfo.iDBInfo.EndTransaction();
                }
                else
                {
                    DBInfo.iDBInfo.RollbackTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusQualifiedEmployer.GetProto());

        }
        #endregion

        #region Open Qualified Employer

        public override Task<entQualifiedEmployer> OpenQualifiedEmployer(entLongData aentlongData, ServerCallContext context)
        {
           ApplicationWrapper.SetUserInfo();

            busQualifiedEmployer lbusQualifiedEmployer = new busQualifiedEmployer();
            try
            {
                if (aentlongData.Data > 0)
                {
                    lbusQualifiedEmployer.errorMsgList = new List<uMessage>();
                    lbusQualifiedEmployer.idoBase.qualified_employer_id = aentlongData.Data;
                    lbusQualifiedEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blQualifiedEmployer lblQualifiedEmployer = new blQualifiedEmployer(lbusQualifiedEmployer);
                    lblQualifiedEmployer.OpenQualifiedEmployer();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusQualifiedEmployer.GetProto());
        }
        #endregion

        #region DeleteQualifiedEmployer

        public override Task<entQualifiedEmployer> DeleteQualifiedEmployer(entLongData aentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();

            busQualifiedEmployer lbusQualifiedEmployer = new busQualifiedEmployer();
            try
            {
                if (aentlongData.Data > 0)
                {
                    lbusQualifiedEmployer.errorMsgList = new List<uMessage>();
                    lbusQualifiedEmployer.idoBase.qualified_employer_id = aentlongData.Data;
                    lbusQualifiedEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blQualifiedEmployer lblQualifiedEmployer = new blQualifiedEmployer(lbusQualifiedEmployer);
                    lblQualifiedEmployer.DeleteQualifiedEmployer();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusQualifiedEmployer.GetProto());
        }
        #endregion

        #endregion

        #region DownloadViewEmployerScreenResultData

        public override Task<entByteData> DownloadViewEmployerScreenResultData(entEmployerSearch aentEmployerSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busEmployerSearch lbusEmployerSearch = new busEmployerSearch();
                lbusEmployerSearch.GetBus(aentEmployerSearch);
                lbusEmployerSearch.PageNumber = 0;
                lbusEmployerSearch.PageSize = 0;

                ApplicationWrapper.GenerateViewEmployerSearchResultsAsExcel(lbusEmployerSearch, out string lFileName, out byte[] lbyte);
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


        #region CreateNewEmployerAgentLinkSearch


        //   [AllowAnonymous]
        public override Task<entEmployerAgentLinkSearch> CreateNewEmployerAgentLinkSearch(Empty empty, ServerCallContext context)
        {
            busEmployerAgentLinkSearch lbusEmployerAgentLinkSearch = new busEmployerAgentLinkSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerAgentLinkSearch.GetProto());
        }
        #endregion

        #region SearchEmployerAgentLink

        //   [AllowAnonymous]
        public override Task<entEmployerAgentLinkSearchResult> SearchEmployerAgentLink(entEmployerAgentLinkSearch lEmployerAgentLinkSearch, ServerCallContext context)
        {
            entEmployerAgentLinkSearchResult lentEmployerAgentLinkSearchResult = new entEmployerAgentLinkSearchResult();
            try
            {
                busEmployerAgentLinkSearch lbusEmployerAgentLinkSearch = new busEmployerAgentLinkSearch();
                lbusEmployerAgentLinkSearch.GetBus(lEmployerAgentLinkSearch);
                if (string.IsNullOrEmpty(lbusEmployerAgentLinkSearch.isortcolumn))
                {
                    lbusEmployerAgentLinkSearch.OrderByColumnName = "EAL.EMPLOYER_AGENT_LINK_ID";
                    lbusEmployerAgentLinkSearch.Ascending = false;
                }
                busSearchResultSet<busEmployerAgentLinkSearchSet> result = blBase.SearchResultSetByPage<busEmployerAgentLinkSearchSet, busEmployerAgentLinkSearch>(lbusEmployerAgentLinkSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerAgentLinkSearchResult.PlstentEmployerAgentLinkSearchResultset.Add(obj.GetProto());
                    }
                    lentEmployerAgentLinkSearchResult.TotalCount = result.TotalCount;
                    lentEmployerAgentLinkSearchResult.PageNumber = result.PageNumber;
                    lentEmployerAgentLinkSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerAgentLinkSearchResult);
        }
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


        #region SaveEmployer

        public override Task<entEmployer> SaveEmployer(entEmployer lentEmployer, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                lbusEmployer.GetBus(lentEmployer);
                blEmployer lblEmployer = new blEmployer(lbusEmployer);
                lblEmployer.SaveEmployer();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

    }
}
