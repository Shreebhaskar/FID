using Galaxy.Common;
using Galaxy.SecurityServices;
using PaymentInterface.BusinessObjects;

namespace PaymentInterface.BusinessLogics
{
    internal class Encryptor
    {
        public static string CreateEncryptedPaymentTransactionRequest(busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            if (abusPaymentTransactionRequest == null)
                return string.Empty;

            string data = GetEncryptedPaymentRequest(JsonUtility.SerializeObject(abusPaymentTransactionRequest));
            string fidPaymentGatewayUrl = ConfigurationManager.AppSettings["FIDPaymentGateWayUrl"];
            return $"{fidPaymentGatewayUrl}/{data}";
        }

        public static string GetEncryptedPaymentRequest(string data)
        {
            if (string.IsNullOrEmpty(data))
                return string.Empty;

            try
            {
                string key = PaymentInterfaceUtility.GetPaymentKey();
                string encrypted_data = AESEncryption.AESEncrypt22(data, key);
                return ByteArrayToString(System.Text.Encoding.UTF8.GetBytes(encrypted_data));
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return string.Empty;
        }
        public static string ByteArrayToString(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }
    }
}
