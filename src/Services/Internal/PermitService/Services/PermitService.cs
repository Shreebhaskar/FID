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
using Microsoft.AspNetCore.Authorization;
using PermitService;

namespace PermitService
{
    [Authorize]
    public class PermitService : PermitEntityService.PermitService.PermitServiceBase
    {
        public PermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Test
        [AllowAnonymous]
        public override Task<entStringData> Test(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entStringData() { Data = "OK" });
        }

        #endregion

        #region Permit

        public override Task<entDDLData> LoadPermitInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = MasterConstants.nationality_id
                    + "," + MasterConstants.gender_id
                    + "," + PermitApplicationConstants.PermitApplication.application_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_type_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_category_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_application_status_id
                    + "," + PermitApplicationConstants.PermitApplication.permit_status_id
                    + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitStatus",PermitApplicationConstants.PermitApplication.permit_status_id, lentconfigValueList);
                lentDDL = lentDDL.RemovePermitStatus("DDLPermitStatus");
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitChangeRequestStatus", PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        public override Task<entPermitSearch> CreateNewPermitSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entPermitSearch());
        }
        public override Task<entPermitSearchResult> SearchPermit(entPermitSearch request, ServerCallContext context)
        {
            busPermitSearch lbusPermitSearch = new busPermitSearch();
            busSearchResultSet<busPermitSearchResultSet> SearchResult = new busSearchResultSet<busPermitSearchResultSet>();
            try
            {
                lbusPermitSearch.GetBus(request);
                SearchResult = blBase.SearchResultSetByPage<busPermitSearchResultSet, busPermitSearch>(lbusPermitSearch);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busPermitSearchResult().GetProto(SearchResult));
        }
        public override Task<entPermit> OpenPermit(entLongData request, ServerCallContext context)
        {
            busPermit lbusPermit = new busPermit();
            try
            {
                lbusPermit.idoBase.permit_id = request.Data;
                blPermit lblPermit = new blPermit(lbusPermit);
                lblPermit.LoadPermitAndChild();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusPermit.GetProto());
        }
        public override Task<entByteData> DownloadPermitSearchResultAsExcel(entPermitSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            busPermitSearch lbusPermitSearch = new busPermitSearch();

            try
            {
                lbusPermitSearch.GetBus(request);
                ApplicationWrapper.GeneratePrmitSearchResultAsExcel(lbusPermitSearch, out string lFileName, out byte[] lbyte);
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

        #region Permit Change Request
        public override Task<entPermitChangeRequest> CreateNewPermitChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitChangeRequest lbusPermitChangeRequest = new busPermitChangeRequest();
            try
            {
                lbusPermitChangeRequest.idoBase.permit_id = request.Data;
                blPermitChangeRequest lblPermitChangeRequest = new blPermitChangeRequest(lbusPermitChangeRequest);
                lblPermitChangeRequest.CreateNewPermitChangeRequest();
                lblPermitChangeRequest.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitChangeRequest.GetProto());
        }
        public override Task<entPermitChangeRequest> SavePermitChangeRequest(entPermitChangeRequest request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitChangeRequest lbusPermitChangeRequest = new busPermitChangeRequest();
            try
            {
                lbusPermitChangeRequest.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                new blPermitChangeRequest(lbusPermitChangeRequest).SavePermitChangeRequest();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitChangeRequest.GetProto());
        }
        public override Task<entPermitChangeRequest> OpenPermitChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busPermitChangeRequest lbusPermitChangeRequest = new busPermitChangeRequest();
            try
            {
                lbusPermitChangeRequest.idoBase.permit_change_request_id = request.Data;
                new blPermitChangeRequest(lbusPermitChangeRequest).OpenPermitChangeRequest();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitChangeRequest.GetProto());
        }

        #endregion

        #region AlertPopup

        public override Task<entStringData> AlertPopupForPermitStatusChanged(entString2Int1 request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entStringData lentstringdata=new entStringData();
            busPermitChangeRequest lbusPermitChangeRequest = new busPermitChangeRequest();
            try
            {
                string IsPopupMessageShow = string.Empty;
                lbusPermitChangeRequest.idoBase.permit_id =Convert.ToInt64(request.Data1);
                lbusPermitChangeRequest.idoBase.permit_status_value = request.Data2;
                IsPopupMessageShow = request.Data3;
                blPermitChangeRequest lblPermitChangeRequest = new blPermitChangeRequest(lbusPermitChangeRequest);
                lentstringdata = lblPermitChangeRequest.AlertPopupForPermitStatusChanged(IsPopupMessageShow);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentstringdata);
        }

        #endregion

    }
}
