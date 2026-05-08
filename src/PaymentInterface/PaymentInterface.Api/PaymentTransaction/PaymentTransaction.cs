using DocumentFormat.OpenXml.Office2016.Excel;
using Galaxy.APIUtility;
using Grpc.Core;
using ITGCommonServiceContract;
using PaymentInterface.Entity;
using RestSharp;
using static PaymentInterface.Entity.PaymentTransactionService;

namespace PaymentInterface.Api
{
    public class PaymentTransactionConstant
    {
        public class ProviderType
        {
            public const string PRO_TYP_MPISA = "MPISA";
            public const string PRO_TYPE_MYCASH = "MYCSH";
            public const string PRO_TYPE_VISA = "VISA";
            public const string PRO_TYPE_MASTER = "MASTR";
            public const string PRO_TYPE_AME_EXP = "AMREX";
            public const string PRO_TYPE_DIN_CLB = "DICLB";
            public const string PRO_TYPE_BSP_DEB_CRD = "BSPCR";
        }

        public static class PaymentResponseStatus
        {
            public const string SUCCESS = "SUCSS";
            public const string FAILURE = "FAILR";
            public const string IN_PROGRESS = "INPRO";
            public const string PAY_INITIATED = "PYINI";
        }
    }

    public class PaymentTransaction
    {
        public static async Task<entImmigrationPaymentTransactionForPayment> CreatePaymentTransaction(PaymentTransactionServiceClient client, entImmigrationPaymentTransactionForPayment request, Metadata metaData)
        {
            if (request.ProviderTypeValue == PaymentTransactionConstant.ProviderType.PRO_TYP_MPISA)
            {
                await MPaisaTransaction.SubmitMpaisaTransaction(request);
                request = await client.CreateMPaisaPaymentTransactionRequestUrlAsync(request, metaData);
            }
            else if (request.ProviderTypeValue == PaymentTransactionConstant.ProviderType.PRO_TYPE_MYCASH)
            {
                await MyCashTransaction.SubmitMyCashTransaction(request);
                request = await client.UpdateMyCashPaymentRequestResponseAsync(request, metaData);
                if (request.ResponseCode == "0" && request.PaymentResponseCodeValue != PaymentTransactionConstant.PaymentResponseStatus.FAILURE)
                {
                    request = await client.ProcessMyCashPaymentOTPAsync(request, metaData);
                    await MyCashTransaction.SubmitMyCashTransaction(request);
                    request = await client.UpdateMyCashPaymentOTPResponseAsync(request, metaData);
                }
            }
            return await Task.FromResult(request);
        }
        public static async Task<entImmigrationPaymentTransactionForPayment> SavePaymentResponse(PaymentTransactionServiceClient client, entImmigrationPaymentTransactionForPayment request, Metadata metaData)
        {
            if (request.ProviderTypeValue == PaymentTransactionConstant.ProviderType.PRO_TYPE_MYCASH)
            {
                await MyCashTransaction.SubmitMyCashTransaction(request);
                request = await client.SavePaymentResponseAsync(request, metaData);
            }
            return request;
        }
        public static async Task<entImmigrationPaymentTransactionForPayment> CheckProviderTransactionStatus(PaymentTransactionServiceClient client, entImmigrationPaymentTransactionForPayment request, Metadata metaData)
        {
            if (request.ProviderTypeValue == PaymentTransactionConstant.ProviderType.PRO_TYP_MPISA)
            {
                if (request.PaymentResponseCodeValue == PaymentTransactionConstant.PaymentResponseStatus.IN_PROGRESS)
                {
                    await MPaisaTransaction.StatusCheckMpaisaTransaction(request);


                    request = await client.UpdateMPaisaProviderTransactionStatusAsync(request, metaData);
                    if (request.PaymentResponseCodeValue == PaymentTransactionConstant.PaymentResponseStatus.SUCCESS)
                    {
                        await MPaisaTransaction.SendResponseToPermitReceiptApi(request);
                    }
                }
            }
        //    else if (request.ProviderTypeValue == BSPConstant.PRO_TYPE_VISA ||
        //        request.ProviderTypeValue ==  BSPConstant.PRO_TYPE_BSP_DEB_CRD)
        //    {
        //        using (var httpClient = new HttpClient())
        //        {
        //            // URL to which the request will be sent
        //            var url = request.ProviderReturnUrl;

        //            // Create form content
        //            var formData = new Dictionary<string, string>
        //{
        //    { "nar_msgType", "AS" },
        //    { "nar_merTxnTime", "20240903130950" },
        //    { "nar_merBankCode", "01" },
        //    { "nar_orderNo", "1000000144" },
        //    { "nar_merId", "800110108001005" },
        //    { "nar_txnCurrency", "242" },
        //    { "nar_txnAmount", "875.43" },
        //    { "nar_remitterEmail", "null" },
        //    { "nar_remitterMobile", "null" },
        //    { "nar_cardType", "VI" },
        //    { "nar_checkSum", "96766b81d8132c8ae399c569700f34b57b86ec6460d4b7e990f4a4da7d4b8372" },
        //    { "nar_paymentDesc", "0670-2408000030A" },
        //    { "nar_version", "1.0" },
        //    { "nar_returnUrl", "http://localhost:9422/PaymentTransaction/getbspresponse/150" },
        //    { "nar_Secure", "MERSECURE" }
        //};

        //            // Convert form data to HttpContent
        //            var content = new FormUrlEncodedContent(formData);

        //            // Send POST request
        //            HttpResponseMessage response = await httpClient.PostAsync(url, content);

        //            // Check if the request was successful
        //            if (response.IsSuccessStatusCode)
        //            {
        //                Console.WriteLine("Form submitted successfully.");
        //                // Read response content if needed
        //                string responseBody = await response.Content.ReadAsStringAsync();
        //                Console.WriteLine(responseBody);
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Error: {response.StatusCode}");
        //            }
        //        }
        //    }
            return await Task.FromResult(request);
        }

        internal static async Task SendResponseToPermitReceiptApi(string receiptUrl,string receiptData)
        {
            try
            {
                if (!string.IsNullOrEmpty(receiptUrl))
                {
                    Uri uri = new Uri(receiptUrl, UriKind.Absolute);
                    entStringData lentStringData = new entStringData() { Data = receiptData };
                    RestClient _client = new RestClient();
                    RestRequest restrequest = new RestRequest(uri, Method.Post);
                    restrequest.AddJsonBody(lentStringData);
                    RestResponse response = _client.Execute(restrequest);
                }
            }
            catch(Exception e)
            {
                throw e;
            }
            await Task.FromResult(0);
        }
    }
}
