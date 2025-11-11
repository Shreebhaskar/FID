using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using ApplicationUtility;
using Google.Protobuf;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;

namespace InternalService
{
    public class EmployerService : ApplicationEntity.EmployerService.EmployerServiceBase
    {
        public EmployerService(IHttpContextAccessor context)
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

        #endregion
    }
}
