
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;


namespace InvestorPermitApprovelService
{
    public class InvestorPermitService : ApplicationEntity.InvestorPermitService.InvestorPermitServiceBase
    {
        public InvestorPermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Permit Application

        //#region Common
        //#region OpenPermitApplicationWithAllChilds

        //public override async Task<entPermitApplication> OpenInvestorPermitApplicationWithAllChilds(entLongData alngPermitApplicationId, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    try
        //    {
        //        if (alngPermitApplicationId != null && alngPermitApplicationId.Data > 0)
        //        {
        //            lbusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id = alngPermitApplicationId.Data;
        //            blInvestorPermitApplication lblPermitApplication = new blInvestorPermitApplication(lbusPermitApplication);
        //            lblPermitApplication.OpenInvestorPermitApplicationWithAllChild();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplication.GetProto());
        //}

        //#endregion

        //#region LoadPermitApplicationPrimaryApplicantDetails

        //public override async Task<entPermitApplication> LoadInvesterPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    try
        //    {
        //        if (aentPermitApplication != null)
        //        {
        //            lbusPermitApplication.GetBus(aentPermitApplication);
        //            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //            lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplication.GetProto());
        //}

        //#endregion

        //#region LoadPermitApplicationPrimaryApplicantDocuments

        //public override async Task<entPermitApplication> LoadInvesterPermitApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    try
        //    {
        //        if (aentPermitApplication != null)
        //        {
        //            lbusPermitApplication.GetBus(aentPermitApplication);
        //            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //            lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDocuments();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplication.GetProto());
        //}

        //#endregion

        //#region LoadPermitApplicationDependentDetails

        //public override async Task<entPermitApplication> LoadInvestorPermitApplicationDependentDetails(entPermitApplication aentPermitApplication, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    try
        //    {
        //        if (aentPermitApplication != null)
        //        {
        //            lbusPermitApplication.GetBus(aentPermitApplication);
        //            blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //            lblPermitApplication.LoadInvestorPermitApplicationDependentDetails();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplication.GetProto());
        //}

        //#endregion




        //#endregion
        //#endregion

        //#region InvestorPermit

        //#region InvestorPermitApplicationDocumentsDetail

        //#region OpenInvest0rPermitApplicationDocumentsDetail

        //public override async Task<entInvestorPermitApplicationDocumentsDetail> OpenInvestorPermitApplicationDocumentsDetail(entLongData aentLongData, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
        //    try
        //    {
        //        if (aentLongData != null && aentLongData.Data > 0)
        //        {
        //            lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentLongData.Data;
        //            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
        //            lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitApplicationDocumentsDetail();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusInvestorPermitApplicationDocumentsDetail.GetProto());
        //}

        //#endregion

        //#region ViewWorkPermitApplicationDocument

        //public override Task<entByteData> ViewWorkPermitApplicationDocument(entLongData aentLongData, ServerCallContext aServerCallContext)
        //{
        //    entByteData lentByteData = new entByteData();
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        if (aentLongData != null && aentLongData.Data > 0)
        //        {
        //            busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
        //            lbusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id = aentLongData.Data;
        //            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
        //            lblInvestorPermitApplicationDocumentsDetail.OpenInvestorPermitApplicationDocumentsDetail();
        //            byte[] ViewResult = lblInvestorPermitApplicationDocumentsDetail.ViewInvestorPermitApplicationDocument();
        //            lentByteData.ContentType = lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentType;
        //            lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return Task.FromResult(lentByteData);
        //}

        //#endregion

        //#region SaveInvestorPermitApplicationDocumentsDetail

        //public override async Task<entInvestorPermitApplicationDocumentsDetailList> SaveWorkPermitApplicationDocumentsDetail(entInvestorPermitApplicationDocumentsDetail aentInvestorPermitApplicationDocumentsDetail, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
        //    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail();
        //    try
        //    {
        //        if (aentInvestorPermitApplicationDocumentsDetail != null)
        //        {
        //            lbusInvestorPermitApplicationDocumentsDetail.GetBus(aentInvestorPermitApplicationDocumentsDetail);
        //            lbusInvestorPermitApplicationDocumentsDetail.userInfo = DBInfo.iDBInfo.iUserInfo;
        //            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
        //            lstbusInvestorPermitApplicationDocumentsDetail = lblInvestorPermitApplicationDocumentsDetail.SaveInvestorPermitApplicationDocumentsDetail();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusInvestorPermitApplicationDocumentsDetail.GetProto(lstbusInvestorPermitApplicationDocumentsDetail));
        //}

        //#endregion

        ////#region CreateNewInvestorPermitApplicationSearch
        ////public override Task<entPermitApplicationSearch> CreateNewInvestorPermitApplicationSearch(Empty request, ServerCallContext aServerCallContext)
        ////{
        ////    busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
        ////    try
        ////    {
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        ex.ReThrowException();
        ////    }
        ////    return Task.FromResult(lbusInvestorPermitApplicationSearch.GetProto());
        ////}

        ////#endregion

        ////#region SearchPermitApplication
        ////public override Task<entPermitApplicationSearchResult> SearchInvestorPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch, ServerCallContext aServerCallContext)
        ////{
        ////    entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
        ////    try
        ////    {
        ////        busInvestorPermitApplicationSearch lbusInvestorPermitApplicationSearch = new busInvestorPermitApplicationSearch();
        ////        lbusInvestorPermitApplicationSearch.GetBus(aentPermitApplicationSearch);

        ////        busInvestorPermitApplicationSearchSet lbusInvestorPermitApplicationSearchSet = new busInvestorPermitApplicationSearchSet();
        ////        busSearchResultSet<busInvestorPermitApplicationSearchSet> result = new busSearchResultSet<busInvestorPermitApplicationSearchSet>();

        ////        if (string.IsNullOrEmpty(lbusInvestorPermitApplicationSearch.isortcolumn))
        ////        {
        ////            lbusInvestorPermitApplicationSearch.OrderByColumnName = "PA.PERMIT_APPLICATION_ID";
        ////            lbusInvestorPermitApplicationSearch.Ascending = false;
        ////        }
        ////        lbusInvestorPermitApplicationSearch.Ascending = false;
        ////        result = blBase.SearchResultSetByPage<busInvestorPermitApplicationSearchSet, busInvestorPermitApplicationSearch>(lbusInvestorPermitApplicationSearch);

        ////        if (result.SearchResult != null && result.SearchResult.Count > 0)
        ////        {
        ////            foreach (var obj in result.SearchResult)
        ////            {
        ////                lentPermitApplicationSearchResult.PlstentPermitApplicationSearchResultset.Add(obj.GetProto());
        ////            }
        ////            lentPermitApplicationSearchResult.TotalCount = result.TotalCount;
        ////            lentPermitApplicationSearchResult.PageNumber = result.PageNumber;
        ////            lentPermitApplicationSearchResult.PageSize = result.PageSize;
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        ex.ReThrowException();
        ////    }
        ////    return Task.FromResult(lentPermitApplicationSearchResult);
        ////}
        ////#endregion
        //#endregion

        //#region PermitApplicationRecommendation

        //#region CreateNewPermitApplicationRecommendation

        //public override async Task<entPermitApplicationRecommendation> CreateNewFGPermitApplicationRecommendation(entPassingParam aentPassingParam, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
        //    try
        //    {
        //        if (aentPassingParam != null)
        //        {
        //            blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
        //            lblPermitApplicationRecommendation.CreateNewPermitApplicationRecommendation(aentPassingParam);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplicationRecommendation.GetProto());
        //}

        //#endregion

        //#region CreateNewPermitApplicationRecommendationOnhold

        //public override async Task<entPermitApplicationRecommendationOnhold> CreateNewPermitApplicationRecommendationOnhold(Empty request, ServerCallContext aServerCallContext)
        //{
        //    busPermitApplicationRecommendationOnhold lbusPermitApplicationRecommendationOnhold = new busPermitApplicationRecommendationOnhold();
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplicationRecommendationOnhold.GetProto());
        //}

        //#endregion

        //#region LoadNextActionAndOfficerByRecommendationValue

        //public override async Task<entPassingParam> LoadNextActionAndOfficerByRecommendationValue(entStringData request, ServerCallContext context)
        //{
        //    entPassingParam lentPassingParam = new entPassingParam();
        //    try
        //    {
        //        if (request != null && !string.IsNullOrWhiteSpace(request.Data))
        //        {
        //            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
        //            lbusPermitApplicationRecommendation.idoBase.recommendation_value = request.Data;
        //            blPermitApplicationRecommendation lblPermitApplicationRecommendation = new blPermitApplicationRecommendation(lbusPermitApplicationRecommendation);
        //            lentPassingParam = lblPermitApplicationRecommendation.LoadNextActionAndOfficerByRecommendationValue();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lentPassingParam);
        //}

        //#endregion

        //#region SavePermitApplicationRecommendation
        //public override async Task<entPermitApplication> SavePermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    busPermitApplication lbusPermitApplication = new busPermitApplication();
        //    try
        //    {
        //        busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
        //        lbusPermitApplicationRecommendation.GetBus(aentPermitApplicationRecommendation);
        //        lbusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
        //        lbusPermitApplication.idoBase.permit_application_id = lbusPermitApplicationRecommendation.idoBase.permit_application_id;
        //        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
        //        lblPermitApplication.OpenPermitApplicationWithAllChilds(true);
        //        lblPermitApplication.LoadPermitApplicationRecommendationDetails(true);
        //        DBInfo.iDBInfo.BeginTransaction();
        //        lblPermitApplication.SavePermitApplicationRecommendation(lbusPermitApplicationRecommendation);
        //        if (lbusPermitApplication.errorMsgList == null || lbusPermitApplication.errorMsgList.Count == 0)
        //        {
        //            DBInfo.iDBInfo.EndTransaction();
        //        }
        //        else
        //        {
        //            DBInfo.iDBInfo.RollbackTransaction();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ReThrowException();
        //    }
        //    return await Task.FromResult(lbusPermitApplication.GetProto());
        //}

        //#endregion

        //#endregion
        //#endregion

    }
}
