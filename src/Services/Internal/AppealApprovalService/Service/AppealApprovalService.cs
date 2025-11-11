using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;

namespace AppealApprovalService
{
    public class AppealApprovalService:AppealApprovalEntity.AppealApprovalService.AppealApprovalServiceBase
    {
        public AppealApprovalService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region Appeal Application Search

        #region Get Initial Detail For Appeal Application Search
        public override Task<entDDLData> GetAppealApplicationSearchInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id
     + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppealIndustryType", PermitApplicationConstants.PermitApplication.industry_type_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppealOrganizationType", PermitApplicationConstants.PermitApplication.organization_type_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppealStatus", PermitApplicationConstants.PermitApplication.status_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                //lentDDL = new entDDL().GetConfigValuesfromlist("DDLAppealSearchStatus", PermitApplicationConstants.PermitApplication.search_status_id, lentconfigValueList);
                //lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCity_Village", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region Get Appeal Application Search
        public override Task<entPermitApplicationSearch> GetAppealApplicationSearch(Empty request, ServerCallContext aServerCallContext)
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

        #region Search Appeal Application
        public override Task<entPermitApplicationSearchResult> SearchAppealApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResults = new entPermitApplicationSearchResult();
            try
            {
                busPermitApplicationSearch lbusPermitApplicationSearch = new busPermitApplicationSearch();
                lbusPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

                busPermitApplicationSearchSet lbusPermitApplicationSearchSet = new busPermitApplicationSearchSet();
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();

                if (string.IsNullOrEmpty(lbusPermitApplicationSearch.isortcolumn))
                {
                    lbusPermitApplicationSearch.OrderByColumnName = "AR.APPEAL_APPLICATION_ID";
                    lbusPermitApplicationSearch.Ascending = false;
                }
                lbusPermitApplicationSearch.Ascending = false;
                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(lbusPermitApplicationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationSearchResults.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
                    }
                    lentPermitApplicationSearchResults.TotalCount = result.TotalCount;
                    lentPermitApplicationSearchResults.PageNumber = result.PageNumber;
                    lentPermitApplicationSearchResults.PageSize = result.PageSize;
                }
                return Task.FromResult(lentPermitApplicationSearchResults);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Appeal Application Detail

        #region Load Appeal Application And Childs

        public override async Task<entPermitApplication> LoadAppealApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = alngPermitApplicationId.Data;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                //lblPermitApplication.LoadPermitApplicationWithAllChilds();
                return await Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Appeal Application
        public override Task<entPermitApplication> SaveAppealApplication(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.GetBus(aentPermitApplication);
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
               //lblPermitApplication.SavePermitApplication();
                return Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #endregion

        //#region Appeal Application Document

        //#region Save Appeal Application Document
        //public override Task<entPermitApplicationDocuments> SavePermitApplicationDocument(entPermitApplicationDocuments aentPermitApplicationDocument, ServerCallContext aServerCallContext)
        //{
        //    try
        //    {
        //        busPermitApplicationDocuments lbusPermitApplicationDocuments = new busPermitApplicationDocuments();
        //        lbusPermitApplicationDocuments.GetBus(aentPermitApplicationDocument);
        //        blPermitApplicationDocuments lblPermitApplicationDocuments = new blPermitApplicationDocuments(lbusPermitApplicationDocuments);
        //        lblPermitApplicationDocuments.SavePermitApplicationDocument();
        //        return Task.FromResult(lbusPermitApplicationDocuments.GetProto());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //#endregion

        //#region View Appeal Application Document

        //public override Task<entByteData> ViewPermitApplicationDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        //{
        //    entByteData lentByteData = new entByteData();
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {

        //        busPermitApplicationDocuments lbusPermitApplicationDocuments = new busPermitApplicationDocuments();
        //        lbusPermitApplicationDocuments.idoBase.app_appeal_application_documents_id = aDocumentId.Data;
        //        blPermitApplicationDocuments lblPermitApplicationDocuments = new blPermitApplicationDocuments(lbusPermitApplicationDocuments);
        //        //lblPermitApplicationDocuments.ViewPermitApplicationDocument();

        //        byte[] ViewResult = lblPermitApplicationDocuments.ViewPermitApplicationDocument();
        //        lentByteData.ContentType = lbusPermitApplicationDocuments.ientDocumentFile.DocumentType;
        //        lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentByteData);
        //}
        //#endregion

        //#endregion

        #region Appeal Application Notes

        #region Create New Appeal Application Notes

        public override Task<entPermitApplicationRecommendation> CreateNewAppealApplicationRecommendation(entStringData astrApplicationStatus, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                //lblPermitApplicationRecommendation.CreateNewPermitApplicationRecommendation(astrApplicationStatus);
                return Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Save Appeal Application Recommendation
        public override async Task<entPermitApplication> SaveAppealApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                lbusPermitApplicationRecommendation.GetBus(aentPermitApplicationRecommendation);
                lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationRecommendation.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                //lblPermitApplication.LoadPermitApplicationWithAllChilds();
                if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
                {
                    //lblPermitApplication.SavePermitApplicationRecommendation(lbusPermitApplicationRecommendation);
                }
                DBInfo.iDBInfo.EndTransaction();
                return await Task.FromResult(lbusPermitApplication.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }

        #endregion

        #endregion

        #region Appeal Application Assigned Officer

        #region Create Appeal Application Assigned Officer History
        public override Task<entPermitApplicationAssignedOfficerHistory> CreateAppealApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        {
            try
            {
                busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
                blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);
                return Task.FromResult(lbusPermitApplicationAssignedOfficerHistory.GetProto());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        //#region Save Appeal Application Assigned Officer Manual Assign
        //public override async Task<entPermitApplicationAssignedOfficerHistoryList> SavePermitApplicationAssignedOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        //{
        //    entPermitApplicationAssignedOfficerHistoryList lentPermitApplicationAssignedOfficerHistoryList = new entPermitApplicationAssignedOfficerHistoryList();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
        //    try
        //    {
        //        DBInfo.iDBInfo.BeginTransaction();

        //        lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
        //        lbusPermitApplication.idoBase.appeal_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.appeal_application_id;
        //        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //        lblPermitApplication.LoadPermitApplicationWithAllChilds();
        //        if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
        //        {
        //            lblPermitApplication.SavePermitApplicationAssignedOfficerManualAssign(lbusPermitApplicationAssignedOfficerHistory);

        //            blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);

        //            if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
        //            {
        //                lentPermitApplicationAssignedOfficerHistoryList = lblPermitApplicationAssignedOfficerHistory.GetAllPermitApplicationAssignOfficerHistory();
        //            }
        //            else
        //            {
        //                ApplicationWrapper.Messages.SetMessages(lbusPermitApplicationAssignedOfficerHistory, aentPermitApplicationAssignedOfficerHistory);
        //                lentPermitApplicationAssignedOfficerHistoryList.Msg = aentPermitApplicationAssignedOfficerHistory.Msg;
        //            }
        //        }

        //        DBInfo.iDBInfo.EndTransaction();
        //        return await Task.FromResult(lentPermitApplicationAssignedOfficerHistoryList);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //#endregion

        //#region Save Appeal Application Assigned Officer Self Assign
        //public override async Task<entPermitApplicationAssignedOfficerHistoryList> SavePermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory, ServerCallContext aServerCallContext)
        //{
        //    entPermitApplicationAssignedOfficerHistoryList lentPermitApplicationAssignedOfficerHistoryList = new entPermitApplicationAssignedOfficerHistoryList();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
        //    try
        //    {
        //        DBInfo.iDBInfo.BeginTransaction();

        //        lbusPermitApplicationAssignedOfficerHistory.GetBus(aentPermitApplicationAssignedOfficerHistory);
        //        lbusPermitApplication.idoBase.appeal_application_id = lbusPermitApplicationAssignedOfficerHistory.idoBase.appeal_application_id;
        //        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //        lblPermitApplication.LoadPermitApplicationWithAllChilds();
        //        if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
        //        {
        //            lblPermitApplication.SavePermitApplicationAssignedOfficerSelfAssign(lbusPermitApplicationAssignedOfficerHistory);

        //            blPermitApplicationAssignedOfficerHistory lblPermitApplicationAssignedOfficerHistory = new blPermitApplicationAssignedOfficerHistory(lbusPermitApplicationAssignedOfficerHistory);

        //            if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
        //            {
        //                lentPermitApplicationAssignedOfficerHistoryList = lblPermitApplicationAssignedOfficerHistory.GetAllPermitApplicationAssignOfficerHistory();
        //            }
        //            else
        //            {
        //                ApplicationWrapper.Messages.SetMessages(lbusPermitApplicationAssignedOfficerHistory, aentPermitApplicationAssignedOfficerHistory);
        //                lentPermitApplicationAssignedOfficerHistoryList.Msg = aentPermitApplicationAssignedOfficerHistory.Msg;
        //            }
        //        }

        //        DBInfo.iDBInfo.EndTransaction();
        //        return await Task.FromResult(lentPermitApplicationAssignedOfficerHistoryList);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //#endregion

        #endregion

        #region Appeal Application Email History

        #region Load Appeal Application EmailHistoryByEmailHistoryId
        public override Task<entPermitApplicationEmailHistory> LoadAppealApplicationEmailHistoryByEmailHistoryId(entLongData alngPermitApplicationEmailHistoryId, ServerCallContext context)
        {
            busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
            try
            {
                if (alngPermitApplicationEmailHistoryId.Data > 0)
                {
                    lbusPermitApplicationEmailHistory.idoBase.permit_application_email_history_id = alngPermitApplicationEmailHistoryId.Data;
                    blPermitApplicationEmailHistory lblPermitApplicationEmailHistory = new blPermitApplicationEmailHistory(lbusPermitApplicationEmailHistory);
                    //lblPermitApplicationEmailHistory.OpenPermitApplicationEmailHistory();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Task.FromResult(lbusPermitApplicationEmailHistory.GetProto());
        }
        #endregion

        #endregion

    }
}
