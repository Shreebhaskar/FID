using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Galaxy.Common;
using Google.Protobuf;
using AdminUtility;
using ApplicationUtility;
using InternalBusinessLogics;
using Galaxy.SecurityServices;

namespace IndividualService
{
    public class IndividualService : IndividualEntityService.IndividualService.IndividualServiceBase
    {
        public IndividualService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region IndividualUser

        #region GetIndividualUserInitialData

        public override Task<entDDLData> GetIndividualUserInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = IndividualUserConstants.IndividualRegistration.Natinality_Id + ","
                + IndividualUserConstants.IndividualRegistration.Gender_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLNationality", IndividualUserConstants.IndividualRegistration.Natinality_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", IndividualUserConstants.IndividualRegistration.Gender_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewIndividualUserSearch

        public override Task<entIndividualUserSearch> CreateNewIndividualUserSearch(Empty empty, ServerCallContext context)
        {
            busIndividualUserSearch lbusIndividualUserSearch = new busIndividualUserSearch();
            return Task.FromResult(lbusIndividualUserSearch.GetProto());
        }
        #endregion

        #region SearchIndividualUser

        public override Task<entIndividualUserSearchResult> SearchIndividualUser(entIndividualUserSearch lIndividualUserSearch, ServerCallContext context)
        {
            entIndividualUserSearchResult lentIndividualUserSearchResult = new entIndividualUserSearchResult();
            try
            {
                busIndividualUserSearch lbusIndividualUserSearch = new busIndividualUserSearch();
                lbusIndividualUserSearch.GetBus(lIndividualUserSearch);
                if (string.IsNullOrEmpty(lbusIndividualUserSearch.isortcolumn))
                {
                    lbusIndividualUserSearch.OrderByColumnName = "IU.INDIVIDUAL_USER_ID";
                    lbusIndividualUserSearch.Ascending = false;
                }
                busSearchResultSet<busIndividualUserSearchSet> result = blBase.SearchResultSetByPage<busIndividualUserSearchSet, busIndividualUserSearch>(lbusIndividualUserSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentIndividualUserSearchResult.PlstentIndividualUserSearchResultset.Add(obj.GetProto());
                    }
                    lentIndividualUserSearchResult.TotalCount = result.TotalCount;
                    lentIndividualUserSearchResult.PageNumber = result.PageNumber;
                    lentIndividualUserSearchResult.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentIndividualUserSearchResult);
        }
        #endregion

        #region OpenIndividualUserWithChilds

        public override Task<entIndividualUser> OpenIndividualUserWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                lbusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusIndividualUser.errorMsgList = new List<uMessage>();
                lbusIndividualUser.idoBase.individual_user_id = lentlongData.Data;
                blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                lblIndividualUser.OpenIndividualUserWithChilds();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusIndividualUser.GetProto());
        }

        #endregion

        #region DownloadViewIndividualScreenResultData

        public override Task<entByteData> DownloadViewIndividualScreenResultData(entIndividualUserSearch aentIndividualUserSearch, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                busIndividualUserSearch lbusIndividualUserSearch = new busIndividualUserSearch();
                lbusIndividualUserSearch.GetBus(aentIndividualUserSearch);
                lbusIndividualUserSearch.PageNumber = 0;
                lbusIndividualUserSearch.PageSize = 0;

                ApplicationWrapper.GenerateViewIndividualSearchResultsAsExcel(lbusIndividualUserSearch, out string lFileName, out byte[] lbyte);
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

    }
}
