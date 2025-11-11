using Galaxy.Common;
using Galaxy.SecurityServices;
using Grpc.Core;
using IBMSIntegrationBusinessLogic;
using IBMSIntegrationEntity;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;


namespace IBMSIntegrationService
{
    [Authorize]
    [AllowAnonymous]
    public class IBMSIntegrationService : IBMSIntegrationEntity.IBMSIntegrationService.IBMSIntegrationServiceBase
    {
        public IBMSIntegrationService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        public override Task<entStringData> AuthenticateIBMSUser(entStringData1 request, ServerCallContext context)
        {
            entStringData LentStringData = new entStringData();
            try
            {
                if(!string.IsNullOrWhiteSpace(request.Data)&& !string.IsNullOrWhiteSpace(request.Data1))
                {
                    blIBMS liBMS_API_Hit = new blIBMS();
                    LentStringData=liBMS_API_Hit.AuthenticateIBMSUser(request);
                }
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(LentStringData);
        }



        [AllowAnonymous]
        public override Task<entPermitInfo> GetPermitDetails(entPermitInfoInput request, ServerCallContext context)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentPermitInfo = IBMS_API_Hit.GetPermitDetails(request);

            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentPermitInfo);
        }

        [AllowAnonymous]
        public override Task<entLastTravelRecord> CheckifPersonLeftCountry(entLastTravelRecordInput request, ServerCallContext context)
        {
            entLastTravelRecord lentLastTravelRecord = new entLastTravelRecord();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentLastTravelRecord = IBMS_API_Hit.CheckifPersonLeftCountry(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentLastTravelRecord);
        }

        [AllowAnonymous]
        public override Task<entCreatePermitApplicationResponse> CreatePermitApplication(entCreatePermitApplicationRequest request, ServerCallContext context)
        {
            entCreatePermitApplicationResponse lentCreatePermitApplicationResponse = new entCreatePermitApplicationResponse();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentCreatePermitApplicationResponse = IBMS_API_Hit.CreatePermitApplication(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentCreatePermitApplicationResponse);
        }

        [AllowAnonymous]
        public override Task<entGetActiveControversiallist> GetControversialList(entGetActiveControversiallistInput request, ServerCallContext context)
        {
            entGetActiveControversiallist lentGetActiveControversiallist = new entGetActiveControversiallist();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentGetActiveControversiallist = IBMS_API_Hit.GetControversialList(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentGetActiveControversiallist);
        }

        [AllowAnonymous]
        public override Task<entGetListOfPassportInfo> GetPassportList(entGetListOfPassportInfoInput request, ServerCallContext context)
        {
            entGetListOfPassportInfo lentGetListOfPassportInfo = new entGetListOfPassportInfo();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentGetListOfPassportInfo = IBMS_API_Hit.GetPassportList(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentGetListOfPassportInfo);
        }

        [AllowAnonymous]
        public override Task<entTravelhistory> GetTravelHistory(entTravelhistoryInput request, ServerCallContext context)
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
               lentTravelhistory = IBMS_API_Hit.GetTravelHistory(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentTravelhistory);
        }

        [AllowAnonymous]
        public override Task<entCreateOrUpdatePermitResponse> updatePermit(entCreateOrUpdatePermitRequest request, ServerCallContext context)
        {
            entCreateOrUpdatePermitResponse lentCreateOrUpdatePermitResponse = new entCreateOrUpdatePermitResponse();
            try
            {
                blIBMS IBMS_API_Hit = new blIBMS();
                lentCreateOrUpdatePermitResponse = IBMS_API_Hit.updatePermit(request);
            }
            catch (Exception ex)
            {
                throw ex;
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return Task.FromResult(lentCreateOrUpdatePermitResponse);
        }
    }
}
