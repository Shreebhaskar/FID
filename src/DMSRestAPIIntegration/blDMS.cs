using AdminUtility;
using ApplicationConstants;
using Galaxy.Common;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

namespace DMSRestAPIIntegration
{
    public static class blDMS
    {
        public static string GetLoginSessionID(string application_type = "", string user_name = "")
        {
            string LoggedInSessionId = string.Empty;
            try
            {
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type, user_name);
                LoggedInSessionId = srvDMS.LoginToDMSServer();
                if(!string.IsNullOrEmpty(LoggedInSessionId))
                {
                    LoggedInSessionId = LoggedInSessionId.Split("~")[0];
                    if (LoggedInSessionId.Contains("\""))
                    {
                        LoggedInSessionId = LoggedInSessionId.Split("\"")[1];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return LoggedInSessionId;
        }

        public static string GetTheFolderDetailsByFolderName(string session_id, string FolderName)
        {
            string FolderDetails = string.Empty;
            try
            {

                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                FolderDetails = srvDMS.GetTheFolderDetailsByFolderName(session_id, FolderName);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return FolderDetails;
        }

        public static string CheckWhetherPermissionsForUserInFolder(string session_id, long folder_id)
        {
            string FolderDetails = string.Empty;
            try
            {

                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                FolderDetails = srvDMS.CheckWhetherPermissionsForUserInFolder(session_id, folder_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return FolderDetails;
        }

        public static string GetAllDocumentTypes(string session_id, long folder_id)
        {
            string FolderDetails = string.Empty;
            try
            {

                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                FolderDetails = srvDMS.GetAllDocumentTypes(session_id, folder_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return FolderDetails;
        }

        public static string GetAllIndicesOfDocumentType(string session_id, long doc_type_id, string application_type = "")
        {
            string FolderDetails = string.Empty;
            try
            {

                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                FolderDetails = srvDMS.GetAllIndicesOfDocumentType(session_id, doc_type_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return FolderDetails;
        }

        public static JToken GetListOfIndicesOfDocumentType(string session_id, long doc_type_id, string application_type = "")
        {
            JToken result = null;
            try
            {
                string index_list = GetAllIndicesOfDocumentType(session_id, doc_type_id, application_type);
                result = JsonConvert.DeserializeObject<JToken>(index_list);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return result;
        }

        public static string LogOutTheLoggedInUserBySessionId(string session_id)
        {
            string FolderDetails = string.Empty;
            try
            {

                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                FolderDetails = srvDMS.LogOutTheLoggedInUserBySessionId(session_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return FolderDetails;
        }

        public static string SaveDocumentInContentVerse(string session_id, long doc_type_id, long folder_id, string index_list, string file_name, List<string> files, busIndiceValue abusIndiceValue)
        {
            string saveddocument = string.Empty;
            try
            {
                int index_count = 0;
                string index_list_encrypted = string.Empty;
                string index_list_generate = string.Empty;
                string index_list_final = string.Empty;
                string files_json = string.Empty;
                if (!string.IsNullOrWhiteSpace(index_list))
                {
                    //string json = JsonUtility.DeserializeObject<string>(index_list);
                    var result = JsonConvert.DeserializeObject<JToken>(index_list);
                    if (result != null)
                    {
                        index_count = Convert.ToInt32(result["indicesCount"]);
                        if (result["indicesList"] != null)
                        {
                            foreach (var item in result["indicesList"])
                            {
                                if (item != null)
                                {
                                    string val = string.Empty;
                                    if (doc_type_id == 5) // TIN Number
                                    {
                                        if (Convert.ToString(item["name"]) == "TIN No")
                                        {
                                            val = abusIndiceValue.document_no;
                                        }
                                        if (Convert.ToString(item["name"]) == "TIN Expiry Date")
                                        {
                                            val = abusIndiceValue.expiry_date.Value.Date.ToString("dd/MM/yyyy");
                                        }
                                    }
                                    index_list_generate = index_list_generate + item["id"] + "\t" + val + "~";
                                }
                            }
                        }
                    }
                }
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                saveddocument = srvDMS.SaveDocumentInContentVerse(session_id, folder_id, doc_type_id, index_count, index_list_generate, file_name, files);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return saveddocument;
        }

        public static string SaveDocumentInContentVerseInSingleMethod(string filenames, List<string> lstfiles, string folder_name, long doc_type_id, busIndiceValue abusIndiceValue)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    var folder_details = JsonConvert.DeserializeObject<JToken>(GetTheFolderDetailsByFolderName(logged_in_session_id, folder_name));
                    if (folder_details != null)
                    {
                        long folder_id = Convert.ToInt64(folder_details[0]["id"]);
                        var permission_details = JsonConvert.DeserializeObject<JToken>(CheckWhetherPermissionsForUserInFolder(logged_in_session_id, folder_id));
                        if (permission_details != null && Convert.ToString(permission_details["create"]) == "1")
                        {
                            string index_list = GetAllIndicesOfDocumentType(logged_in_session_id, doc_type_id);
                            if (!string.IsNullOrWhiteSpace(index_list))
                            {
                                abusIndiceValue.expiry_date = DateTime.Now;
                                saveddocument = SaveDocumentInContentVerse(logged_in_session_id, doc_type_id, folder_id, index_list, filenames, lstfiles, abusIndiceValue);
                            }
                        }
                    }
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string DownloadDocumentFromContentVerse(long document_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                Label: 
                var user_names = ConfigurationManager.AppSettings.GetValueOrDefault("DMSUserNames");
                if (!string.IsNullOrWhiteSpace(user_names) && user_names.Contains(","))
                {
                    List<string> dms_user_names = user_names.Split(",").ToList();
                    if (dms_user_names != null && dms_user_names.Count > 0)
                    {
                        foreach (string user_name in dms_user_names)
                        {
                            logged_in_session_id = GetLoginSessionID(string.Empty ,user_name);
                            if (!string.IsNullOrWhiteSpace(logged_in_session_id) && Convert.ToInt64(logged_in_session_id) > 0)
                            {
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id) && Convert.ToInt64(logged_in_session_id) > 0)
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.DownloadDocumentFromContentVerse(logged_in_session_id, document_id);
                    if (!string.IsNullOrWhiteSpace(saveddocument))
                    {
                        var obj = JsonConvert.DeserializeObject<JToken>(saveddocument);
                        if (obj != null && obj.Count() > 0)
                        {
                            saveddocument = obj[0]["base64Format"].ToString();
                        }
                    }
                }
                else
                {
                    goto Label;
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string CreateNewNode(long parent_node_id, string parent_node_type, string new_node_name)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                X509FindType:
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    ErrorLog.Instance.WriteErrorLog("DMS Login Id " + logged_in_session_id);
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.CreateNewNode(parent_node_id, parent_node_type, new_node_name, logged_in_session_id);
                }
                else
                {
                    goto X509FindType;
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                    //goto X509FindType;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(6);
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string RenameNode(long node_id, string old_name, string new_name)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.RenameNode(node_id, old_name, new_name, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string UpdateDocumentMetaDataValues(long global_node_id, long global_doc_type_id, long document_id, string updated_metadata, int index_count)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.UpdateDocumentMetaDataValues(global_node_id, global_doc_type_id, document_id, updated_metadata, index_count, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string DeleteDocument(string document_ids)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.DeleteDocument(document_ids, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string DeleteNode(long node_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.DeleteNode(node_id, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string MoveDocumentToAnotherFolder(string document_ids, long folder_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.MoveDocumentToAnotherFolder(document_ids, folder_id, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string CopyDocumentandFoldertoAnotherFolder(long node_id, long parent_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.CopyDocumentandFoldertoAnotherFolder(node_id, parent_id, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string MoveFolderToAnotherFolder(long cut_node_id, long parent_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.MoveFolderToAnotherFolder(cut_node_id, parent_id, logged_in_session_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string GetNodeData(long node_id, long node_type_id, long sort_id)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.GetNodeData(logged_in_session_id, node_id, node_type_id, sort_id);
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string UploadDocumenttoContentVerse(string filenames, List<string> lstfiles, long FolderId, string doc_type_Name, List<object> abusIndiceValue)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    long doc_type_id = GetDocTypeIdbyDocumentType(logged_in_session_id, FolderId, doc_type_Name);

                    var permission_details = JsonConvert.DeserializeObject<JToken>(CheckWhetherPermissionsForUserInFolder(logged_in_session_id, FolderId));

                        if (permission_details != null && Convert.ToString(permission_details["create"]) == "1")
                        {
                            string index_list = GetAllIndicesOfDocumentType(logged_in_session_id, doc_type_id);
                            if (!string.IsNullOrWhiteSpace(index_list))
                            {
                                saveddocument = CommonUploadDocumentInContentVerse(logged_in_session_id, doc_type_id, FolderId, index_list, filenames, lstfiles, abusIndiceValue);
                            }
                        }
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        private static long GetDocTypeIdbyDocumentType(string logged_in_session_id, long folderId, string doc_type_Name)
        {
            try
            {
                long docTypeId = 0;
                string AllDoc = GetAllDocumentTypes(logged_in_session_id,folderId);

                if (!string.IsNullOrWhiteSpace(AllDoc))
                {
                    var Json = JsonConvert.DeserializeObject<JToken>(AllDoc);

                    if (Json != null)
                    {
                        foreach (var item in Json)
                        {
                            if (item["name"].ToString() == doc_type_Name)
                            {
                                docTypeId = Convert.ToInt64(item["id"].ToString());
                                break;
                            }
                        }
                    }
                }
                return docTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string CommonUploadDocumentInContentVerse(string session_id, long doc_type_id, long folder_id, string index_list, string file_name, List<string> files, List<object> abusIndiceValue)
        {
            string saveddocument = string.Empty;
            try
            {
                int index_count = 0;
                string index_list_encrypted = string.Empty;
                string index_list_generate = string.Empty;
                string index_list_final = string.Empty;
                string files_json = string.Empty;
                if (!string.IsNullOrWhiteSpace(index_list))
                {
                    //string json = JsonUtility.DeserializeObject<string>(index_list);
                    var result = JsonConvert.DeserializeObject<JToken>(index_list);
                    if (result != null)
                    {
                        index_count = Convert.ToInt32(result["indicesCount"]);
                        if (result["indicesList"] != null)
                        {
                            int count = 0;
                            foreach (var item in result["indicesList"])
                            {
                                if (item != null)
                                {
                                    string val = string.Empty;
                                    
                                    val = abusIndiceValue[count].ToString();
                                        
                                    index_list_generate = index_list_generate + item["id"] + "\t" + val + "~";
                                    count++;
                                }
                            }
                        }
                    }
                }
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                saveddocument = srvDMS.SaveDocumentInContentVerse(session_id, folder_id, doc_type_id, index_count, index_list_generate, file_name, files);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return saveddocument;
        }

        public static long CreateDMSFolderforRegistration(string RefereceType, string FolderName)
        {
            try
            {
                long FolderId = 0;
                entIntStringData lentIntStringData = new entIntStringData();
                lentIntStringData.Data1 = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                lentIntStringData.Data2 = RefereceType;
                entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData);
                // Console.WriteLine(1);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    // Console.WriteLine(2);
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.DMS.ReferenceType.DMS_DrawerID__Meta_data).FirstOrDefault();

                    if (lentConfigMetaData != null && lentConfigMetaData.ConfigMetaDataId > 0 && !string.IsNullOrWhiteSpace(lentConfigMetaData.MetaDataValue))
                    {
                        //  Console.WriteLine(3);
                        long NodeId = 0;
                        long.TryParse(lentConfigMetaData.MetaDataValue, out NodeId);

                        if (NodeId > 0 && !string.IsNullOrWhiteSpace(FolderName))
                        {
                            string FoldereNO = CreateNewNode(NodeId, MasterConstants.DMS.NOde_Type_Drawer, FolderName);
                            long.TryParse(FoldereNO, out FolderId);

                            ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + FolderId);
                        }
                    }
                    // Console.WriteLine(7);
                }
                return FolderId;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public static string UploadDocumentInContentVerseInSingleMethod(string filenames, List<string> lstfiles, string folder_name, long doc_type_id, List<object> abusIndiceValue)
        {
            string saveddocument = string.Empty;
            string logged_in_session_id = string.Empty;
            try
            {
                logged_in_session_id = GetLoginSessionID();
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    var folder_details = JsonConvert.DeserializeObject<JToken>(GetTheFolderDetailsByFolderName(logged_in_session_id, folder_name));
                    if (folder_details != null)
                    {
                        long folder_id = Convert.ToInt64(folder_details[0]["id"]);
                        var permission_details = JsonConvert.DeserializeObject<JToken>(CheckWhetherPermissionsForUserInFolder(logged_in_session_id, folder_id));
                        if (permission_details != null && Convert.ToString(permission_details["create"]) == "1")
                        {
                            string index_list = GetAllIndicesOfDocumentType(logged_in_session_id, doc_type_id);
                            if (!string.IsNullOrWhiteSpace(index_list))
                            {
                                saveddocument = CommonUploadDocumentInContentVerse(logged_in_session_id, doc_type_id, folder_id, index_list, filenames, lstfiles, abusIndiceValue);
                            }
                        }
                    }
                }
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string ContentVerseUploader(long parent_node_id, string new_node_name,string doc_type_Name, string file_name, List<string> files, List<object> abusIndiceValue, string login_sesion_id, long dMSFOlderId)
        {
            try
            {
                string logged_in_session_id = login_sesion_id;
                string DMSREFNO = string.Empty;
                string folder_id = string.Empty;

             ///// login
             if(string.IsNullOrWhiteSpace(login_sesion_id))
                logged_in_session_id = GetLoginSessionID();


                ///Createfolder
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    //folder_id = CreateNewNodefromBatch(parent_node_id,MasterConstants.DMS.NOde_Type_Folder, new_node_name, logged_in_session_id);
                    //long.TryParse(folder_id, out LNfolderid);

                    //ErrorLog.Instance.WriteErrorLog("DMS Folder Id " + LNfolderid);
                   // LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                    ///check permission
                   // logged_in_session_id = GetLoginSessionID();

                    var permission_details = JsonConvert.DeserializeObject<JToken>(CheckWhetherPermissionsForUserInFolder(logged_in_session_id, dMSFOlderId));

                    if (permission_details != null && Convert.ToString(permission_details["create"]) == "1")
                    {
                        //// Load document Type
                        long doc_type_id = GetDocTypeIdbyDocumentType(logged_in_session_id, dMSFOlderId, doc_type_Name);

                        ///load indices

                        string index_list = GetAllIndicesOfDocumentType(logged_in_session_id, doc_type_id);

                        if (!string.IsNullOrWhiteSpace(index_list))
                        {
                            /// upload doc

                            DMSREFNO = CommonUploadDocumentInContentVerse(logged_in_session_id, doc_type_id, dMSFOlderId, index_list, file_name, files, abusIndiceValue);

                            ErrorLog.Instance.WriteErrorLog("DMS Reference No : " + DMSREFNO);
                        }
                    }

                    /// Logout
                    /// 
                    //if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                    //{
                    //    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                    //}
                }
                return DMSREFNO;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                
                throw ex;
            }
        }

        public static string CreateNewNodefromBatch(long parent_node_id, string parent_node_type, string new_node_name, string logged_in_session_id)
        {
            string saveddocument = string.Empty;
            try
            {
            X509FindType:
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    ErrorLog.Instance.WriteErrorLog("DMS Login Id " + logged_in_session_id);
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic();
                    saveddocument = srvDMS.CreateNewNode(parent_node_id, parent_node_type, new_node_name, logged_in_session_id);
                }
                else
                {
                    goto X509FindType;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(6);
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return saveddocument;
        }

        public static string CheckAndCreateCabinetInContentVerse(string session_id, string cabinet_name, string application_type = "")
        {
            string cabinet_id = string.Empty;
            try
            {
                cabinet_id = GetCabinetIdByCabinetNameInContentVerse(session_id, cabinet_name);
                if (string.IsNullOrWhiteSpace(cabinet_id) || cabinet_id == DMSContants.CommonParameters.string_zero_value)
                {
                    cabinet_id = CreateNewCabinet(cabinet_name, session_id, application_type);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(session_id))
                {
                    LogOutTheLoggedInUserBySessionId(session_id);
                }
                throw ex;
            }
            return cabinet_id;
        }

        public static string CheckAndCreateDrawerInContentVerse(string session_id, string drawer_name, string parent_cabinet_id, string application_type = "")
        {
            string drawer_id = string.Empty;
            try
            {
                drawer_id = GetDrawerIdByDrawerNameandParentCabinetIdInContentVerse(session_id, drawer_name, parent_cabinet_id, application_type);
                if (string.IsNullOrWhiteSpace(drawer_id) || drawer_id == DMSContants.CommonParameters.string_zero_value)
                {
                    CreateNewDrawer(Convert.ToInt64(parent_cabinet_id), drawer_name, session_id, application_type);
                    drawer_id = GetDrawerIdByDrawerNameandParentCabinetIdInContentVerse(session_id, drawer_name, parent_cabinet_id, application_type);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(session_id))
                {
                    LogOutTheLoggedInUserBySessionId(session_id);
                }
                throw ex;
            }
            return drawer_id;
        }

        public static string GetCabinetIdByCabinetNameInContentVerse(string session_id, string cabinet_name, string application_type = "")
        {
            string cabinet_id = string.Empty;
            try
            {
                string CabinetDetails = string.Empty;
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                CabinetDetails = srvDMS.SearchCabinetByCabinetName(session_id, cabinet_name);
                if (!string.IsNullOrWhiteSpace(CabinetDetails))
                {
                    var dese_CabinetDetails = JsonConvert.DeserializeObject<JToken>(CabinetDetails);
                    if (dese_CabinetDetails != null && dese_CabinetDetails.Count<JToken>() > 0)
                    {
                        cabinet_id = Convert.ToString(dese_CabinetDetails[0]["id"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(session_id))
                {
                    LogOutTheLoggedInUserBySessionId(session_id);
                }
                throw ex;
            }
            return cabinet_id;
        }

        public static string GetDrawerIdByDrawerNameandParentCabinetIdInContentVerse(string session_id, string drawer_name, string parent_cabinet_id, string application_type = "")
        {
            string cabinet_id = string.Empty;
            try
            {
                string CabinetDetails = string.Empty;
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                CabinetDetails = srvDMS.SearchDrawerByDrawerNameandParentCabinetId(session_id, drawer_name, parent_cabinet_id);
                if (!string.IsNullOrWhiteSpace(CabinetDetails))
                {
                    var dese_CabinetDetails = JsonConvert.DeserializeObject<JToken>(CabinetDetails);
                    if (dese_CabinetDetails != null && dese_CabinetDetails.Count<JToken>() > 0)
                    {
                        cabinet_id = Convert.ToString(dese_CabinetDetails[0]["id"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(session_id))
                {
                    LogOutTheLoggedInUserBySessionId(session_id);
                }
                throw ex;
            }
            return cabinet_id;
        }

        public static string CreateNewNodeForBatch(long parent_node_id, string parent_node_type, string new_node_name, string logged_in_session_id, string application_type = "")
        {
            string created_node_id = string.Empty;
            try
            {
                string NodeDetails = string.Empty;
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                    NodeDetails = srvDMS.CreateNewNode(parent_node_id, parent_node_type, new_node_name, logged_in_session_id);
                    if (!string.IsNullOrWhiteSpace(NodeDetails))
                    {
                        var dese_CabinetDetails = JsonConvert.DeserializeObject<JToken>(NodeDetails);
                        created_node_id = Convert.ToString(dese_CabinetDetails["id"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return created_node_id;
        }

        public static string CreateNewFolderForBatch(string logged_in_session_id, string location_with_folder_name, string application_type = "")
        {
            string created_node_id = string.Empty;
            try
            {
                string NodeDetails = string.Empty;
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                    NodeDetails = srvDMS.CreateNewFolder(logged_in_session_id, location_with_folder_name);
                    if (!string.IsNullOrWhiteSpace(NodeDetails) && NodeDetails != DMSContants.CommonParameters.string_zero_value)
                    {
                        var dese_CabinetDetails = JsonConvert.DeserializeObject<JToken>(NodeDetails);
                        created_node_id = Convert.ToString(dese_CabinetDetails["FolderStatusCode"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return created_node_id;
        }

        public static string CreateNewCabinet(string cabinet_name, string logged_in_session_id, string application_type = "")
        {
            string created_cabinet_id = string.Empty;
            try
            {
                created_cabinet_id = CreateNewNodeForBatch(DMSContants.CommonParameters.long_zero_value, DMSContants.NodeType.room_node_type, cabinet_name, logged_in_session_id, application_type);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return created_cabinet_id;
        }

        public static string CreateNewDrawer(long parent_cabinet_id, string drawer_name, string logged_in_session_id, string application_type = "")
        {
            string created_cabinet_id = string.Empty;
            try
            {
                created_cabinet_id = CreateNewNodeForBatch(parent_cabinet_id, DMSContants.NodeType.cabinet_node_type, drawer_name, logged_in_session_id, application_type);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(logged_in_session_id))
                {
                    LogOutTheLoggedInUserBySessionId(logged_in_session_id);
                }
                throw ex;
            }
            return created_cabinet_id;
        }

        //public static string CheckAndCreateFolderInContentVerse(string folder_name, string session_id, string node_type, string parent_drawer_or_folder_id, string application_type = "")
        //{
        //    string folder_id = string.Empty;
        //    try
        //    {
        //        folder_id = GetFolderIdByFolderNameandParentDrawerOrFolderIdInContentVerse(session_id, folder_name, parent_drawer_or_folder_id, application_type);
        //        if (string.IsNullOrWhiteSpace(folder_id) || folder_id == DMSContants.CommonParameters.string_zero_value)
        //        {
        //            folder_id = CreateNewFolderForBatch(Convert.ToInt64(parent_drawer_or_folder_id), node_type, folder_name, session_id, application_type);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        if (!string.IsNullOrWhiteSpace(session_id))
        //        {
        //            LogOutTheLoggedInUserBySessionId(session_id);
        //        }
        //        throw ex;
        //    }
        //    return folder_id;
        //}

        private static string GetFolderIdByFolderNameandParentDrawerOrFolderIdInContentVerse(string session_id, string folder_name, string parent_drawer_or_folder_id, string application_type = "")
        {
            string folder_id = string.Empty;
            try
            {
                string FolderDetails = string.Empty;
                using srvDMSServiceLogic srvDMS = new srvDMSServiceLogic(application_type);
                FolderDetails = srvDMS.SearchFolderByFolderNameandParentDrawerOrFolderId(session_id, folder_name, parent_drawer_or_folder_id);
                if (!string.IsNullOrWhiteSpace(FolderDetails))
                {
                    var dese_FolderDetails = JsonConvert.DeserializeObject<JToken>(FolderDetails);
                    if (dese_FolderDetails != null && dese_FolderDetails.Count<JToken>() > 0)
                    {
                        folder_id = Convert.ToString(dese_FolderDetails[0]["id"]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                if (!string.IsNullOrWhiteSpace(session_id))
                {
                    LogOutTheLoggedInUserBySessionId(session_id);
                }
                throw ex;
            }
            return folder_id;
        }
    }
}
