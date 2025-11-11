using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessLogics;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;

namespace PaymentInterface.Service
{
    public class PaymentProviderService : PaymentInterface.Entity.PaymentProviderService.PaymentProviderServiceBase
    {
        public PaymentProviderService(IHttpContextAccessor context)
        {
            string token = context.HttpContext.GetJWT();
        }
        [AllowAnonymous]
        public override Task<entconfigValueList> GetConfigValuesByConfigId(entLongData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            entconfigValueList lentconfigValueList = new entconfigValueList();
            try
            {
                List<busConfigValue> ilstConfigValue = PaymentInterfaceUtility.GetConfigValuesById<busConfigValue>(request.Data);
                if (ilstConfigValue != null)
                {
                    lentconfigValueList = new ConfigValueList().GetProto(ilstConfigValue);
                }
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentconfigValueList);
        }

        [AllowAnonymous]
        public override Task<entConfigMetaDataList> GetListOfConfigMetaDataByConfigIdAndConstant(entIntStringData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                List<cdoConfigMetaData> lstMetaData = PaymentInterfaceUtility.GetConfigMetaDatasByConfigIdAndConstant(request.Data1, request.Data2);
                if (lstMetaData != null && lstMetaData.Count > 0)
                {
                    foreach (cdoConfigMetaData lcdoConfigMetaData in lstMetaData)
                    {
                        busConfigMetaData lbusConfigMetaData = new busConfigMetaData();
                        lbusConfigMetaData.idoBase = lcdoConfigMetaData;
                        lentConfigMetaDataList.IlistentConfigMetaData.Add(new ConfigMetaData().GetProto(lbusConfigMetaData));
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentConfigMetaDataList);
        }

        [AllowAnonymous]
        public override Task<entLongData> SaveProcessLogForPaymentBatch(entStringData3 request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            cdoProcessLog lcdoProcessLog = null;
            try
            {

                if (request.Data2 == PaymentInterfaceConstants.LogType.SUMMARY_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteSummaryLog(request.Data1, request.Data3);
                }
                else if (request.Data2 == PaymentInterfaceConstants.LogType.DETAIL_TYPE_CONST)
                {
                    lcdoProcessLog = ProcessLog.WriteDetailLog(request.Data1, request.Data3);
                }

                if (lcdoProcessLog == null)
                    lcdoProcessLog = new cdoProcessLog();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entLongData() { Data = lcdoProcessLog.process_log_id });
        }
    }
}
