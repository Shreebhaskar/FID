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
using ExemptionService;
using MySqlX.XDevAPI.Common;

namespace ExemptionService
{
    [Authorize]
    public class ExemptionService : ExemptionEntityService.ExemptionService.ExemptionServiceBase
    {
        public ExemptionService(IHttpContextAccessor context)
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

        #region Exemption

        public override Task<entDDLData> LoadExemptionInitialData(Empty request, ServerCallContext context)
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
                    + "," + PermitApplicationConstants.PermitApplication.exemption_application_status_id
                    + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_ID;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesorNationalityfromlist("DDLNationality", MasterConstants.nationality_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLGender", MasterConstants.gender_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationType", PermitApplicationConstants.PermitApplication.application_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlistForExemption("DDLPermitType", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitCat", PermitApplicationConstants.PermitApplication.permit_category_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitStatus",PermitApplicationConstants.PermitApplication.exemption_application_status_id, lentconfigValueList);
               // lentDDL = lentDDL.RemovePermitStatus("DDLPermitStatus");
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
        public override Task<entExemptionSearch> CreateNewExemptionSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entExemptionSearch());
        }
        public override Task<entExemptionSearchResult> SearchExemption(entExemptionSearch request, ServerCallContext context)
        {
            busExemptionSearchInternal lbusExemptionSearchInternal = new busExemptionSearchInternal();
            busSearchResultSet<busExemptionSearchInternalResultSet> SearchResult = new busSearchResultSet<busExemptionSearchInternalResultSet>();
            try
            {             
                lbusExemptionSearchInternal.GetBus(request);         
                SearchResult = blBase.SearchResultSetByPage<busExemptionSearchInternalResultSet, busExemptionSearchInternal>(lbusExemptionSearchInternal);            
                if (SearchResult.SearchResult != null && SearchResult.SearchResult.Count > 0)
                {
                    foreach (var obj in SearchResult.SearchResult)
                    {                       
                        if (obj != null &&
                            obj.already_having_permit == "Y" &&
                            obj.permit_status_value == "INACT")
                        {                           
                            obj.exemption_status = "Inactive";
                        }
                    }
                }

            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busExemptionSearchInternalResult().GetProto(SearchResult));
        }
        public override Task<entExemption> OpenExemption(entLongData request, ServerCallContext context)
        {
            busExemption lbusExemption = new busExemption();
            try
            {
                lbusExemption.idoBase.exemption_id = request.Data;
                blExemption lblExemption = new blExemption(lbusExemption);
                lblExemption.LoadExemptionAndChild();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusExemption.GetProto());
        }
        public override Task<entByteData> DownloadExemptionSearchResultAsExcel(entExemptionSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            busExemptionSearch lbusExemptionSearch = new busExemptionSearch();

            try
            {
                lbusExemptionSearch.GetBus(request);
                ApplicationWrapper.GenerateExemptionSearchResultAsExcel(lbusExemptionSearch, out string lFileName, out byte[] lbyte);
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

        #region Exemption Change Request
        public override Task<entExemptionChangeRequest> CreateNewExemptionChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busExemptionChangeRequest lbusExemptionChangeRequest = new busExemptionChangeRequest();
            try
            {
                lbusExemptionChangeRequest.idoBase.exemption_id = request.Data;
                blExemptionChangeRequest lblExemptionChangeRequest = new blExemptionChangeRequest(lbusExemptionChangeRequest);
                lblExemptionChangeRequest.CreateNewExemptionChangeRequest();
                lblExemptionChangeRequest.iDLBase.UpdateConfigValueDescription();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionChangeRequest.GetProto());
        }
        public override Task<entExemptionChangeRequest> SaveExemptionChangeRequest(entExemptionChangeRequest request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busExemptionChangeRequest lbusExemptionChangeRequest = new busExemptionChangeRequest();
            try
            {
                lbusExemptionChangeRequest.GetBus(request);
                DBInfo.iDBInfo.BeginTransaction();
                new blExemptionChangeRequest(lbusExemptionChangeRequest).SaveExemptionChangeRequest();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionChangeRequest.GetProto());
        }
        public override Task<entExemptionChangeRequest> OpenExemptionChangeRequest(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busExemptionChangeRequest lbusExemptionChangeRequest = new busExemptionChangeRequest();
            try
            {
                lbusExemptionChangeRequest.idoBase.exemption_change_request_id = request.Data;
                new blExemptionChangeRequest(lbusExemptionChangeRequest).OpenExemptionChangeRequest();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusExemptionChangeRequest.GetProto());
        }

        #endregion

        #region AlertPopup

        public override Task<entStringData> AlertPopupForExemptionStatusChanged(entLongStringData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entStringData lentstringdata=new entStringData();
            busExemptionChangeRequest lbusExemptionChangeRequest = new busExemptionChangeRequest();
            try
            {
                lbusExemptionChangeRequest.idoBase.permit_application_id = request.Data;
                lbusExemptionChangeRequest.idoBase.permit_application_status = request.Data1;
                blExemptionChangeRequest lblExemptionChangeRequest = new blExemptionChangeRequest(lbusExemptionChangeRequest);
                lentstringdata = lblExemptionChangeRequest.AlertPopupForExemptionStatusChanged();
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
