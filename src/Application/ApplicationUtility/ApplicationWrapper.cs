using ApplicationObjects;
using Galaxy.APIUtility;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using System.Reflection;
using AdminUtility;
using Grpc.Core;
using Galaxy.DBUtility;
using ApplicationConstants;
using ITGCommonServiceContract;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using JsonToken = Galaxy.SecurityServices.JsonToken;
using System.Text.RegularExpressions;
using ConfigurationManager = Galaxy.Common.ConfigurationManager;
using Master.Entity;
using ApplicationServiceUtility;
using System.Globalization;
using Galaxy.BaseObjectLogics;
using static ApplicationUtility.FileWrapper;
using System.Data;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using ITGAdminServiceContract;
using Galaxy.BaseModules;
using System.Runtime.Serialization.DataContracts;
using System.Runtime.Serialization;
using Galaxy.Workflow.Runtime;
using ApplicationEntity;
using DocumentFormat.OpenXml.Spreadsheet;
using UserInfo = Galaxy.Common.UserInfo;


namespace ApplicationUtility
{
    public static class ApplicationWrapper
    {

        public static class Messages
        {
            public static void SetMessages(busBase abusBase, dynamic Proto)
            {

                if (HasProperty(Proto, "Msg"))
                {
                    Proto.Msg = new entIEMessage();
                    if (abusBase.errorMsgList != null)
                    {
                        foreach (var obj in abusBase.errorMsgList)
                        {
                            entMsgDetail md = new entMsgDetail();
                            md.MsgID = obj.errorID;
                            md.MsgType = (entMessageType)obj.errorMsgType;
                            if (string.IsNullOrEmpty(obj.errorMsg))
                                obj.errorMsg = "";
                            md.MsgDescription = obj.errorMsg;
                            Proto.Msg.ErrorMessage.Add(md);
                        }
                        if (Proto.Msg.ErrorMessage != null && Proto.Msg.ErrorMessage.Count > 0)
                        {
                            Proto.Msg.HasError = true;
                        }
                    }

                    if (abusBase.infoMessge != null)
                    {
                        entMsgDetail md = new entMsgDetail();
                        md.MsgID = abusBase.infoMessge.errorID;
                        md.MsgType = (entMessageType)abusBase.infoMessge.errorMsgType;
                        md.MsgDescription = "";
                        if (abusBase.infoMessge.errorMsg != null)
                        {
                            md.MsgDescription = abusBase.infoMessge.errorMsg;
                        }
                        Proto.Msg.InfoMessage = md;
                    }

                }
            }

            public static void GetMessages(busBase abusBase, dynamic Proto)
            {

                if (HasProperty(Proto, "Msg"))
                {

                    if (Proto.Msg != null && Proto.Msg.ErrorMessage != null)
                    {
                        if (abusBase.errorMsgList == null)
                            abusBase.errorMsgList = new List<uMessage>();

                        foreach (var obj in Proto.Msg.ErrorMessage)
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = obj.MsgDescription;
                            luMessage.errorMsgType = (messageType)obj.MsgID;
                            abusBase.errorMsgList.Add(luMessage);
                        }
                    }

                    if (Proto.Msg != null && Proto.Msg.InfoMessage != null)
                    {
                        abusBase.infoMessge = new uMessage();
                        abusBase.infoMessge.errorID = Proto.Msg.InfoMessage.MsgID;
                        abusBase.infoMessge.errorMsgType = (messageType)Proto.Msg.InfoMessage.MsgType;
                        abusBase.infoMessge.errorMsg = Proto.Msg.InfoMessage.MsgDescription;
                    }
                }
            }
            public static bool HasProperty(dynamic obj, string name)
            {
                Type objType = obj.GetType();
                PropertyInfo lpropetyinfo = objType.GetProperty("Msg");
                if (lpropetyinfo != null)
                {
                    return true;
                }
                return false;
            }
            public static entIEMessage SetentErrorMessages(int aMessageNo)
            {
                entMsgDetail lentMsgDetail = new entMsgDetail();
                lentMsgDetail.MsgID = aMessageNo;
                lentMsgDetail.MsgType = entMessageType.Error;
                lentMsgDetail.MsgDescription = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                entIEMessage lentIEMessage = new entIEMessage();
                lentIEMessage.ErrorMessage.Add(lentMsgDetail);
                lentIEMessage.HasError = true;
                return lentIEMessage;
            }
        }

        public static string GetOneTimeOTPNumber()
        {
            string OTP = string.Empty;

            try
            {

                if (ConfigurationManager.AppSettings.Keys.Contains("SetDefaultOTP") && ConfigurationManager.AppSettings["SetDefaultOTP"].ToString() == "Y")
                {

                    if (ConfigurationManager.AppSettings.Keys.Contains("DefaultOTP"))
                    {
                        OTP = ConfigurationManager.AppSettings["DefaultOTP"].ToString();
                        return OTP;
                    }
                }

                Random rnd = new Random();
                for (int i = 0; i < 6; i++)
                {
                    int iRandomNumber = 0;
                    if (i == 0)
                    {
                        iRandomNumber = rnd.Next(1, 9);
                    }
                    else
                    {
                        iRandomNumber = rnd.Next(0, 9);
                    }
                    OTP += iRandomNumber;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return OTP;

        }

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

        public static JWTUserData GetDesrializedJWTUserData()
        {
            JWTUserData lJWTUserData = new JWTUserData();
            try
            {
                string token = JsonToken.Instance.CurrentUserToken;
                string tr = JsonToken.Instance.GetUserData();
                lJWTUserData = JsonUtility.DeserializeObject<JWTUserData>(tr);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lJWTUserData;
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
        public static uMessage GetuMessageByMessageNoForErrorMsgType(int aMessageNo)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                return luMessage;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static uMessage GetuMessageByMessageNoForInfoMsgType(int aMessageNo)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Information;
                return luMessage;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static string GetOldColumnValue(object iobjValue)
        {
            return iobjValue != null ? Convert.ToString(iobjValue) : string.Empty;
        }


        #region Rethrow Exception

        public static Exception ReThrowException(this Exception ex)
        {
            ErrorLog.Instance.WriteErrorLog(ex);
            DBInfo.iDBInfo.RollbackTransaction();

            if (ex is RpcException)
            {
                var e = ex as RpcException;
                if (!(e.StatusCode == StatusCode.Unauthenticated))
                {
                    if (ex.Message.Contains("User"))
                    {
                        if (ex.Message.Contains("Status(StatusCode=\"Internal\""))
                        {
                            throw new RpcException(new Status(StatusCode.Internal, ExtractDetailFromMessage(ex.Message)));
                        }
                        else
                        {
                            throw new RpcException(new Status(StatusCode.Internal, ex.Message));

                        }
                    }
                    else
                    {
                        throw new RpcException(new Status(StatusCode.Internal, "Technical Issue, Please Try After SomeTime"));

                    }
                    //throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                }
                else
                {
                    throw ex;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(ex.Message))
                {
                    if (ex.Message.Contains("User not found or registered in the system."))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                    }
                    else if (ex.Message.Contains("User is not active in the system."))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                    }
                    else if (ex.Message.Contains("User access in not valid for current date."))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                    }
                    else if (ex.Message.Contains("Update Failed"))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, ex.Message));
                    }
                    else if (ex.Message.Contains("Border Management service is down.Please Contact Adminstrator"))
                    {
                        throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(2523, false)));
                    }
                    else
                    {
                        throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                    }
                }
                else
                {
                    throw new RpcException(new Status(StatusCode.Internal, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                }
            }
        }

        private static string ExtractDetailFromMessage(string message)
        {
            // Simple approach to extract the detail part
            string prefix = "Detail=\"";
            string suffix = "\"";

            int startIndex = message.IndexOf(prefix) + prefix.Length;
            int endIndex = message.IndexOf(suffix, startIndex);

            if (startIndex > -1 && endIndex > -1)
            {
                return message.Substring(startIndex, endIndex - startIndex);
            }

            return message;
        }

        #endregion

        #region UserInfo

        private static object _setUserInfo = new object();
        public static void SetUserInfo()
        {
            lock (_setUserInfo)
            {
                DBInfo.iDBInfo.iUserInfo = UserInfo();

                if (DBInfo.iDBInfo.iUserInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.Unauthenticated, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                }
                else if (DBInfo.iDBInfo.iUserInfo.userLoginID.Length > 50)
                {
                    DBInfo.iDBInfo.iUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID.Substring(0, 50);
                }
            }
        }
        public static UserInfo UserInfo()
        {
            try
            {
                UserInfo aUserInfo = new UserInfo();
                aUserInfo.userLoginID = JsonToken.Instance.GetUserLoginID();
                aUserInfo.UserName = JsonToken.Instance.GetUserLoginID();

                if (string.IsNullOrEmpty(aUserInfo.UserName))
                {
                    aUserInfo.userLoginID = "ServiceCall";
                    aUserInfo.UserName = "ServiceCall";
                }

                return aUserInfo;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static UserInfo SetStaticUserInfo()
        {
            try
            {
                UserInfo aUserInfo = new UserInfo();
                JWTUserData lJWTUserData = new JWTUserData();

                string token = JsonToken.Instance.CurrentUserToken;
                string tr = JsonToken.Instance.GetUserData();
                if(tr!=null)
                {
                    lJWTUserData = JsonUtility.DeserializeObject<JWTUserData>(tr);

                    if (lJWTUserData != null && lJWTUserData.user_serial_id > 0 && !string.IsNullOrWhiteSpace(lJWTUserData.Login_Type))
                    {
                        aUserInfo.userLoginID = string.Concat(lJWTUserData.Login_Type, "_", lJWTUserData.user_serial_id);
                        aUserInfo.UserName = string.Concat(lJWTUserData.Login_Type, "_", lJWTUserData.user_serial_id);
                    }
                    else if (lJWTUserData != null && !string.IsNullOrWhiteSpace(lJWTUserData.user_login_id))
                    {
                        aUserInfo.userLoginID = lJWTUserData.user_login_id;
                        aUserInfo.UserName = lJWTUserData.user_login_id;
                    }
                    else
                    {
                        aUserInfo.userLoginID = MasterConstants.DefaultPortalRegistrationUser;
                        aUserInfo.UserName = MasterConstants.DefaultPortalRegistrationUser;
                    }
                }
                else
                {
                    aUserInfo.userLoginID = MasterConstants.DefaultPortalRegistrationUser;
                    aUserInfo.UserName = MasterConstants.DefaultPortalRegistrationUser;
                }


                return aUserInfo;
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion


        public static int CalculateAge(DateTime dateOfBirth)
        {
            try
            {
                int age = 0;
                age = DateTime.Now.Year - dateOfBirth.Year;
                if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
                    age = age - 1;
                return age;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static bool IsAbove18(DateTime dob)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dob.Year;

            int dependentChildMaximunAge = Convert.ToInt32(AdminWrapper.GetMetadataValueUsingConfigIdAndConfigConstandMetaDataName(PermitApplicationConstants.PermitApplication.permit_category_id, PermitApplicationConstants.PermitApplication.resident_permit_category, PermitApplicationConstants.PermitApplication.DependentchildMaximumAge));

            // Check if the birthday has occurred this year
            if (dob > today.AddYears(-age)) age--;

            if (age >= dependentChildMaximunAge)
            {
                return true;
            }
            return false;
        }

        public static DateTime Applieddateplus3years(DateTime AppliedDate)
        {
            try
            {
                DateTime applieddateplus3years = AppliedDate.AddYears(3);
                return applieddateplus3years;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static bool IsAbove18fromApplieddateplus3years(DateTime AppliedDate, DateTime dob)
        {
            DateTime applieddateplus3years = AppliedDate.AddYears(3);

            int age = applieddateplus3years.Year - dob.Year;

            // Check if the birthday has occurred this year
            if (dob > applieddateplus3years.AddYears(-age)) age--;

            if (age >= 18)
            {
                return true;
            }
            return false;
        }


        public static bool IsValidAge(DateTime? aDob, out int aintConfiguredAge, bool ablnIsNominee = false)
        {
            int lCalculatedAge = 0;
            bool IsValidAge = false;
            string lstrConfiguredAge;
            aintConfiguredAge = 0;
            try
            {
                return IsValidAge;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void CopyFiles(string FiileName, string SourcePath, string DestinationPath, string aDesignationFileName = "")
        {
            try
            {
                string basePath = AdminWrapper.GetAttachmentFolderPath();
                string fileName = FiileName;
                string sourcePath = basePath + @"\" + SourcePath;
                string targetPath = DestinationPath;
                string destFile = string.Empty;

                if (string.IsNullOrEmpty(aDesignationFileName))
                    destFile = Path.Combine(targetPath, fileName);
                else
                    destFile = Path.Combine(targetPath, aDesignationFileName);

                string sourceFile = Path.Combine(sourcePath, fileName);


                if (!Directory.Exists(targetPath))
                {
                    Directory.CreateDirectory(targetPath);
                }

                if (File.Exists(sourceFile))
                {
                    File.Copy(sourceFile, destFile);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static UserInfo SetDefalutPortalRegistrationUserInfo()
        {
            UserInfo lUserInfo = new UserInfo();
            lock (_setUserInfo)
            {
                DBInfo.iDBInfo.iUserInfo = new Galaxy.Common.UserInfo();

                JWTUserData lJWTUserData = new JWTUserData();

                string token = JsonToken.Instance.CurrentUserToken;
                string tr = JsonToken.Instance.GetUserData();
                if(tr!=null)
                {
                    lJWTUserData = JsonUtility.DeserializeObject<JWTUserData>(tr);

                    if (lJWTUserData != null && lJWTUserData.user_serial_id > 0 && !string.IsNullOrWhiteSpace(lJWTUserData.Login_Type))
                    {
                        DBInfo.iDBInfo.iUserInfo.userLoginID = string.Concat(lJWTUserData.Login_Type, "_", lJWTUserData.user_serial_id);
                        DBInfo.iDBInfo.iUserInfo.UserName = string.Concat(lJWTUserData.Login_Type, "_", lJWTUserData.user_serial_id);
                    }
                    else if (lJWTUserData != null && !string.IsNullOrWhiteSpace(lJWTUserData.user_login_id))
                    {
                        DBInfo.iDBInfo.iUserInfo.userLoginID = lJWTUserData.user_login_id;
                        DBInfo.iDBInfo.iUserInfo.UserName = lJWTUserData.user_login_id;
                    }
                    else
                    {
                        DBInfo.iDBInfo.iUserInfo.userLoginID = MasterConstants.DefaultPortalRegistrationUser;
                        DBInfo.iDBInfo.iUserInfo.UserName = MasterConstants.DefaultPortalRegistrationUser;
                    }
                }
                else
                {
                    DBInfo.iDBInfo.iUserInfo.userLoginID = MasterConstants.DefaultPortalRegistrationUser;
                    DBInfo.iDBInfo.iUserInfo.UserName = MasterConstants.DefaultPortalRegistrationUser;
                }


                if (DBInfo.iDBInfo.iUserInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.Unauthenticated, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                }
                else if (DBInfo.iDBInfo.iUserInfo.userLoginID.Length > 50)
                {
                    DBInfo.iDBInfo.iUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID.Substring(0, 50);
                }

                lUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID;
            }
            return lUserInfo;
        }

        public static IRestResponse ExecuteTemplateServiceAsync(this RestRequest request, RestClient _client, out string Err)
        {
            Err = null;
            request.Timeout = 320000;
            var serializersettings = JsonUtility.GetSerializerSettings();
            serializersettings.DateTimeZoneHandling = DateTimeZoneHandling.Unspecified;
            _client.UseNewtonsoftJson(serializersettings);

            IRestResponse response = _client.Execute(request);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return response;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                Err = response.Content;
            }
            else
            {
                var method = Enum.GetName(typeof(Method), request.Method);
                if (string.IsNullOrWhiteSpace(response.Content))
                {
                    Err = response.ErrorException + " " + response.ErrorMessage;
                }
                else
                {
                    Err = response.Content;
                }
            }
            return default;
        }

        public static bool IsEmail(string emailid)
        {
            //try
            //{
            //    string emailPattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
            //    ismail = Regex.IsMatch(emailid, emailPattern);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            return true;
        }
        public static bool IsMobileNumber(string mobilenumber)
        {
            bool isnumber = false;
            try
            {
                string mobilePattern = @"^\d{10}$";
                isnumber = Regex.IsMatch(mobilenumber, mobilePattern);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return isnumber;
        }


        #region PhotoFile Save & Write

        public static entPhotoFile SaveAndWritePhotoFile(long aapplicationid, entPhotoFile aentPhotoFile, long aapplicationphotoid = 0)
        {
            try
            {
                if (aentPhotoFile != null
                   && !string.IsNullOrEmpty(aentPhotoFile.Base64FileContent) &&
                   !string.IsNullOrEmpty(aentPhotoFile.FileName))
                {
                    if (aentPhotoFile.PhotoFileId == 0)
                    {
                        if (string.IsNullOrEmpty(aentPhotoFile.FileName) ||
                  string.IsNullOrEmpty(aentPhotoFile.FileType) || string.IsNullOrEmpty(aentPhotoFile.FileSize))
                        {
                            return aentPhotoFile;
                        }
                    }
                    else if (aentPhotoFile.PhotoFileId > 0)
                    {
                        entPhotoFile loldentPhotoFile = new entPhotoFile();
                        loldentPhotoFile = new srvMasterServiceUtility().OpenPortalPhotoFile(aentPhotoFile.PhotoFileId);
                        aentPhotoFile.PreviousPhotoFileName = loldentPhotoFile.FileName;

                        if (string.IsNullOrEmpty(aentPhotoFile.FileName) ||
                  string.IsNullOrEmpty(aentPhotoFile.FileType) || string.IsNullOrEmpty(aentPhotoFile.FileSize))
                        {
                            if (aentPhotoFile == null)
                                aentPhotoFile = new entPhotoFile();
                            aentPhotoFile = new srvMasterServiceUtility().OpenPortalPhotoFile(aentPhotoFile.PhotoFileId);

                            string istrFileName = aentPhotoFile.FileName;
                            string istrFilePath = aentPhotoFile.RelativePath;
                            string istrExactPath = istrFilePath + @"\" + istrFileName;
                            if (File.Exists(istrExactPath))
                            {
                                File.Delete(istrExactPath);
                            }

                            aentPhotoFile.RelativePath = "";
                            aentPhotoFile.FileName = "";
                            aentPhotoFile.FileSize = "";
                            aentPhotoFile.FileType = "";

                            aentPhotoFile = new srvMasterServiceUtility().SavePortalPhotoFile(aentPhotoFile);
                            return aentPhotoFile;
                        }
                    }


                    if (string.Equals(aentPhotoFile.PreviousPhotoFileName,
                        aentPhotoFile.FileName))
                    {
                        return aentPhotoFile;
                    }


                    string istrFolderName = String.Empty;
                    istrFolderName = "EmployerContactDocument";
                    string basePath = AdminWrapper.GetAttachmentFolderPath();
                    if (!basePath.EndsWith(@"\"))
                    {
                        basePath += "\\" + istrFolderName + "\\";
                    }

                    string FolderPath = String.Empty;
                    if (aapplicationphotoid > 0)
                    {
                        FolderPath = Path.Join(basePath, aapplicationid.ToString(), aapplicationphotoid.ToString());
                    }
                    else
                    {
                        FolderPath = Path.Join(basePath, aapplicationphotoid.ToString());
                    }



                    if (Directory.Exists(FolderPath))
                    {
                        string[] files = Directory.GetFiles(FolderPath);
                        if (files != null && files.Length > 0)
                        {
                            foreach (string file in files)
                            {
                                if (File.Exists(file))
                                {
                                    File.Delete(file);
                                }
                            }
                        }
                    }


                    if (!Directory.Exists(FolderPath))
                    {
                        Directory.CreateDirectory(FolderPath);
                    }


                    int index = aentPhotoFile.FileName.LastIndexOf('.');
                    string fileExtn = aentPhotoFile.FileName.Substring(index, aentPhotoFile.FileName.Length - index);
                    string fileName = aentPhotoFile.FileName.Substring(0, index);
                    fileName = fileName + fileExtn;
                    int count = 1;

                Find:
                    if (File.Exists(FolderPath + "/" + fileName))
                    {

                        fileName = aentPhotoFile.FileName.Substring(0, index);
                        fileName = fileName + "_" + fileExtn;
                        fileName = aentPhotoFile.FileName.Substring(0, index) + "(" + count.ToString() + ")";
                        fileName = fileName + fileExtn;
                        count++;
                        goto Find;
                    }



                    using (FileStream fileStr = new FileStream(FolderPath + "/" + fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        string base64 = aentPhotoFile.Base64FileContent.Split(',')[1];
                        byte[] byteArr = Convert.FromBase64String(base64);
                        fileStr.Write(byteArr, 0, byteArr.Length);
                        aentPhotoFile.FileName = fileName;
                        aentPhotoFile.RelativePath = FolderPath;
                        aentPhotoFile.IsNewFile = MasterConstants.YesConst;
                    }


                    if (aentPhotoFile.PhotoFileId > 0)
                    {
                        entPhotoFile lentPhotoFile = new entPhotoFile();
                        lentPhotoFile.PhotoFileId = aentPhotoFile.PhotoFileId;
                        lentPhotoFile = new srvMasterServiceUtility().OpenPortalPhotoFile(aentPhotoFile.PhotoFileId);
                        aentPhotoFile.UpdateSeq = lentPhotoFile.UpdateSeq;
                    }

                    string itmpFileContent = aentPhotoFile.Base64FileContent;

                    aentPhotoFile = new srvMasterServiceUtility().SavePortalPhotoFile(aentPhotoFile);
                    aentPhotoFile.Base64FileContent = itmpFileContent;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return aentPhotoFile;

        }

        #endregion

        public static string ConcatFullName(string FirstName, string MiddleName, string LastName)
        {
            if (string.IsNullOrEmpty(MiddleName))
            {
                return Convert.ToString(FirstName) + " " + Convert.ToString(LastName);
            }
            if (string.IsNullOrEmpty(LastName))
            {
                return Convert.ToString(FirstName) + " " + Convert.ToString(MiddleName);
            }
            if (string.IsNullOrEmpty(LastName) && string.IsNullOrEmpty(MiddleName))
            {
                return Convert.ToString(FirstName);
            }
            if (!string.IsNullOrEmpty(LastName) && !string.IsNullOrEmpty(MiddleName))
            {
                return Convert.ToString(FirstName) + " " + Convert.ToString(MiddleName) + " " + Convert.ToString(LastName);
            }
            return string.Empty;
        }

        public static UserInfo SetDefalutContentVerseBatchUserInfo()
        {
            UserInfo lUserInfo = new UserInfo();
            lock (_setUserInfo)
            {
                DBInfo.iDBInfo.iUserInfo = new Galaxy.Common.UserInfo();
                DBInfo.iDBInfo.iUserInfo.userLoginID = MasterConstants.DefaultPContentVerseBatchUser;
                DBInfo.iDBInfo.iUserInfo.UserName = MasterConstants.DefaultPContentVerseBatchUser;

                if (DBInfo.iDBInfo.iUserInfo == null)
                {
                    throw new RpcException(new Status(StatusCode.Unauthenticated, AdminWrapper.GetMessageBasedOnMessageNo(1, false)));
                }
                else if (DBInfo.iDBInfo.iUserInfo.userLoginID.Length > 50)
                {
                    DBInfo.iDBInfo.iUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID.Substring(0, 50);
                }

                lUserInfo.userLoginID = DBInfo.iDBInfo.iUserInfo.userLoginID;
            }
            return lUserInfo;
        }


        public static string ConvertToDateBindFormat(string datetimeString, List<string> list)
        {
            if (!string.IsNullOrWhiteSpace(datetimeString))
            {
                string text = string.Empty;
                DateTime dateTime;
                if (ConfigurationManager.AppSettings.Keys.Contains("DateBindFormat"))
                {
                    text = ConfigurationManager.AppSettings["DateBindFormat"];
                }
                if (list.Count == 0)
                {
                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                }
                if (!string.IsNullOrEmpty(text))
                {
                    list.Add(text);
                }

                if (DateTime.TryParseExact(datetimeString, list.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                {
                    return DateTime.ParseExact(Convert.ToString(datetimeString), list.ToArray(), CultureInfo.CurrentCulture).ToString(text);
                }
                else
                {
                    return datetimeString;
                }
            }
            return string.Empty;

        }

        public static bool IsValidateToBeCheck(int ConfigId, string ConfigConstant, string metadataName)
        {
            try
            {
                string IsValidate = AdminWrapper.GetMetadataValueBasedonMetadataName(ConfigId, ConfigConstant, metadataName);
                if (string.Equals(IsValidate, MasterConstants.YesConst))
                {
                    return true;
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

            return false;
        }

        #region Download Employer Registartion Request Search Reults as Excel

        public static void GenerateEmployerRegistrationSearchResultsAsExcel(busEmployerRegistrationSearchScreen abusEmployerRegistrationSearchScreen, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "REGISTRATION_REF_NO", "Application No"},
                      { "ORGANIZATION_NAME", "Organization Name"},
                      { "ORGANIZATION_TYPE_VALUE", "Organization Type"},
                      { "INDUSTRY_TYPE_VALUE", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                      { "COMBINED_NAME", "Primary Contact Name"},
                      { "CONTACT_MAIL_ID", "Contact Mail ID"},
                       { "STATUS_VALUE", "Status" },
                       { "APPROVED_DATE", "Approved Date" }

                  };
                abusEmployerRegistrationSearchScreen.PageSize = 0;
                abusEmployerRegistrationSearchScreen.PageNumber = 0;
                busSearchResultSet<busEmployerRegistrationSearchScreenSet> result = new busSearchResultSet<busEmployerRegistrationSearchScreenSet>();
                result = blBase.SearchResultSetByPage<busEmployerRegistrationSearchScreenSet, busEmployerRegistrationSearchScreen>(abusEmployerRegistrationSearchScreen);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_ORG_INDUSTRY_TYPE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_EMAIL_NUMBER", typeof(string));
                    dataTable.Columns.Add("COMBINED_NAME", typeof(string));

                    // Populate the new "COMBINED_ORG_INDUSTRY_TYPE" column
                    foreach (DataRow row in dataTable.Rows)
                    {
                        //string organizationType = row["ORGANIZATION_TYPE_VALUE"]?.ToString();
                        //string industryType= row["INDUSTRY_TYPE_VALUE"]?.ToString();
                        //row["COMBINED_ORG_INDUSTRY_TYPE"] = $"{organizationType}\n{industryType}";
                        //string email_id = row["EMAIL_ID"]?.ToString();
                        //string contact_number = row["CONTACT_NUMBER"]?.ToString();
                        //row["COMBINED_EMAIL_NUMBER"] = $"{email_id}\n{contact_number}";
                        string contact_first_name = row["CONTACT_FIRST_NAME"]?.ToString();
                        string contact_surname = row["CONTACT_SUR_NAME"]?.ToString();

                        row["COMBINED_NAME"] = $"{contact_first_name} {contact_surname}";


                    }
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Employer Registration Request", "Employer Registration Request Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static DataTable ConvertListObjectToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Defining type of data column gives proper data table 
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        #endregion

        #region Download Agent Registartion Request Search Reults as Excel

        public static void GenerateAgentRegistrationSearchResultsAsExcel(busAgentRegistrationSearchScreen abusAgentRegistrationSearchScreen, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "AGENT_REGISTRATION_REF_NO", "Application No"},
                      { "ORGANIZATION_NAME", "Organization Name"},
                      { "ORGANIZATION_TYPE_VALUE", "Organization Type"},
                      { "INDUSTRY_TYPE_VALUE", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                      { "COMBINED_NAME", "Primary Contact Name"},
                      { "CONTACT_MAIL_ID", "Contact Mail ID"},
                       { "STATUS_VALUE", "Status" },
                       { "APPROVED_DATE", "Approved Date" }

                  };
                abusAgentRegistrationSearchScreen.PageSize = 0;
                abusAgentRegistrationSearchScreen.PageNumber = 0;
                busSearchResultSet<busAgentRegistrationSearchScreenSet> result = new busSearchResultSet<busAgentRegistrationSearchScreenSet>();
                result = blBase.SearchResultSetByPage<busAgentRegistrationSearchScreenSet, busAgentRegistrationSearchScreen>(abusAgentRegistrationSearchScreen);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //  dataTable.Columns.Add("COMBINED_ORG_INDUSTRY_TYPE", typeof(string));
                    //  dataTable.Columns.Add("COMBINED_EMAIL_NUMBER", typeof(string));
                    dataTable.Columns.Add("COMBINED_NAME", typeof(string));

                    // Populate the new "COMBINED_ORG_INDUSTRY_TYPE" column
                    foreach (DataRow row in dataTable.Rows)
                    {
                        //string organizationType = row["ORGANIZATION_TYPE_VALUE"]?.ToString();
                        //string industryType = row["INDUSTRY_TYPE_VALUE"]?.ToString();
                        //row["COMBINED_ORG_INDUSTRY_TYPE"] = $"{organizationType}\n{industryType}";
                        //string email_id = row["EMAIL_ID"]?.ToString();
                        //string contact_number = row["CONTACT_NUMBER"]?.ToString();
                        //row["COMBINED_EMAIL_NUMBER"] = $"{email_id}\n{contact_number}";
                        string contact_first_name = row["CONTACT_FIRST_NAME"]?.ToString();
                        string contact_surname = row["CONTACT_SUR_NAME"]?.ToString();

                        row["COMBINED_NAME"] = $"{contact_first_name} {contact_surname}";


                    }
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Agent Registration Request", "Agent Registration Request Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download Work Permit Request Search Reults as Excel

        public static void GenerateWorkPrmitSearchResultsAsExcel(busPermitApplicationSearch abusPermitApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "PERMIT_NUMBER", "Reference Number"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "PERMIT_TYPE_DESCRIPTION", "Permit Type"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Application Type"},
                      { "PAYMENT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "START_DATE", "Start Date"},
                      { "END_DATE", "End Date"},
                      { "PAYMENT_AMOUNT", "Payment Amount (FJD)"},
                      { "PAYMENT_STATUS_DESCRIPTION", "Payment Status"},
                       { "STATUS_DESCRIPTION", "Status "},
                       { "TOTAL_TAT_IN_DAYS", "TAT" },
                       { "RECEIPT_DATE", "Receipt Date" },
                       { "ASSIGNED_TO_FULL_NAME", "Assigned Officer" },
                       { "ASSIGNED_DATE", "Assigned Date" }


                  };
                abusPermitApplicationSearch.PageSize = 0;
                abusPermitApplicationSearch.PageNumber = 0;
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(abusPermitApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();                      
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string Start_date = row["START_DATE"]?.ToString();
                    //    string End_date = row["END_DATE"]?.ToString();
                    //    row["COMBINED_STADATE_ENDADTE"] = $"{Start_date} \n{End_date}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Work Permit", " Work Permit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download  Permit Application Request Search Reults as Excel

        public static void GenerateWorkPrmitApplicationSearchResultsAsExcel(busPermitApplicationSearch abusPermitApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                    { "PERMIT_APPLICATION_NO", "Application No"},
                      { "PERMIT_NUMBER", "Reference Number"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "PERMIT_TYPE_DESCRIPTION", "Permit Type"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Application Type"},
                      { "PAYMENT_RECEIPT_DATE", "Receipt Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount (FJD)"},
                      { "PAYMENT_STATUS_DESCRIPTION", "Payment Status"},
                       { "STATUS_DESCRIPTION", "Status "},
                       { "TOTAL_TAT_IN_DAYS", "TAT" },
                       { "RECEIPT_DATE", "Receipt Date" },
                       { "ASSIGNED_TO_FULL_NAME", "Assigned Officer" },
                       { "ASSIGNED_DATE", "Assigned Date" }


                  };
                abusPermitApplicationSearch.PageSize = 0;
                abusPermitApplicationSearch.PageNumber = 0;
                busSearchResultSet<busPermitApplicationSearchSet> result = new busSearchResultSet<busPermitApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busPermitApplicationSearchSet, busPermitApplicationSearch>(abusPermitApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";                      
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Work Permit Application", " Work Permit Application Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download Investor Permit Application Request Search Reults as Excel

        public static void GenerateInvestorWorkPrmitApplicationSearchResultsAsExcel(busInvestorPermitApplicationSearch abusInvestorPermitApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                {
                    { "PERMIT_APPLICATION_NO", "Application No"},
                    { "PERMIT_NUMBER", "Reference Number"},
                    { "APPLICANT_NAME", "Applicant Name"},
                    { "PASSPORT_NUMBER", "Passport No"},
                    { "PERMIT_TYPE_DESCRIPTION", "Permit Type"},
                    { "APPLICATION_TYPE_DESCRIPTION", "Application Type"},
                    { "PAYMENT_RECEIPT_DATE", "Receipt Date"},
                    { "PAYMENT_RECEIPT_NO", "Receipt No"},
                    { "PAYMENT_AMOUNT", "Payment Amount (FJD)"},
                    { "PAYMENT_STATUS_DESCRIPTION", "Payment Status"},
                    { "STATUS_DESCRIPTION", "Status" },
                    { "TOTAL_TAT_IN_DAYS", "TAT" },
                    { "RECEIPT_DATE", "Receipt Date" },
                    { "ASSIGNED_TO_FULL_NAME", "Assigned Officer" },
                    { "ASSIGNED_DATE", "Assigned Date" }
                };

                abusInvestorPermitApplicationSearch.PageSize = 0;
                abusInvestorPermitApplicationSearch.PageNumber = 0;
                busSearchResultSet<busInvestorPermitApplicationSearchSet> result = new busSearchResultSet<busInvestorPermitApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busInvestorPermitApplicationSearchSet, busInvestorPermitApplicationSearch>(abusInvestorPermitApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));                 
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Investor Work Permit Application", "Investor Work Permit Application Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download View Employer Request Search Reults as Excel

        public static void GenerateViewEmployerSearchResultsAsExcel(busEmployerSearch abusEmployerSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "EMPLOYER_NO", "Employer Ref No"},
                      { "ORGANIZATION_NAME", "Organization Name "},
                      { "ORGANIZATION_TYPE_DESCRIPTION", "Organization Type"},
                      { "INDUSTRY_TYPE_DESCRIPTION", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                       { "APPLIED_APPLICATION_COUNT", "Applied Application count" }


                  };
                abusEmployerSearch.PageSize = 0;
                abusEmployerSearch.PageNumber = 0;
                busSearchResultSet<busEmployerSearchSet> result = new busSearchResultSet<busEmployerSearchSet>();
                result = blBase.SearchResultSetByPage<busEmployerSearchSet, busEmployerSearch>(abusEmployerSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    // dataTable.Columns.Add("COMBINED_ORGTYP_INDTYP", typeof(string));



                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string organizationtype = row["ORGANIZATION_TYPE_DESCRIPTION"]?.ToString();
                    //    string industryType = row["INDUSTRY_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_ORGTYP_INDTYP"] = $"{organizationtype}\n{industryType}";                      

                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(" View Employer  ", " View Employer Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download View Agent Search Reults as Excel

        public static void GenerateViewAgentSearchResultsAsExcel(busAgentSearch abusAgentSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "AGENT_NO", "Agent Ref No"},
                      { "ORGANIZATION_NAME", "Organization Name "},
                      { "ORGANIZATION_TYPE_DESCRIPTION", "Organization Type"},
                      { "INDUSTRY_TYPE_DESCRIPTION", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                       { "APPLIED_APPLICATION_COUNT", "Applied Application count" }


                  };
                abusAgentSearch.PageSize = 0;
                abusAgentSearch.PageNumber = 0;
                busSearchResultSet<busAgentSearchSet> result = new busSearchResultSet<busAgentSearchSet>();
                result = blBase.SearchResultSetByPage<busAgentSearchSet, busAgentSearch>(abusAgentSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //  dataTable.Columns.Add("COMBINED_ORGTYP_INDTYP", typeof(string));



                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string organizationtype = row["ORGANIZATION_TYPE_DESCRIPTION"]?.ToString();
                    //    string industryType = row["INDUSTRY_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_ORGTYP_INDTYP"] = $"{organizationtype}\n{industryType}";

                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(" View Agent  ", " View Agent Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download View Agent Search Reults as Excel

        public static void GenerateViewIndividualSearchResultsAsExcel(busIndividualUserSearch abusIndividualUserSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "INDIVIDUAL_USER_NAME", "Individual User Name"},
                      { "DATE_OF_BIRTH", "Date of Birth"},
                      { "NATIONALITY_DESCRIPTION", "Nationality"},
                      { "GENDER_DESCRIPTION", "Gender"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                       { "APPLIED_APPLICATION_COUNT", "Applied Application count" }


                  };
                abusIndividualUserSearch.PageSize = 0;
                abusIndividualUserSearch.PageNumber = 0;
                busSearchResultSet<busIndividualUserSearchSet> result = new busSearchResultSet<busIndividualUserSearchSet>();
                result = blBase.SearchResultSetByPage<busIndividualUserSearchSet, busIndividualUserSearch>(abusIndividualUserSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //  dataTable.Columns.Add("COMBINED_ORGTYP_INDTYP", typeof(string));



                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string organizationtype = row["ORGANIZATION_TYPE_DESCRIPTION"]?.ToString();
                    //    string industryType = row["INDUSTRY_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_ORGTYP_INDTYP"] = $"{organizationtype}\n{industryType}";

                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("View Individual", "View Individual Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        public static string GetConfigMetadatavaluebyConfigidandConstantandMetaname(string applying_period)
        {
            string ConfigMetaData = string.Empty;
            try
            {
                DataSet dt = dlBase.SelectSP("DBO.APP_FN_GETCONFIGMETADATAVALUEBYCONFIGIDANDCONSTANTANDMETANAME", new string[] { "@configId", "@configConstant", "@metaDataName" },
                                new object[] { PermitApplicationConstants.PermitApplication.Applying_for_period_id, applying_period, "IBMSPermitIntegration" });
                if (dt != null && dt.Tables[0].Rows.Count > 0)
                {
                    ConfigMetaData = dt.Tables[0].Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog($"{ex.Message}");
                return string.Empty;
            }
            return string.Empty;
        }

        #region Download Work Permit Request Search Reults as Excel

        public static void GeneratePrmitApplicationSearchResultsAsExcel(busPermitApplicationSearchScreen abusPermitApplicationSearchScreen, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Reference No"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "IBMS_PERMIT_REF_NO", "Permit Number"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "PERMIT_TYPE_DESCRIPTION", "Permit Type"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Application Type"},
                      { "PAYMENT_RECEIPT_DATE", "Receipt Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "START_DATE", "Start Date"},
                      { "END_DATE", "End Date"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS_DESCRIPTION", "Payment Status"},
                       { "STATUS_DESCRIPTION", "Status "},
                       { "TOTAL_TAT_IN_DAYS", "TAT" } ,
                       { "RECEIPT_DATE", "Receipt Date" },
                       { "ASSIGNED_TO_FULL_NAME", "Assigned Officer" },
                       { "ASSIGNED_DATE", "Assigned Date" }


    };
                abusPermitApplicationSearchScreen.PageSize = 0;
                abusPermitApplicationSearchScreen.PageNumber = 0;
                busSearchResultSet<busPermitApplicationSearchScreenSet> result = new busSearchResultSet<busPermitApplicationSearchScreenSet>();
                result = blBase.SearchResultSetByPage<busPermitApplicationSearchScreenSet, busPermitApplicationSearchScreen>(abusPermitApplicationSearchScreen);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();                      
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string Start_date = row["START_DATE"]?.ToString();
                    //    string End_date = row["END_DATE"]?.ToString();
                    //    row["COMBINED_STADATE_ENDADTE"] = $"{Start_date} \n{End_date}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(" Permit Application ", " Permit Application Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GeneratePrmitSearchResultAsExcel(busPermitSearch abusPermitSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                {
                    { "PERMIT_NO", "Permit No"},
                    { "PERMIT_REF_NO", "Permit Ref No"},
                    { "PERMIT_APPLICATION_NO", "Application No"},
                    { "APPLICANT_NAME", "Applicant Name"},
                    { "PASSPORT_NO", "Passport No"},
                    { "PERMIT_TYPE", "Permit Type"},
                    { "APPLICATION_TYPE", "Application Type"},
                    { "START_DATE", "Start Date"},
                    { "END_DATE", "End No"},
                    { "PAYMENT_DATE", "Payment Date"},
                    { "RECEIPT_NO", "Receipt No"},
                    { "PERMIT_STATUS", "Permit Status"},
                    { "PERMIT_APPLICATION_STATUS", "Application Status "}
                };
                abusPermitSearch.PageSize = 0;
                abusPermitSearch.PageNumber = 0;
                busSearchResultSet<busPermitSearchResultSet> result = new busSearchResultSet<busPermitSearchResultSet>();
                result = blBase.SearchResultSetByPage<busPermitSearchResultSet, busPermitSearch>(abusPermitSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();                      
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string Start_date = row["START_DATE"]?.ToString();
                    //    string End_date = row["END_DATE"]?.ToString();
                    //    row["COMBINED_STADATE_ENDADTE"] = $"{Start_date} \n{End_date}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Permit ", "Permit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GenerateExemptionSearchResultAsExcel(busExemptionSearch abusExemptionSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                {
                    { "PERMIT_NO", "Permit No"},
                    { "PERMIT_REF_NO", "Permit Ref No"},
                    { "PERMIT_APPLICATION_NO", "Application No"},
                    { "APPLICANT_NAME", "Applicant Name"},
                    { "PASSPORT_NO", "Passport No"},
                    { "PERMIT_TYPE", "Permit Type"},
                    { "APPLICATION_TYPE", "Application Type"},
                    { "START_DATE", "Start Date"},
                    { "END_DATE", "End No"},
                    { "PAYMENT_DATE", "Payment Date"},
                    { "RECEIPT_NO", "Receipt No"},
                    { "PERMIT_STATUS", "Permit Status"},
                    { "PERMIT_APPLICATION_STATUS", "Application Status "}
                };
                abusExemptionSearch.PageSize = 0;
                abusExemptionSearch.PageNumber = 0;
                busSearchResultSet<busExemptionSearchResultSet> result = new busSearchResultSet<busExemptionSearchResultSet>();
                result = blBase.SearchResultSetByPage<busExemptionSearchResultSet, busExemptionSearch>(abusExemptionSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();                      
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string Start_date = row["START_DATE"]?.ToString();
                    //    string End_date = row["END_DATE"]?.ToString();
                    //    row["COMBINED_STADATE_ENDADTE"] = $"{Start_date} \n{End_date}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Permit ", "Permit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GenerateVisitorsVisaSearchResultAsExcel(busVisaSearch abusVisaSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                {
                    { "PERMIT_NO", "Permit No"},
                    //{ "PERMIT_REF_NO", "Permit Ref No"},
                    { "PERMIT_APPLICATION_NO", "Application No"},
                    { "APPLICANT_NAME", "Applicant Name"},
                    { "PASSPORT_NO", "Passport No"},
                    { "PERMIT_TYPE", "Permit Type"},
                    { "APPLICATION_TYPE", "Application Type"},
                    { "START_DATE", "Start Date"},
                    { "END_DATE", "End No"},
                    { "PAYMENT_DATE", "Payment Date"},
                    { "RECEIPT_NO", "Receipt No"},
                    { "PERMIT_STATUS", "Permit Status"},
                    { "PERMIT_APPLICATION_STATUS", "Application Status "}
                };
                abusVisaSearch.PageSize = 0;
                abusVisaSearch.PageNumber = 0;
                busSearchResultSet<busVisaSearchResultSet> result = new busSearchResultSet<busVisaSearchResultSet>();
                result = blBase.SearchResultSetByPage<busVisaSearchResultSet, busVisaSearch>(abusVisaSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_APPNO_PERNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_APPNAME_PASSNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PERTYP_APPTYP", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYDATE_RECNO", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STADATE_ENDADTE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_PAYAMT_PAYSTS", typeof(string));
                    //dataTable.Columns.Add("COMBINED_STATUS_TAT", typeof(string));


                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string ApplicationNo = row["PERMIT_APPLICATION_NO"]?.ToString();
                    //    string PermitNumber = row["PERMIT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNO_PERNO"] = $"{ApplicationNo}\n{PermitNumber}";
                    //    string ApplicantName = row["APPLICANT_NAME"]?.ToString();
                    //    string PassportNumber = row["PASSPORT_NUMBER"]?.ToString();
                    //    row["COMBINED_APPNAME_PASSNO"] = $"{ApplicantName}\n{PassportNumber}";
                    //    string PermitType = row["PERMIT_TYPE_DESCRIPTION"]?.ToString();
                    //    string ApplicationType = row["APPLICATION_TYPE_DESCRIPTION"]?.ToString();                      
                    //    row["COMBINED_PERTYP_APPTYP"] = $"{PermitType}\n{ApplicationType}";
                    //    string PaymentDate = row["PAYMENT_DATE"].ToString();
                    //    string ReceiptNO = row["PAYMENT_RECEIPT_NO"]?.ToString();
                    //    row["COMBINED_PAYDATE_RECNO"] = $"{PaymentDate}\n{ReceiptNO}";
                    //    string Start_date = row["START_DATE"]?.ToString();
                    //    string End_date = row["END_DATE"]?.ToString();
                    //    row["COMBINED_STADATE_ENDADTE"] = $"{Start_date} \n{End_date}";
                    //    string transcation_amount = row["PAYMENT_AMOUNT"]?.ToString();
                    //    string payment_status = row["PAYMENT_STATUS_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_PAYAMT_PAYSTS"] = $"{transcation_amount}\n{payment_status}";
                    //    string Status_Description = row["STATUS_DESCRIPTION"]?.ToString();
                    //    string tat = row["TOTAL_TAT_IN_DAYS"]?.ToString();
                    //    row["COMBINED_STATUS_TAT"] = $"{Status_Description}\n{tat}";


                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Visa ", "Visa Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        public static long GetCountforUnreadMessages()
        {
            long ilngUnreadMessagesCount = 0;
            try
            {
                List<busAdminMessages> lstbusAdminMessage = new List<busAdminMessages>();

                lstbusAdminMessage = dlBase.Select<busAdminMessages>(new string[] { "MESSAGE_STATUS_VALUE", "MESSAGE_TYPE_VALUE", "DELIVERY_STATUS_VALUE" },
                    new string[] { "=", "=", "=" }, new object[] { MessageConstant.Message.Message_Status_UnRead, MessageConstant.Message.Message_Type_Receive, MessageConstant.Message.Delivery_Status_Received });

                if (lstbusAdminMessage != null && lstbusAdminMessage.Count > 0)
                    ilngUnreadMessagesCount = lstbusAdminMessage.Count;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return ilngUnreadMessagesCount;
        }
        public static string setFromDate(string astrFromDate)
        {
            string date = "";
            if (!string.IsNullOrEmpty(astrFromDate))
            {
                DateTime fDateTime = Convert.ToDateTime(astrFromDate);
                return fDateTime.ToString();
            }

            return date;
        }
        public static string SetToDate(string astrToDate)
        {
            string date = "";
            if (!string.IsNullOrEmpty(astrToDate))
            {
                DateTime tDateTime = Convert.ToDateTime(astrToDate).AddDays(1).AddMilliseconds(-1);
                return tDateTime.ToString();
            }

            return date;
        }


        public static DateTime? setFromDate(DateTime? astrFromDate)
        {
            if (astrFromDate != null)
            {
                DateTime fDateTime = Convert.ToDateTime(astrFromDate);
                return fDateTime;
            }

            return null;
        }

        public static DateTime? SetToDate(DateTime? astrToDate)
        {
            if (astrToDate != null)
            {
                DateTime tDateTime = Convert.ToDateTime(astrToDate).AddDays(1).AddMilliseconds(-1);
                return tDateTime;
            }

            return null;
        }

        #region Download Visitor Visa Request Search Reults as Excel

        public static void GenerateVisitorVisaApplicationSearchResultsAsExcel(busVisitorsVisaApplicationSearch abusVisitorsVisaApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Visa NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "PERMIT_TYPE_DESCRIPTION", "Visa Type"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Entry Type"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS_DESCRIPTION", "Payment Status"},
                       { "STATUS_DESCRIPTION", " Application Status "},
                       { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusVisitorsVisaApplicationSearch.PageSize = 0;
                abusVisitorsVisaApplicationSearch.PageNumber = 0;
                busSearchResultSet<busVisitorsVisaApplicationSearchSet> result = new busSearchResultSet<busVisitorsVisaApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busVisitorsVisaApplicationSearchSet, busVisitorsVisaApplicationSearch>(abusVisitorsVisaApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Visitor Visa", " Visitor Visa Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Download Study Pemrit Request Search Reults as Excel

        public static void GenerateStudyPermitApplicationSearchResultsAsExcel(busStudyPermitApplicationSearch abusStudyPermitApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Permit NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusStudyPermitApplicationSearch.PageSize = 0;
                abusStudyPermitApplicationSearch.PageNumber = 0;
                busSearchResultSet<busStudyPermitApplicationSearchSet> result = new busSearchResultSet<busStudyPermitApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busStudyPermitApplicationSearchSet, busStudyPermitApplicationSearch>(abusStudyPermitApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Study Permit", "Study Peermit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Message

        public static void AddErrorMsg(this busBase abusBase, string msg, params string[] formatValues)
        {
            if (abusBase.errorMsgList == null)
                abusBase.errorMsgList = new List<uMessage>();

            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = msg;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, formatValues);
                luMessage.errorMsgType = messageType.Error;
                abusBase.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        public static void AddInfoMsg(this busBase abusBase, string msg, params string[] formatValues)
        {
            if (abusBase.infoMessge == null)
                abusBase.infoMessge = new uMessage();

            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = msg;
                luMessage.errorMsg = string.Format(luMessage.errorMsg, formatValues);
                luMessage.errorMsgType = messageType.Error;
                abusBase.infoMessge = (luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public static string SetQualifiedEmployerColorcode(string sourceRefNo)
        {
            string colorcode = string.Empty;
            string is_qualified = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(sourceRefNo))
                {
                    DataSet lldtset = dlBase.SelectSP("APP_SP_CHECK_IF_QUALIFIED_EMPLOYER_OR_NOT_FOR_COLORCODE", new string[] { "@applicationno" },
                    new object[] { sourceRefNo });

                    if (lldtset != null && lldtset.Tables.Count > 0 && lldtset.Tables[0].Rows.Count > 0 && lldtset.Tables[0].Rows[0][0] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(lldtset.Tables[0].Rows[0][0].ToString()))
                    {
                        is_qualified = lldtset.Tables[0].Rows[0][0].ToString();
                    }
                    if (is_qualified == MasterConstants.YesConst)
                    {
                        colorcode = "Blue";
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return colorcode;
        }

        public static void SetWorkflowstepInfo(ref busWorkflowSearchSetForApplication searchResult)
        {
            try
            {
                entWorkflowSearchResult lentWorkflowSearchResult = new entWorkflowSearchResult();
                busWorkflowSearchResultSet lbusWorkflowSearchResultSet = new busWorkflowSearchResultSet();
                lbusWorkflowSearchResultSet.workflow_element_step_id = searchResult.workflow_element_step_id;
                busWorkflowElementStep lbusWorkflowElementStep = new busWorkflowElementStep();
                lbusWorkflowSearchResultSet = new blWorkflowElementStep(lbusWorkflowElementStep).GetWorkflowStepTATInformationForSearch(lbusWorkflowSearchResultSet);

                if (lbusWorkflowSearchResultSet != null)
                {
                    searchResult.total_tat_in_words = lbusWorkflowSearchResultSet.total_tat_in_words;
                    searchResult.completed_tat_in_words = lbusWorkflowSearchResultSet.completed_tat_in_words;
                    searchResult.remaining_tat_in_words = lbusWorkflowSearchResultSet.remaining_tat_in_words;
                    searchResult.total_tat_in_minutes = lbusWorkflowSearchResultSet.total_tat_in_minutes;
                    searchResult.completed_tat_in_minutes = lbusWorkflowSearchResultSet.completed_tat_in_minutes;
                    searchResult.remaining_tat_in_minutes = lbusWorkflowSearchResultSet.remaining_tat_in_minutes;
                    searchResult.expectedCompletionDateTime = lbusWorkflowSearchResultSet.expectedCompletionDateTime;
                    searchResult.tat_completed_percentage = lbusWorkflowSearchResultSet.tat_completed_percentage;
                    searchResult.escalation_level = lbusWorkflowSearchResultSet.escalation_level;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion



        public static void GenerateResidentPermitApplicationSearchResultsAsExcel(busResidentPermitApplicationSearch abusResidentPermitApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Permit NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusResidentPermitApplicationSearch.PageSize = 0;
                abusResidentPermitApplicationSearch.PageNumber = 0;
                busSearchResultSet<busResidentPermitApplicationSearchSet> result = new busSearchResultSet<busResidentPermitApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busResidentPermitApplicationSearchSet, busResidentPermitApplicationSearch>(abusResidentPermitApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Resident Permit", "Resident Peermit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }



        public static List<cdoUser> GetListOfUserQueryByGroup(string groupNames)
        {
            if (string.IsNullOrWhiteSpace(groupNames))
                return null;

            try
            {
                string text = GetQueryForListOfUserByGroup(groupNames);

                return dlBase.Select<cdoUser>(text, new string[] { }, new object[] { }).ToList();
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return null;
        }
        internal static string GetQueryForListOfUserByGroup(string groupNames)
        {
            if (string.IsNullOrEmpty(groupNames))
                return string.Empty;

            string groupName = GetInConditionValue(groupNames);

            return @"SELECT * FROM ITG_USER iu WITH(NOLOCK) 
                    inner join ITG_USER_GROUP IUG WITH(NOLOCK) on iu.USER_SERIAL_ID = IUG.USER_SERIAL_ID
                    inner JOIN ITG_GROUP IG WITH(NOLOCK) ON IUG.GROUP_ID = IG.GROUP_ID 
                    WHERE IG.GROUP_NAME IN (" + groupName + ") AND IUG.STATUS_VALUE ='ACTIV' AND IG.STATUS_VALUE = 'ACTIV' ";
        }
        private static string GetInConditionValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            string[] valArray = value.Split(',');

            if (valArray.Count() == 0)
                return string.Empty;

            if (valArray.Count() == 1)
            {
                string newValue = value;
                newValue = "'" + newValue + "'";
                return newValue;
            }

            string inValue = string.Empty;

            foreach (var obj in valArray)
            {
                if (inValue == string.Empty)
                {
                    inValue = "'" + obj + "'";
                }
                else
                {
                    inValue = inValue + "," + "'" + obj + "'";
                }
            }

            return inValue;
        }


        #region Config

        public static List<T> GetConfigValuesById<T>(long configId = 0)
        {
            if (configId <= 0)
                return null;

            return dlBase.Select<T>(new string[] { "CONFIG_ID" }, new string[] { "=" },
                new object[] { configId }).ToList();
        }
        public static cdoConfigValue GetConfigValueByIdAndConfigConstant(int configId = 0, string configConstant = "")
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return null;

            return dlBase.Select<cdoConfigValue>(new string[] { "CONFIG_ID", "CONFIG_CONSTANT" }, new string[] { "=", "=" },
                new object[] { configId, configConstant }).FirstOrDefault();
        }
        public static string GetConfigValueDescription(int configId = 0, string configConstant = "")
        {
            if (configId == 0 || string.IsNullOrWhiteSpace(configConstant))
                return string.Empty;

            return (GetConfigValueByIdAndConfigConstant(configId, configConstant)).config_const_description ?? string.Empty;
        }
        public static string GetConfigValueDescription(string configConstant, List<cdoConfigValue> ilstcdoConfigValue)
        {
            if (string.IsNullOrWhiteSpace(configConstant))
                return string.Empty;

            if (ilstcdoConfigValue != null && ilstcdoConfigValue.Count > 0)
            {
                cdoConfigValue lcdoConfigValue = ilstcdoConfigValue.Where(cvd => cvd.config_constant == configConstant).FirstOrDefault();
                if (lcdoConfigValue != null && !string.IsNullOrEmpty(lcdoConfigValue.config_const_description))
                {
                    return lcdoConfigValue.config_const_description;
                }
            }
            return string.Empty;
        }
        public static long GetConfigValueSerialIdByIdAndConstant(int configId, string configConstant)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return 0;

            cdoConfigValue lcdoConfigValue = GetConfigValueByIdAndConfigConstant(configId, configConstant);

            if (lcdoConfigValue != null)
                return lcdoConfigValue.config_value_serial_id;
            else
                return 0;
        }

        public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigValueSerialId(long configValueSerialId = 0)
        {
            if (configValueSerialId <= 0)
                return null;
            return dlBase.Select<cdoConfigMetaData>(new string[] { "CONFIG_VALUE_SERIAL_ID" }, new string[] { "=" },
                new object[] { configValueSerialId }).ToList();
        }
        public static List<cdoConfigMetaData> GetConfigMetaDatasByConfigIdAndConstant(int configId, string configConstant)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant))
                return null;

            long configValueSerialId = GetConfigValueSerialIdByIdAndConstant(configId, configConstant);
            if (configValueSerialId > 0)
            {
                return GetConfigMetaDatasByConfigValueSerialId(configValueSerialId);
            }

            return null;
        }
        public static string GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(int configId, string configConstant, string metaDataName)
        {
            if (configId <= 0 || string.IsNullOrWhiteSpace(configConstant) || string.IsNullOrWhiteSpace(metaDataName))
                return string.Empty;

            List<cdoConfigMetaData> lstcdoConfigMetaData = GetConfigMetaDatasByConfigIdAndConstant(configId, configConstant);
            if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
            {
                cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
                if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
                {
                    return lcdoConfigMetaData.meta_data_value;
                }
            }
            return string.Empty;
        }

        public static string GetMetadataValueBasedOnMetadataName(string metaDataName, List<cdoConfigMetaData> lstcdoConfigMetaData)
        {
            if (string.IsNullOrWhiteSpace(metaDataName))
                return string.Empty;

            if (lstcdoConfigMetaData != null && lstcdoConfigMetaData.Count > 0)
            {
                cdoConfigMetaData lcdoConfigMetaData = lstcdoConfigMetaData.Where(cvd => cvd.meta_data_name == metaDataName).FirstOrDefault();
                if (lcdoConfigMetaData != null && !string.IsNullOrEmpty(lcdoConfigMetaData.meta_data_value))
                {
                    return lcdoConfigMetaData.meta_data_value;
                }
            }
            return string.Empty;
        }

        public static void GenerateViewEmbassySearchResultsAsExcel(busEmbassySearch abusEmbassySearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "EMBASSY_NO", "Embassy Ref No"},
                      { "ORGANIZATION_NAME", "Organization Name "},
                      { "ORGANIZATION_TYPE_DESCRIPTION", "Organization Type"},
                      { "INDUSTRY_TYPE_DESCRIPTION", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                       { "APPLIED_APPLICATION_COUNT", "Applied Application count" }


                  };
                abusEmbassySearch.PageSize = 0;
                abusEmbassySearch.PageNumber = 0;
                busSearchResultSet<busEmbassySearchSet> result = new busSearchResultSet<busEmbassySearchSet>();
                result = blBase.SearchResultSetByPage<busEmbassySearchSet, busEmbassySearch>(abusEmbassySearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    // dataTable.Columns.Add("COMBINED_ORGTYP_INDTYP", typeof(string));



                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string organizationtype = row["ORGANIZATION_TYPE_DESCRIPTION"]?.ToString();
                    //    string industryType = row["INDUSTRY_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_ORGTYP_INDTYP"] = $"{organizationtype}\n{industryType}";                      

                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(" View Embassy  ", " View Embassy Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GenerateEmbassyRegistrationSearchResultsAsExcel(busEmbassyRegistrationSearchScreen abusEmbassyRegistrationSearchscreen, out string aFileName, out byte[] lbyte)
        {
            try
            {
                aFileName = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "REGISTRATION_REF_NO", "Application No"},
                      { "ORGANIZATION_NAME", "Organization Name"},
                      { "ORGANIZATION_TYPE_VALUE", "Organization Type"},
                      { "INDUSTRY_TYPE_VALUE", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                      { "COMBINED_NAME", "Primary Contact Name"},
                      { "CONTACT_MAIL_ID", "Contact Mail ID"},
                       { "STATUS_VALUE", "Status" },
                       { "APPROVED_DATE", "Approved Date" }

                  };
                abusEmbassyRegistrationSearchscreen.PageSize = 0;
                abusEmbassyRegistrationSearchscreen.PageNumber = 0;
                busSearchResultSet<busEmbassyRegistrationSearchScreenSet> result = new busSearchResultSet<busEmbassyRegistrationSearchScreenSet>();
                result = blBase.SearchResultSetByPage<busEmbassyRegistrationSearchScreenSet, busEmbassyRegistrationSearchScreen>(abusEmbassyRegistrationSearchscreen);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_ORG_INDUSTRY_TYPE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_EMAIL_NUMBER", typeof(string));
                    dataTable.Columns.Add("COMBINED_NAME", typeof(string));

                    // Populate the new "COMBINED_ORG_INDUSTRY_TYPE" column
                    foreach (DataRow row in dataTable.Rows)
                    {
                        //string organizationType = row["ORGANIZATION_TYPE_VALUE"]?.ToString();
                        //string industryType= row["INDUSTRY_TYPE_VALUE"]?.ToString();
                        //row["COMBINED_ORG_INDUSTRY_TYPE"] = $"{organizationType}\n{industryType}";
                        //string email_id = row["EMAIL_ID"]?.ToString();
                        //string contact_number = row["CONTACT_NUMBER"]?.ToString();
                        //row["COMBINED_EMAIL_NUMBER"] = $"{email_id}\n{contact_number}";
                        string contact_first_name = row["CONTACT_FIRST_NAME"]?.ToString();
                        string contact_surname = row["CONTACT_SUR_NAME"]?.ToString();

                        row["COMBINED_NAME"] = $"{contact_first_name} {contact_surname}";


                    }
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Embassy Registration Request", "Embassy Registration Request Search Results", lstColumnNames, dataTable, out aFileName, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GenerateViewInstitutionSearchResultsAsExcel(busInstitutionSearch abusInstitutionSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "INSTITUTION_NO", "Institution Ref No"},
                      { "ORGANIZATION_NAME", "Organization Name "},
                      { "ORGANIZATION_TYPE_DESCRIPTION", "Organization Type"},
                      { "INDUSTRY_TYPE_DESCRIPTION", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                       { "APPLIED_APPLICATION_COUNT", "Applied Application count" }


                  };
                abusInstitutionSearch.PageSize = 0;
                abusInstitutionSearch.PageNumber = 0;
                busSearchResultSet<busInstitutionSearchSet> result = new busSearchResultSet<busInstitutionSearchSet>();
                result = blBase.SearchResultSetByPage<busInstitutionSearchSet, busInstitutionSearch>(abusInstitutionSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    // dataTable.Columns.Add("COMBINED_ORGTYP_INDTYP", typeof(string));



                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    string organizationtype = row["ORGANIZATION_TYPE_DESCRIPTION"]?.ToString();
                    //    string industryType = row["INDUSTRY_TYPE_DESCRIPTION"]?.ToString();
                    //    row["COMBINED_ORGTYP_INDTYP"] = $"{organizationtype}\n{industryType}";                      

                    //}
                    FileWrapper.Excel.GenerateExcelFileForSearchResults(" View Institution  ", " View Institution Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GenerateInstitutionRegistrationSearchResultsAsExcel(busInstitutionRegistrationSearchScreen abusInstitutionRegistrationSearchscreen, out string aFileName, out byte[] lbyte)
        {
            try
            {
                aFileName = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "REGISTRATION_REF_NO", "Application No"},
                      { "ORGANIZATION_NAME", "Organization Name"},
                      { "ORGANIZATION_TYPE_VALUE", "Organization Type"},
                      { "INDUSTRY_TYPE_VALUE", "Industry Type"},
                      { "EMAIL_ID", "Email ID"},
                      { "CONTACT_NUMBER", "Contact No"},
                      { "COMBINED_NAME", "Primary Contact Name"},
                      { "CONTACT_MAIL_ID", "Contact Mail ID"},
                       { "STATUS_VALUE", "Status" },
                       { "APPROVED_DATE", "Approved Date" }

                  };
                abusInstitutionRegistrationSearchscreen.PageSize = 0;
                abusInstitutionRegistrationSearchscreen.PageNumber = 0;
                busSearchResultSet<busInstitutionRegistrationSearchScreenSet> result = new busSearchResultSet<busInstitutionRegistrationSearchScreenSet>();
                result = blBase.SearchResultSetByPage<busInstitutionRegistrationSearchScreenSet, busInstitutionRegistrationSearchScreen>(abusInstitutionRegistrationSearchscreen);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    //dataTable.Columns.Add("COMBINED_ORG_INDUSTRY_TYPE", typeof(string));
                    //dataTable.Columns.Add("COMBINED_EMAIL_NUMBER", typeof(string));
                    dataTable.Columns.Add("COMBINED_NAME", typeof(string));

                    // Populate the new "COMBINED_ORG_INDUSTRY_TYPE" column
                    foreach (DataRow row in dataTable.Rows)
                    {
                        //string organizationType = row["ORGANIZATION_TYPE_VALUE"]?.ToString();
                        //string industryType= row["INDUSTRY_TYPE_VALUE"]?.ToString();
                        //row["COMBINED_ORG_INDUSTRY_TYPE"] = $"{organizationType}\n{industryType}";
                        //string email_id = row["EMAIL_ID"]?.ToString();
                        //string contact_number = row["CONTACT_NUMBER"]?.ToString();
                        //row["COMBINED_EMAIL_NUMBER"] = $"{email_id}\n{contact_number}";
                        string contact_first_name = row["CONTACT_FIRST_NAME"]?.ToString();
                        string contact_surname = row["CONTACT_SUR_NAME"]?.ToString();

                        row["COMBINED_NAME"] = $"{contact_first_name} {contact_surname}";


                    }
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Institution Registration Request", "Institution Registration Request Search Results", lstColumnNames, dataTable, out aFileName, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        #endregion


        public static void InsertProcessLog(string ProcessName, string LogMessage, string ProcessSummary)
        {
            entProcessLog lentProcessLog = new entProcessLog();
            lentProcessLog.LogMessage = LogMessage;
            lentProcessLog.ProcessName = ProcessName;
            //lentProcessLog.ReferenceId = DBInfo.iDBInfo.iUserInfo.referenceID;
            lentProcessLog.LogTypeId = 100;
            lentProcessLog.LogTypeValue = ProcessSummary;
        }

        public static void GenerateCitizenshipApplicationSearchResultsAsExcel(busCitizenshipApplicationSearch abusCitizenshipApplicationSearch, out string file_name, out byte[] lbyte)

        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Permit NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusCitizenshipApplicationSearch.PageSize = 0;
                abusCitizenshipApplicationSearch.PageNumber = 0;
                busSearchResultSet<busCitizenshipApplicationSearchSet> result = new busSearchResultSet<busCitizenshipApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busCitizenshipApplicationSearchSet,busCitizenshipApplicationSearch>(abusCitizenshipApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Study Permit", "Study Peermit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static void GenerateExemptionApplicationSearchResultsAsExcel(busExemptionApplicationSearch abusExemptionApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Permit NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusExemptionApplicationSearch.PageSize = 0;
                abusExemptionApplicationSearch.PageNumber = 0;
                busSearchResultSet<busExemptionApplicationSearchSet> result = new busSearchResultSet<busExemptionApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busExemptionApplicationSearchSet, busExemptionApplicationSearch>(abusExemptionApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Resident Permit", "Resident Peermit Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public static void GeneratePIUpliftApplicationSearchResultsAsExcel(busPIUpliftApplicationSearch abusPIUpliftApplicationSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "PI Uplift No"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                       { "GENDER_DESCRIPTION", "GENDER"},
                        { "COUNTRY_OF_CITIZENSHIP_DESCRIPTION", "Nationality"},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusPIUpliftApplicationSearch.PageSize = 0;
                abusPIUpliftApplicationSearch.PageNumber = 0;
                busSearchResultSet<busPIUpliftApplicationSearchSet> result = new busSearchResultSet<busPIUpliftApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busPIUpliftApplicationSearchSet, busPIUpliftApplicationSearch>(abusPIUpliftApplicationSearch);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("PI Uplift", "PI Uplift Search Results", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        public static void GenerateImmigrationSearchApplicationSearchResultsAsExcel(busImmigrationStatusSearchApplication abusImmigrationStatusSearchApplication, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                     { "PERMIT_NUMBER", "Permit NO"},
                      { "PERMIT_APPLICATION_NO", "Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_TYPE_DESCRIPTION", "Applicaion Type"},
                      { "PERMIT_CATEGORY_DESCRIPTION", "Pemrit Category"},
                      { "PAYMENT_RECEIPT_DATE", "Payment Date"},
                      { "PAYMENT_RECEIPT_NO", "Receipt No"},
                      { "PAYMENT_AMOUNT", "Payment Amount"},
                      { "PAYMENT_STATUS", "Payment Status"},
                      { "STATUS_DESCRIPTION", " Application Status "},
                      { "TOTAL_TAT_IN_DAYS", "TAT" }


                  };
                abusImmigrationStatusSearchApplication.PageSize = 0;
                abusImmigrationStatusSearchApplication.PageNumber = 0;
                busSearchResultSet<busImmigrationApplicationSearchSet> result = new busSearchResultSet<busImmigrationApplicationSearchSet>();
                result = blBase.SearchResultSetByPage<busImmigrationApplicationSearchSet, busImmigrationStatusSearchApplication>(abusImmigrationStatusSearchApplication);
                if (result != null && result.SearchResult.Count > 0)
                {
                    DataTable dataTable = ApplicationWrapper.ConvertListObjectToDataTable(result.SearchResult);
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Immigration Search", "Immigration Search", lstColumnNames, dataTable, out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

    }

}
