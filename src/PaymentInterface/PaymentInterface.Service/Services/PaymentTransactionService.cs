using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Authorization;
using PaymentInterface.BusinessLogics;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;

namespace PaymentInterface.Service
{
    public class PaymentTransactionService : PaymentInterface.Entity.PaymentTransactionService.PaymentTransactionServiceBase
    {
        public PaymentTransactionService(IHttpContextAccessor context)
        {
            string token = context.HttpContext.GetJWT();
        }

        #region Enc Request

        [AllowAnonymous]
        public override Task<entStringData> CreateEncryptedPaymentTransactionRequest(entPaymentTransactionRequest request, ServerCallContext context)
        {
            entStringData entStringData = new entStringData();
            busPaymentTransactionRequest lbusPaymentTransactionRequest = new busPaymentTransactionRequest();
            try
            {
                request.GetBus(lbusPaymentTransactionRequest);
                entStringData.Data = blImmigrationPaymentTransaction.CreateEncryptedPaymentTransactionRequest(lbusPaymentTransactionRequest);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(entStringData);
        }

        #endregion

        #region Payment Transaction

        [AllowAnonymous]
        public override Task<entImmigrationPaymentTransactionForPayment> InitiatePayment(entStringData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                blImmigrationPaymentTransaction lblImmigrationPaymentTransaction = new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction);
                lblImmigrationPaymentTransaction.InitiatePayment(request.Data);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override Task<entImmigrationPaymentTransactionForPayment> CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(request.ProviderTypeValue);
                if (paymentProcessing != null)
                {
                    lbusImmigrationPaymentTransaction = PaymentProcessing.CalculatePaymentTransactionFees(paymentProcessing, request);
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));

        }
        public override Task<entImmigrationPaymentTransactionForPayment> CreatePaymentTransaction(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(request.ProviderTypeValue);
                if (paymentProcessing != null)
                {
                    lbusImmigrationPaymentTransaction = PaymentProcessing.CreatePaymentTransaction(paymentProcessing, request);
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }

        [AllowAnonymous]
        public override Task<entImmigrationPaymentTransactionForPayment> SavePaymentResponse(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction).SetPaymentTransactionByPaymentTranNo(request.PaymentTransactionNo);
                IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(lbusImmigrationPaymentTransaction.idoBase.provider_type_value);
                if (paymentProcessing != null)
                {
                    lbusImmigrationPaymentTransaction = PaymentProcessing.SavePaymentTransactionResponse(paymentProcessing, request);
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override Task<entImmigrationPaymentTransactionForPayment> CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(request.ProviderTypeValue);
                if (paymentProcessing != null)
                {
                    lbusImmigrationPaymentTransaction = PaymentProcessing.CheckProviderTransactionStatus(paymentProcessing, request);
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override Task<entImmigrationPaymentTransactionForPayment> GetProviderTransactionStatusResponse(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(request.ProviderTypeValue);
                if (paymentProcessing != null)
                {
                    lbusImmigrationPaymentTransaction = PaymentProcessing.CheckProviderTransactionStatus(paymentProcessing, request);
                }
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override Task<entImmigrationPaymentTransactionForPayment> CancelPaymentTransaction(entLongData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction).CancelImmiPaymentTransaction(request.Data);
                //IPaymentProcessing paymentProcessing = PaymentTransactionFactory.GetPaymentTransactionByProvider(lbusImmigrationPaymentTransaction.idoBase.provider_type_value);
                //if (paymentProcessing != null)
                //{
                //    lbusImmigrationPaymentTransaction = PaymentProcessing.CancelPaymentTransaction(paymentProcessing, request.Data);
                //}
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        [AllowAnonymous]
        public override Task<entImmigrationPaymentTransactionForPayment> OpenPaymentTransactionByURL(entStringData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                blImmigrationPaymentTransaction lblImmigrationPaymentTransaction = new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction);
                lblImmigrationPaymentTransaction.OpenPaymentTransactionByURL(request);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }

        #endregion

        #region MPaisa
        [AllowAnonymous]
        public override Task<entImmigrationPaymentTransactionForPayment> CreateMPaisaPaymentTransactionRequestUrl(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMPaisaTransaction lblMPaisaTransaction = new blMPaisaTransaction(new busMPaisaTransaction());
                lbusImmigrationPaymentTransaction = lblMPaisaTransaction.CreateMPaisaPaymentTransactionRequestUrl(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        [AllowAnonymous]
        public override async Task<entImmigrationPaymentTransactionForPayment> UpdateMPaisaProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMPaisaTransaction lblMPaisaTransaction = new blMPaisaTransaction(new busMPaisaTransaction());
                lbusImmigrationPaymentTransaction = lblMPaisaTransaction.UpdateMPaisaProviderTransactionStatus(request);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return await Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }


        #endregion

        #region MyCash

        public override async Task<entImmigrationPaymentTransactionForPayment> UpdateMyCashPaymentRequestResponse(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMyCashTransaction lblMyCashTransaction = new blMyCashTransaction(new busMyCashTransaction());
                lbusImmigrationPaymentTransaction = lblMyCashTransaction.UpdateMyCashPaymentRequest(request);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return await Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override async Task<entImmigrationPaymentTransactionForPayment> ProcessMyCashPaymentOTP(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetStaticUserInfo();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMyCashTransaction lblMyCashTransaction = new blMyCashTransaction(new busMyCashTransaction());
                lbusImmigrationPaymentTransaction = lblMyCashTransaction.ProcessMyCashPaymentOTP(request);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return await Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }
        public override async Task<entImmigrationPaymentTransactionForPayment> UpdateMyCashPaymentOTPResponse(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMyCashTransaction lblMyCashTransaction = new blMyCashTransaction(new busMyCashTransaction());
                lbusImmigrationPaymentTransaction = lblMyCashTransaction.UpdateMyCashPaymentOTPResponse(request);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return await Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }

        public override async Task<entImmigrationPaymentTransactionForPayment> ProcessMyCashPaymentApproveMethod(entImmigrationPaymentTransactionForPayment request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransaction);
                DBInfo.iDBInfo.BeginTransaction();
                blMyCashTransaction lblMyCashTransaction = new blMyCashTransaction(new busMyCashTransaction());
                lbusImmigrationPaymentTransaction = lblMyCashTransaction.ProcessMyCashPaymentApproveMethod(request);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return await Task.FromResult(new entImmigrationPaymentTransactionForPayment().GetProto(lbusImmigrationPaymentTransaction));
        }


        #endregion

        #region Batch 

        [AllowAnonymous]
        public override Task<entImmigrationPaymentTransactionForPaymentList> GetInProgressPaymentTransaction(Empty request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetInfoForOnlinePayment();
            List<busImmigrationPaymentTransaction> lstbusImmigrationPaymentTransactionList = new List<busImmigrationPaymentTransaction>();
            try
            {
                lstbusImmigrationPaymentTransactionList = new blImmigrationPaymentTransaction(new busImmigrationPaymentTransaction()).
                    GetInProgressPaymentTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionForPaymentList().GetProto(lstbusImmigrationPaymentTransactionList));
        }

        #endregion

        #region Search
        [Authorize]
        public override Task<entImmigrationPaymentTransactionSearch> CreateImmiPaymentTransactionSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entImmigrationPaymentTransactionSearch());
        }
        [Authorize]
        public override Task<entImmigrationPaymentTransactionSearchResult> SearchImmiPaymentTransactionSearch(entImmigrationPaymentTransactionSearch request, ServerCallContext context)
        {
            busImmigrationPaymentTransactionSearch lbusImmigrationPaymentTransactionSearch = new busImmigrationPaymentTransactionSearch();
            busSearchResultSet<busImmigrationPaymentTransactionSearchResultSet> result = new busSearchResultSet<busImmigrationPaymentTransactionSearchResultSet>();
            try
            {
                request.GetBus(lbusImmigrationPaymentTransactionSearch);
                if(!string.IsNullOrWhiteSpace(lbusImmigrationPaymentTransactionSearch.sort_column))
                {
                    lbusImmigrationPaymentTransactionSearch.OrderByColumnName = lbusImmigrationPaymentTransactionSearch.sort_column;
                    lbusImmigrationPaymentTransactionSearch.Ascending = lbusImmigrationPaymentTransactionSearch.sort_order;
                }
                else
                {
                    lbusImmigrationPaymentTransactionSearch.OrderByColumnName = "TRA.PAYMENT_IMMIGRATION_TRANSACTION_ID";
                    lbusImmigrationPaymentTransactionSearch.Ascending = false;
                }
                result = blBase.SearchResultSetByPage<busImmigrationPaymentTransactionSearchResultSet, busImmigrationPaymentTransactionSearch>(lbusImmigrationPaymentTransactionSearch);
                if(result != null && result.TotalCount >0)
                {
                    foreach(var obj in result.SearchResult)
                    {
                        blImmigrationPaymentTransaction.SetValueForBSPStatusCheck(obj);
                    }
                }
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new entImmigrationPaymentTransactionSearchResult().GetProto(result));
        }

        [Authorize]
        public override Task<entImmigrationPaymentTransactionForPayment> CheckImmiPaymentTransactionStatus(entLongData request, ServerCallContext context)
        {

            return base.CheckImmiPaymentTransactionStatus(request, context);
        }
        #endregion

        #region If Payment Success from provider but not in application

        public override Task<entImmigrationPaymentTransaction> InitiatePaymentReceiptIfPaymentSuccessFromProvider(entLongStringData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                lbusImmigrationPaymentTransaction.userInfo = DBInfo.iDBInfo.iUserInfo;
                new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction).InitiatePaymentReceiptIfPaymentSuccessFromProvider(request);
            }
            catch(Exception e)
            {
                e.ReThrowException();
            }

            return Task.FromResult(new entImmigrationPaymentTransaction().GetProto(lbusImmigrationPaymentTransaction));
        }
        #endregion

        #region Update Online Payment Status By Manually
        [Authorize]
        public override Task<entStringData> UpdateOnlinePaymentResponseCodeByManually(entLongStringData request, ServerCallContext context)
        {
            PaymentInterfaceUtility.SetUserInfoFromToken();
            entStringData lentStringData = new entStringData();
            busImmigrationPaymentTransaction lbusImmigrationPaymentTransaction = new busImmigrationPaymentTransaction();
            try
            {
                lbusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = request.Data;
                DBInfo.iDBInfo.BeginTransaction();
                lentStringData = new blImmigrationPaymentTransaction(lbusImmigrationPaymentTransaction).
                    UpdateOnlinePaymentResponseCodeByManually(request.Data1);
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }
        #endregion
    }
}
