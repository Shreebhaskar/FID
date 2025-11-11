using ApplicationConstants;
using ApplicationEntity;
using ApplicationUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;

namespace ReportServerService
{
    [AllowAnonymous]
    public class ReportServerService : BiReportEntityService.ReportServerService.ReportServerServiceBase
    {
        public ReportServerService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
        public override async Task<entStringData> Test(Empty request, ServerCallContext context)
        {
            Console.WriteLine("Test");
            return await Task.FromResult(new entStringData() { Data = "Ok" });
        }

        public override Task<entReportRequest> CreateGenerateReportRequest(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entReportRequest() { });
        }

        public override async Task<entReportResponse> GenerateReport(entReportRequest request, ServerCallContext context)
        {
            busReportRequest lbusReportRequest = new busReportRequest();
            busReportResponse lbusReportResponse = new busReportResponse();
            try
            {
                lbusReportRequest.GetBus(request);
                lbusReportResponse = await ReportGenerator.GenerateReport(lbusReportRequest);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return await Task.FromResult(lbusReportResponse.GetProto());
        }

        public override Task<entDDLData> GetInitialDataForReportFileFormat(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL.Key = "DDLFileFormart";
                lentDDL.Value.AddRange(ReportGenerator.GetInitialDataForReportFileFormat());
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);


        }
    }
}
