using Galaxy.SecurityServices;
using Grpc.Core;
using ITGCommonServiceContract;
using ApplicationUtility;
using PaymentEntityService;
using Galaxy.Common;
using PaymentInterface.BusinessObjects;
using Microsoft.AspNetCore.Authorization;
using PaymentInterface.BusinessLogics;
using ExternalBusinessLogics;
using ApplicationObjects;
using Google.Protobuf.WellKnownTypes;
using Galaxy.BaseObjects;
using Galaxy.BaseObjectLogics;
using ApplicationEntity;
using Galaxy.DBUtility;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;
using Microsoft.AspNetCore.Server.HttpSys;
namespace PaymentService
{
    public class PaymentService : PaymentEntityService.PaymentService.PaymentServiceBase
    {
        public PaymentService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
        [AllowAnonymous]
        public override Task<entStringData> CreateImmiPaymentGatewayUrl(entPaymentRequestData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                var data1 = new
                {
                    source_ref_value = request.SourceRefValue,
                    source_primary_key = request.SourcePrimaryKey,
                    return_url = request.ReturnUrl,
                    PayAmount = request.PayAmount,
                    SourceRefNo = request.SourceRefNo
                };
                var data = JsonUtility.SerializeObject(data1);
                lentStringData.Data = ExternalBusinessLogics.Encryptor.CreateEncryptedPaymentTransactionRequest(data);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        public override Task<entDDLData> GetPaymentInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = PaymentConstants.Receipt.Config.Payent_mode_ID + "," + PermitApplicationConstants.PermitApplication.permit_type_id
                    + "," + PaymentConstants.Receipt.Config.receipt_type_ID + "," + PaymentConstants.Receipt.Config.Payent_Verification_ID;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentMode", PaymentConstants.Receipt.Config.Payent_mode_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPermitTypeValue", PermitApplicationConstants.PermitApplication.permit_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLPaymentVerificationType", PaymentConstants.Receipt.Config.Payent_Verification_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLReceiptType", PaymentConstants.Receipt.Config.receipt_type_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entPermitApplicationPaymentDetails> LoadOnlinePaymentResponseFromURL(entStringData request, ServerCallContext context)
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            try
            {
                if (request.Data != null)
                {
                    DBInfo.iDBInfo.BeginTransaction();
                    blReceipt lblReceipt = new blReceipt(new busReceipt());
                    lbusPermitApplicationPaymentDetails = lblReceipt.LoadOnlinePaymentResponseFromURL(request.Data);
                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationPaymentDetails.GetProt());
        }

        public override Task<entOfflinePaymentTransaction> CreateOfflinePaymentTransaction(Empty request, ServerCallContext context)
        {
            busOfflinePaymentTransaction lbusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
            try
            {
                blOfflinePaymentTransaction blOfflinePaymentTransaction = new blOfflinePaymentTransaction(lbusOfflinePaymentTransaction);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusOfflinePaymentTransaction.GetProto());
        }

        public override Task<entOfflinePaymentTransaction> SaveOfflinePaymentTransaction(entOfflinePaymentTransaction request, ServerCallContext context)
        {
            busOfflinePaymentTransaction lbusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                ApplicationWrapper.SetUserInfo();
                lbusOfflinePaymentTransaction.GetBus(request);
                blOfflinePaymentTransaction lblOfflinePaymentTransaction = new blOfflinePaymentTransaction(lbusOfflinePaymentTransaction);
                lblOfflinePaymentTransaction.SaveOfflinePaymentTransaction();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusOfflinePaymentTransaction.GetProto());
        }

        public override Task<entOfflinePaymentTransaction> OpenOfflinePaymentTransaction(entLongData request, ServerCallContext context)
        {
            busOfflinePaymentTransaction lbusOfflinePaymentTransaction = new busOfflinePaymentTransaction();
            try  

            {
                if (request.Data > 0)
                {
                    lbusOfflinePaymentTransaction.idoBase.offline_payment_transaction_id = request.Data;
                    blOfflinePaymentTransaction lblOfflinePaymentTransaction = new blOfflinePaymentTransaction(lbusOfflinePaymentTransaction);
                    lblOfflinePaymentTransaction.OpenOfflinePaymentTransaction();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusOfflinePaymentTransaction.GetProto());
        }


        public override Task<entSearchPaymentVerification> CreatePaymentVerificationSearch(Empty request, ServerCallContext context)
        {
            busPaymentVerificationSearch lbusPaymentVerificationSearch = new busPaymentVerificationSearch();
            try
            {
                lbusPaymentVerificationSearch = new busPaymentVerificationSearch();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPaymentVerificationSearch.GetProto());
        }

        public override Task<entPaymentVerificationResultSet> SearchPaymentVerification(entSearchPaymentVerification aentSearchPaymentVerification, ServerCallContext context)
        {
            entPaymentVerificationResultSet lentPaymentVerificationResultSet = new entPaymentVerificationResultSet();
            busSearchResultSet<busPaymentVerificationSet> result = new busSearchResultSet<busPaymentVerificationSet>();
            try
            {
                busPaymentVerificationSearch lbusPaymentVerificationSearch = new busPaymentVerificationSearch();
                lbusPaymentVerificationSearch.GetBus(aentSearchPaymentVerification);

                // implemented by kathir for visitiors visa
                if (lbusPaymentVerificationSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusPaymentVerificationSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusPaymentVerificationSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusPaymentVerificationSearch.permit_type_value = string.Empty;
                }

                result = blBase.SearchResultSetByPage<busPaymentVerificationSet, busPaymentVerificationSearch>(lbusPaymentVerificationSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentPaymentVerificationResultSet.PlstentPaymentVerificationSet.Add(obj.GetProto());
                    }
                    lentPaymentVerificationResultSet.TotalCount = result.TotalCount;
                    lentPaymentVerificationResultSet.PageNumber = result.PageNumber;
                    lentPaymentVerificationResultSet.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentPaymentVerificationResultSet);
        }

        public override Task<entByteData> GeneratePaymentTransactionReceipt(entLongStringData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (request.Data > 0)
                {
                    blReceipt lblReceipt = new blReceipt(new busReceipt());
                    lentByteData = lblReceipt.ViewPaymentTransactionReceipt(request);
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }


        public override Task<entSearchPermitApplicationPaymentReceipt> CreatePermitApplicationPaymentReceiptSearch(Empty request, ServerCallContext context)
        {
            busPermitApplicationPaymentReceiptSearch lbusPermitApplicationPaymentSearch = new busPermitApplicationPaymentReceiptSearch();
            try
            {
                lbusPermitApplicationPaymentSearch = new busPermitApplicationPaymentReceiptSearch();
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationPaymentSearch.GetProto());
        }

        public override Task<entPermitApplicationPaymentReceiptResultSet> SearchPermitApplicationPaymentReceipt(entSearchPermitApplicationPaymentReceipt aentSearchPermitApplicationPayment, ServerCallContext context)
        {
            entPermitApplicationPaymentReceiptResultSet lentPermitApplicationPaymentResultSet = new entPermitApplicationPaymentReceiptResultSet();
            try
            {
                busPermitApplicationPaymentReceiptSearch lbusPermitApplicationPaymentSearch = new busPermitApplicationPaymentReceiptSearch();
                lbusPermitApplicationPaymentSearch.GetBus(aentSearchPermitApplicationPayment);

                busPermitApplicationPaymentReceiptSet lbusPermitApplicationPaymentSet = new busPermitApplicationPaymentReceiptSet();
                busSearchResultSet<busPermitApplicationPaymentReceiptSet> result = new busSearchResultSet<busPermitApplicationPaymentReceiptSet>();

                // implemented by kathir for visitiors visa
                if (lbusPermitApplicationPaymentSearch.permit_type_value == PermitApplicationConstants.PermitApplicationType.VisitorsVisaPermitExtension)
                {
                    lbusPermitApplicationPaymentSearch.permit_category_value = PermitApplicationConstants.PermitApplication.Visitors_Visa_category;
                    lbusPermitApplicationPaymentSearch.application_type_value = PermitApplicationConstants.PermitApplication.Application_Extention;
                    lbusPermitApplicationPaymentSearch.permit_type_value = string.Empty;
                }

                result = blBase.SearchResultSetByPage<busPermitApplicationPaymentReceiptSet, busPermitApplicationPaymentReceiptSearch>(lbusPermitApplicationPaymentSearch);

                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    busPermitApplicationPaymentReceiptSet.SortResultByColumn(result.SearchResult, lbusPermitApplicationPaymentSearch);

                    foreach (var obj in result.SearchResult)
                    {
                        lentPermitApplicationPaymentResultSet.PlstentPermitApplicationPaymentReceiptSet.Add(obj.GetProto());
                    }
                    lentPermitApplicationPaymentResultSet.TotalCount = result.TotalCount;
                    lentPermitApplicationPaymentResultSet.PageNumber = result.PageNumber;
                    lentPermitApplicationPaymentResultSet.PageSize = result.PageSize;
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentPermitApplicationPaymentResultSet);
        }

        public override Task<entPermitApplicationPaymentDetails> LoadPermitApplicationPaymentDetails(entLongData request, ServerCallContext context)
        {
            busPermitApplicationPaymentDetails lbusPermitApplicationPaymentDetails = new busPermitApplicationPaymentDetails();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (request.Data > 0)
                {
                    lbusPermitApplication.idoBase.permit_application_id = request.Data;
                    blPermitApplication llblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    llblPermitApplication.OpenPermitApplication();

                    if (lbusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Naturalization)
                    {
                        var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3590);
                        var umsg = new uMessage
                        {
                            errorMsg = errorMessage,
                            errorMsgType = messageType.Error
                        };
                        lbusPermitApplicationPaymentDetails.errorMsgList.Add(umsg);
                    }

                    if (lbusPermitApplicationPaymentDetails.errorMsgList == null || lbusPermitApplicationPaymentDetails.errorMsgList.Count == 0)
                    {
                        blPermitApplication lblPermitApplication = new blPermitApplication(new busPermitApplication());
                        lbusPermitApplicationPaymentDetails = lblPermitApplication.LoadPermitApplicationPaymentDetails(request);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusPermitApplicationPaymentDetails.GetProto());
        }


        // 
        public override Task<entReceipt> OpenReceipt(entLongData request, ServerCallContext context)
        {
            busReceipt lbusReceipt = new busReceipt();
            try
            {
                lbusReceipt.idoBase.receipt_id = request.Data;
                blReceipt lblReceipt = new blReceipt(lbusReceipt);
                lblReceipt.OpenReceipt();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusReceipt.GetProto());
        }
        public override Task<entReceipt> LoadPaymentReceiptForAlter(entLongData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busReceipt lbusReceipt = new busReceipt();
            try
            {
                lbusReceipt.idoBase.receipt_id = request.Data;
                blReceipt lblReceipt = new blReceipt(lbusReceipt);
                lblReceipt.LoadPaymentReceiptForAlter();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusReceipt.GetProto());
        }
        public override Task<entDDL> GetListOfPermitApplicationNo(Empty request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entDDL lentDDL = new entDDL();
            try
            {
                //lentDDL = blReceipt.GetListOfPermitApplicationNo();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentDDL);
        }
        public override Task<entReceipt> AlterPermitApplicationPaymentReceipt(entReceipt request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            busReceipt lbusReceipt = new busReceipt();
            try
            {
                lbusReceipt.GetBus(request);
                lbusReceipt.userInfo = DBInfo.iDBInfo.iUserInfo;
                DBInfo.iDBInfo.BeginTransaction();
                blReceipt lblReceipt = new blReceipt(lbusReceipt);
                lblReceipt.AlterPermitApplicationPaymentReceipt();
                DBInfo.iDBInfo.EndTransaction();
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusReceipt.GetProto());
        }

        #region Online Payment Transaction Verification
        [Authorize]
        public override Task<entOnlinePaymentVerificationSearch> CreateNewOnlinePaymentVerificationSearch(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entOnlinePaymentVerificationSearch());
        }
        [Authorize]
        public override Task<entOnlinePaymentVerificationSearchResult> SearchOnlinePaymentVerification(entOnlinePaymentVerificationSearch request, ServerCallContext context)
        {
            busOnlinePaymentVerificationSearch lbusOnlinePaymentVerificationSearch = new busOnlinePaymentVerificationSearch();
            busSearchResultSet<busOnlinePaymentVerificationSearchResultSet> result = new busSearchResultSet<busOnlinePaymentVerificationSearchResultSet>();
            try
            {
                lbusOnlinePaymentVerificationSearch.GetBus(request);
                result = blBase.SearchResultSetByPage<busOnlinePaymentVerificationSearchResultSet, busOnlinePaymentVerificationSearch>(lbusOnlinePaymentVerificationSearch);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busOnlinePaymentVerificationSearchResult().GetProto(result));
        }
        [Authorize]
        public override Task<entStringData> VerifyOnlinePaymentTransaction(entLongStringData request, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            entStringData lentStringData = new entStringData();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                lentStringData = new blReceipt(new busReceipt()).VerifyOnlinePaymentTransaction(request);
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
