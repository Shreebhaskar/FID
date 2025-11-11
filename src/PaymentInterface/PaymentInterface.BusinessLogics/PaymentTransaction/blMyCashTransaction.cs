using Galaxy.Common;
using Galaxy.SecurityServices;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    public class blMyCashTransaction : blImmigrationPaymentTransaction, IPaymentProcessing
    {
        public busMyCashTransaction ibusMyCashTransaction { get; internal set; }
        public blMyCashTransaction(busMyCashTransaction abusMyCashTransaction) : base(abusMyCashTransaction)
        {
            ibusMyCashTransaction = abusMyCashTransaction;
        }

        #region Calculate
        public busImmigrationPaymentTransaction CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                    !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    ibusImmigrationPaymentTransaction.idoBase.provider_type_value = request.ProviderTypeValue;
                    ibusImmigrationPaymentTransaction.idoBase.card_type = request.CardType;
                    //LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    request.IentProviderMaster.GetBus(ibusImmigrationPaymentTransaction.ibusProviderMaster);
                    CalculateMyCashTransactionFees(request);
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void CalculateMyCashTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            decimal provider_transaction_charge = 0;

            CalculateTransactionChargesForEachCardType(ibusImmigrationPaymentTransaction.ibusProviderMaster.ilstbusProviderMasterCardType,
                    ibusImmigrationPaymentTransaction.idoBase.transaction_amount);

            busProviderMasterCardType lbusProviderMasterCardType = ibusImmigrationPaymentTransaction?.ibusProviderMaster?.ibusProviderMasterCardType;

            if (lbusProviderMasterCardType != null && lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges != null &&
                lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges.idoBase != null)
            {
                provider_transaction_charge = lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges.idoBase.provider_transaction_charge;
            }

            ibusImmigrationPaymentTransaction.idoBase.transaction_fees = Math.Round(((ibusImmigrationPaymentTransaction.idoBase.transaction_amount * provider_transaction_charge) / 100), 2, MidpointRounding.AwayFromZero);
            ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount = Math.Round(ibusImmigrationPaymentTransaction.idoBase.transaction_amount + ibusImmigrationPaymentTransaction.idoBase.transaction_fees, 2, MidpointRounding.AwayFromZero);
        }
        #endregion

        #region Create

        public busImmigrationPaymentTransaction CreatePaymentTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                    !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no = request.PayerMobileNo;
                    ibusImmigrationPaymentTransaction.idoBase.provider_return_url = ConfigurationManager.AppSettings["PaymentMyCashReturnUrl"].ToString();
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetClientAccountDetails();

                    if (ibusMyCashTransaction != null && ibusMyCashTransaction.mycashidoBase != null &&
                        !string.IsNullOrWhiteSpace(ibusMyCashTransaction.mycashidoBase.api_key))
                    {
                        ProcessMyCashPaymentRequest();
                    }
                    InternalSave();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void SetClientAccountDetails()
        {
            busImmigrationProviderAccount lbusImmigrationProviderAccount = new busImmigrationProviderAccount();
            if (ibusImmigrationPaymentTransaction?.ibusProviderMaster?.ibusImmigrationProviderAccount?.idoBase?.immigration_provider_account_id > 0)
            {
                lbusImmigrationProviderAccount = ibusImmigrationPaymentTransaction.ibusProviderMaster.ibusImmigrationProviderAccount;
            }
            if (lbusImmigrationProviderAccount == null || lbusImmigrationProviderAccount.idoBase == null || lbusImmigrationProviderAccount.idoBase.immigration_provider_account_id <= 0)
            {
                lbusImmigrationProviderAccount = blImmigrationProviderAccount.GetImmigrationPaymentTransactionAccount(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
            }

            ibusMyCashTransaction.mycashidoBase.api_key = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.api_key);
            ibusMyCashTransaction.mycashidoBase.username = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.username);
            ibusMyCashTransaction.mycashidoBase.password = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.password);
            ibusMyCashTransaction.mycashidoBase.product_id = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.product_id);
            ibusMyCashTransaction.mycashidoBase.mycash_mobile_no = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.mycash_mobile_no);
        }
        private void ProcessMyCashPaymentRequest()
        {
            try
            {
                if (!string.IsNullOrEmpty(ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no))
                {
                    string mycash_narration = GetNarration();

                    string formcontentdata = CreateFormContentData(PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Payment_Request, mycash_narration);
                    ibusImmigrationPaymentTransaction.idoBase.provider_request_data = formcontentdata;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
            }
        }
        public string CreateFormContentData(string method_name, string param1)
        {
            string formcontentdata = string.Empty;

            ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount = ibusImmigrationPaymentTransaction.idoBase.transaction_amount + ibusImmigrationPaymentTransaction.idoBase.transaction_fees;
            if (method_name == PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Payment_Request)
            {
                formcontentdata = $"" +
                       $"api_key={ibusMyCashTransaction.mycashidoBase.api_key}&" +
                       $"username={ibusMyCashTransaction.mycashidoBase.username}&" +
                       $"password={ibusMyCashTransaction.mycashidoBase.password}&" +
                       $"method={PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Payment_Request}&" +
                       $"product_id={ibusMyCashTransaction.mycashidoBase.product_id}&" +
                       $"amount={ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount.ToString("0.00")}&" +
                       $"customer_mobile={ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no}&" +
                       $"merchant_mobile={ibusMyCashTransaction.mycashidoBase.mycash_mobile_no}&" +
                       $"narration={param1}&" +
                       $"order_id={ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no}";
            }
            else if (method_name == PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Approve_Payment)
            {
                formcontentdata = $"" +
                        $"api_key={ibusMyCashTransaction.mycashidoBase.api_key}&" +
                        $"username={ibusMyCashTransaction.mycashidoBase.username}&" +
                        $"password={ibusMyCashTransaction.mycashidoBase.password}&" +
                        $"method={PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Approve_Payment}&" +
                        $"request_id={ibusImmigrationPaymentTransaction.idoBase.request_id}&" +
                        $"otp={param1}&" +
                        $"customer_mobile={ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no}";
            }
            else if (method_name == PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_SendOTP)
            {
                formcontentdata = $"" +
                        $"api_key={ibusMyCashTransaction.mycashidoBase.api_key}&" +
                        $"username={ibusMyCashTransaction.mycashidoBase.username}&" +
                        $"password={ibusMyCashTransaction.mycashidoBase.password}&" +
                        $"method={PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_SendOTP}&" +
                        $"mobile_number={ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no}";
            }

            return formcontentdata;
        }
        private string GetNarration()
        {
            return $"Products:{ibusMyCashTransaction.mycashidoBase.product_id}|Total:{ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount}|" +
                $"Client:{ibusImmigrationPaymentTransaction.idoBase.source_ref_value + "-" + ibusImmigrationPaymentTransaction.idoBase.source_primary_key}";
        }

        public busImmigrationPaymentTransaction UpdateMyCashPaymentRequest(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);

                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                        !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    cdoMyCashTransaction lcdoMyCashTransaction = GetMyCashResponseData(request.ProviderResponseData);
                    if (lcdoMyCashTransaction != null && lcdoMyCashTransaction.response_code == 0 && lcdoMyCashTransaction.request_id > 0)
                    {
                        ibusImmigrationPaymentTransaction.idoBase.response_code = Convert.ToString(lcdoMyCashTransaction.response_code);
                        ibusImmigrationPaymentTransaction.idoBase.request_id = lcdoMyCashTransaction.request_id;
                        ibusImmigrationPaymentTransaction.idoBase.provider_response_data = request.ProviderResponseData;
                        ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_REQUEST_INITIATED;
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = "My cash payment requested successfully.";
                    }
                    else
                    {
                        SetFailResponseCode();
                    }
                    InternalSave();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }

        public busImmigrationPaymentTransaction ProcessMyCashPaymentOTP(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                if (!string.IsNullOrWhiteSpace(request.PayerMobileNo))
                {
                    LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetClientAccountDetails();
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    string formcontentdata = CreateFormContentData(PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_SendOTP, string.Empty);
                    ibusImmigrationPaymentTransaction.idoBase.provider_request_data = formcontentdata;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        public busImmigrationPaymentTransaction UpdateMyCashPaymentOTPResponse(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                cdoMyCashTransaction lcdoMyCashTransaction = GetMyCashResponseData(request.ProviderResponseData);

                ibusImmigrationPaymentTransaction.idoBase.response_code = Convert.ToString(lcdoMyCashTransaction.response_code);
                ibusImmigrationPaymentTransaction.idoBase.provider_response_data = request.ProviderResponseData;
                if (ibusImmigrationPaymentTransaction.idoBase.response_code == "0" && !string.IsNullOrWhiteSpace(lcdoMyCashTransaction.message))
                {
                    ibusImmigrationPaymentTransaction.idoBase.response_code_description = lcdoMyCashTransaction.message;
                }
                else
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                }
                InternalSave();
            }
            catch(Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }

        #endregion

        #region Response

        public busImmigrationPaymentTransaction ProcessMyCashPaymentApproveMethod(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(request.PayerMobileNo))
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = request.PaymentImmigrationTransactionId;
                    Open();
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetClientAccountDetails();
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    string formcontentdata = CreateFormContentData(PaymentInterfaceConstants.Payment_Transaction.MyCash.MN_Approve_Payment, request.Otp);
                    ibusImmigrationPaymentTransaction.idoBase.provider_request_data = formcontentdata;
                    InternalSave();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        public busImmigrationPaymentTransaction SavePaymentTransactionResponse(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = request.PaymentImmigrationTransactionId;
                Open();

                cdoMyCashTransaction responsTransaction = GetMyCashResponseData(request.ProviderResponseData);

                ibusImmigrationPaymentTransaction.idoBase.response_code = Convert.ToString(responsTransaction.response_code);

                if (ibusImmigrationPaymentTransaction.idoBase.response_code == "0" && !string.IsNullOrWhiteSpace(responsTransaction.message) &&
                    !string.IsNullOrWhiteSpace(responsTransaction.transaction_id))
                {
                    ibusImmigrationPaymentTransaction.idoBase.response_code_description = responsTransaction.message;
                    ibusImmigrationPaymentTransaction.idoBase.transaction_ref_no = responsTransaction.reference_number;
                    ibusImmigrationPaymentTransaction.idoBase.transaction_id = responsTransaction.transaction_id;
                    ibusMyCashTransaction.mycashidoBase.amount_debit = responsTransaction.amount_debit;
                    ibusMyCashTransaction.mycashidoBase.amount_credit = responsTransaction.amount_credit;
                    ibusMyCashTransaction.mycashidoBase.fee = responsTransaction.fee;
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS;
                }
                else
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                }
                ibusImmigrationPaymentTransaction.idoBase.provider_response_data = request.ProviderResponseData;
                ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_RESPONSE_RECEIVED;
                InternalSave();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
            SetPaymentResultPageAsPerCondition();
            return ibusImmigrationPaymentTransaction;
        }
        private cdoMyCashTransaction GetMyCashResponseData(string provider_response_data = "")
        {
            try
            {
                return JsonConvert.DeserializeObject<cdoMyCashTransaction>(provider_response_data);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = provider_response_data;
            }
            return null;
        }

        #endregion

        #region Status
        public busImmigrationPaymentTransaction CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request)
        {
            throw new NotImplementedException();
        }
        public busImmigrationPaymentTransaction GetProviderTransactionStatusResponse(entImmigrationPaymentTransactionForPayment request)
        {

            return ibusImmigrationPaymentTransaction;
        }
        #endregion

        #region Cancel

        public busImmigrationPaymentTransaction CancelPaymentTransaction(long payment_immigration_transaction_id)
        {
            if (payment_immigration_transaction_id < 0)
                return ibusImmigrationPaymentTransaction;

            CancelImmiPaymentTransaction(payment_immigration_transaction_id);

            return ibusImmigrationPaymentTransaction;
        }

        #endregion
    }
}
