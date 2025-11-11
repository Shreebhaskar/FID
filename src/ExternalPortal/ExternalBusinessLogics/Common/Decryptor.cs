using Galaxy.Common;
using Galaxy.SecurityServices;
using Newtonsoft.Json;
using PaymentInterface.BusinessObjects;
using System.Text;

namespace ExternalBusinessLogics
{
    internal static class PaymentDecryptor
    {
        internal static T DecryptOnlinPaymentResponse<T>(string data,string key)
        {
            try
            {
                var Bytes = StringToByteArray(data);
                string str_encdata = System.Text.Encoding.UTF8.GetString(Bytes);
                string decrypt_client_data = AESEncryption.AESDecrypt22(str_encdata, key);
                return JsonConvert.DeserializeObject<T>(decrypt_client_data);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e.ToString());
                throw e;
            }
        }
        internal static byte[] StringToByteArray(string hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
        public static string ByteArrayToString(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }
    }
}
