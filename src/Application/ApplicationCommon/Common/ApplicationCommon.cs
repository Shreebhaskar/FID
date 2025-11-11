using Galaxy.APIUtility;
using Galaxy.Common;
using Galaxy.SecurityServices;
using ITGCommonServiceContract;
using System;

namespace ApplicationCommon
{
    public static class ApplicationUtility
    {
        public static JWTUserData GetJWTUserData()
        {
            try
            {
                JWTUserData lJWTUserData = new JWTUserData();
                lJWTUserData.user_login_id = JsonToken.Instance.GetUserLoginID();
                lJWTUserData.client_code = JsonToken.Instance.GetClientCode();
                return lJWTUserData;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static gRPCMetadata GetgRPCMetadata()
        {
            try
            {
                string token = JsonToken.Instance.CurrentUserToken;
                gRPCMetadata lgRPCMetadata = new gRPCMetadata(token);
                return lgRPCMetadata;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static entCommonparam UploadFiles(string aFileBasePath, string aAbsoluteFilePath, string aFileName, string abase64_file_content)
        {
            entCommonparam lentCommonparam = new entCommonparam();
            lentCommonparam.Boolparam = false;
            try
            {
                if (!string.IsNullOrEmpty(aFileBasePath) && !string.IsNullOrEmpty(aAbsoluteFilePath) && !string.IsNullOrEmpty(aFileName) && !string.IsNullOrEmpty(abase64_file_content))
                {
                    if (!Directory.Exists(aAbsoluteFilePath))
                    {
                        Directory.CreateDirectory(aAbsoluteFilePath);
                    }

                    using (FileStream fileStr = new FileStream(aAbsoluteFilePath + "/" + aFileName, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        string base64 = abase64_file_content.Split(',')[1];
                        byte[] byteArr = Convert.FromBase64String(base64);
                        fileStr.Write(byteArr, 0, byteArr.Length);
                        lentCommonparam.Boolparam = true;
                        lentCommonparam.Stringparam = aFileName;
                        lentCommonparam.Longparam = fileStr.Length;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentCommonparam;
        }


    }

}
