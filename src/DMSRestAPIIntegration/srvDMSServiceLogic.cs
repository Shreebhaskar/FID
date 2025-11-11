using ApplicationConstants;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using System.ServiceModel;

namespace DMSRestAPIIntegration
{
    public class srvDMSServiceLogic : IDisposable
    {
        readonly RestClient _restclientcvweb;
        readonly string _dms_servername;
        readonly string _dms_roomname;
        readonly string _dms_username;
        readonly string _dms_password;
        readonly string _dms_local_ip_address;

        public srvDMSServiceLogic(string application_type = "", string user_name = "")
        {
            _restclientcvweb = new RestClient(ConfigurationManager.AppSettings["ApacheTomCatCVWebEndPoint"]);
            _dms_servername = ConfigurationManager.AppSettings["DMSServerName"];
            //_dms_roomname = aentLoginCredentials.DmsRoomName;
            //_dms_username = aentLoginCredentials.UserLoginId;
            //_dms_password = aentLoginCredentials.Password;
            _dms_roomname = ConfigurationManager.AppSettings["DMSRoomName"];
            if (!string.IsNullOrEmpty(application_type))
            {
                if (application_type == PermitApplicationConstants.PermitApplication.work_permit_category)
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["WPDMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["WPDMSPassword"]);
                }
                else if (application_type == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["IPDMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["IPDMSPassword"]);
                }
                else if (application_type == PermitApplicationConstants.PermitApplication.Study_permit_category)
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["SPDMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["SPDMSPassword"]);
                }
                else if (application_type == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["VVDMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["VVDMSPassword"]);
                }
                else if (application_type == PermitApplicationConstants.PermitApplication.resident_permit_category)
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["RPDMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["RPDMSPassword"]);
                }
                else
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["DMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["DMSPassword"]);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(user_name))
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings[user_name]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["DMSPassword"]);
                }
                else
                {
                    _dms_username = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["DMSUserName"]);
                    _dms_password = AESEncryption.AESDecrypt22(ConfigurationManager.AppSettings["DMSPassword"]);
                }
            }
            _dms_local_ip_address = ConfigurationManager.AppSettings["ApacheTomCatRunningIP"];
        }

        public void Dispose()
        {
            try
            {
                if (_restclientcvweb != null)
                {
                    IClientChannel clntChannel = _restclientcvweb as IClientChannel;
                    if (clntChannel != null)
                    {
                        if (clntChannel.State == CommunicationState.Faulted)
                        {
                            clntChannel.Abort();
                        }
                        else if (clntChannel.State != CommunicationState.Closed)
                        {
                            clntChannel.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IClientChannel clntChannel = _restclientcvweb as IClientChannel;
                if (clntChannel != null)
                {
                    if (clntChannel.State == CommunicationState.Faulted)
                    {
                        clntChannel.Abort();
                    }
                }
            }
        }

        public string LoginToDMSServer(string appsetings_name = "")
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(appsetings_name))
                {

                }
                string Err = "";
                RestRequest request = new RestRequest("cvapp/login", Method.POST);
                request.AddQueryParameter("servername", _dms_servername);
                request.AddQueryParameter("roomname", _dms_roomname);
                request.AddQueryParameter("username", _dms_username);
                request.AddQueryParameter("password", _dms_password);
                request.AddQueryParameter("localAddresss", _dms_local_ip_address);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string GetTheFolderDetailsByFolderName(string session_id, string folderName)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/searchfolders", Method.GET);
                request.AddQueryParameter("sessionid", session_id);
                request.AddQueryParameter("foldername", folderName);
                request.AddQueryParameter("multirow", "false");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string CheckWhetherPermissionsForUserInFolder(string session_id, long folder_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappGetAclPermsion", Method.GET);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("docIds", folder_id.ToString());
                request.AddQueryParameter("globalLogEnableVal", "Enable");
                request.AddQueryParameter("globalLogLevelVal", "Info");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string GetAllDocumentTypes(string session_id, long folder_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("getCustomDocumentTypes", Method.GET);
                request.AddQueryParameter("cabinetId", folder_id.ToString());
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("globalLogEnableVal", "Enable");
                request.AddQueryParameter("globalLogLevelVal", "Info");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string GetAllIndicesOfDocumentType(string session_id, long doc_type_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("getIndices", Method.GET);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("docTypeId", doc_type_id.ToString());
                request.AddQueryParameter("globalLogEnableVal", "Enable");
                request.AddQueryParameter("globalLogLevelVal", "Info");
                request.AddQueryParameter("userName", _dms_username);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string LogOutTheLoggedInUserBySessionId(string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/logout", Method.GET);
                request.AddQueryParameter("sessionid", session_id);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string SaveDocumentInContentVerse(string session_id, long folder_id, long doc_type_id, int index_count, string index_list_encrypted, string file_name,
            List<string> files)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappCreateDoctWSWithObject", Method.POST);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("encryptionLogic", "2");
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("parentId", folder_id.ToString());
                request.AddQueryParameter("docTypeId", doc_type_id.ToString());
                request.AddQueryParameter("totalIndexCount", index_count.ToString());
                request.AddQueryParameter("indiceList", index_list_encrypted);
                request.AddQueryParameter("serverName", _dms_servername);
                request.AddQueryParameter("fileNames", file_name);
                request.AddQueryParameter("automaticLogoutAfterDocCreation", "false");
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(files.ToArray());
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string DownloadDocumentFromContentVerse(string session_id, long document_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("extractDocumentInNative", Method.GET);
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("serverName", _dms_servername);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("documentId", document_id.ToString());
                request.AddQueryParameter("destinationPath", "");
                request.AddQueryParameter("options", "999");
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("color", "true");
                request.AddQueryParameter("quality", "0");
                request.AddQueryParameter("burnAnnotations", "1");
                request.AddQueryParameter("whiteOut", "1");
                request.AddQueryParameter("redactionPassword", "");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string CreateNewNode(long parent_node_id, string parent_node_type, string new_node_name, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappCreateNewNode", Method.POST);
                request.AddQueryParameter("parentNode", parent_node_id.ToString());
                request.AddQueryParameter("parentNodeType", parent_node_type);
                request.AddQueryParameter("newNodeName", new_node_name);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                request.AddQueryParameter("userName", _dms_username);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string CreateNewFolder(string session_id, string location_with_folder_name)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappCreatFolder", Method.GET);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("locationWithFolderName", location_with_folder_name);
                request.AddQueryParameter("localAddress", _dms_local_ip_address);
                request.AddQueryParameter("globalLogEnableVal", "Enable");
                request.AddQueryParameter("globalLogLevelVal", "Info");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string RenameNode(long node_id, string old_name, string new_name, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("renameOldNode", Method.POST);
                request.AddQueryParameter("nodeId", node_id.ToString());
                request.AddQueryParameter("oldNodeName", old_name);
                request.AddQueryParameter("newNodeName", new_name);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("username", _dms_username);
                request.AddQueryParameter("roomname", _dms_roomname);
                request.AddQueryParameter("clientIp", "c69d4109-4262-4241-91b9-8ef637fd1550.local");
                request.AddHeader("X-Content-Type-Options", "nosniff");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string UpdateDocumentMetaDataValues(long global_node_id, long global_doc_type_id, long document_id, string updated_metadata, int index_count, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("updateDocument", Method.POST);
                request.AddQueryParameter("globalNodeId", global_node_id.ToString());
                request.AddQueryParameter("globalDocTypeId", global_doc_type_id.ToString());
                request.AddQueryParameter("globalDocIdtoUpdate", document_id.ToString());
                request.AddQueryParameter("fullListStr", updated_metadata);
                request.AddQueryParameter("totalIndexCount", index_count.ToString());
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string DeleteDocument(string document_ids, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("deleteDocument", Method.GET);
                request.AddQueryParameter("docIds", document_ids);
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string DeleteNode(long node_id, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("deleteNode", Method.GET);
                request.AddQueryParameter("nodeIdToBeDeleted", node_id.ToString());
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                request.AddQueryParameter("userName", _dms_username);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string MoveDocumentToAnotherFolder(string document_ids, long folder_id, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("movedocumentnode", Method.GET);
                request.AddQueryParameter("docIds", document_ids);
                request.AddQueryParameter("folderids", folder_id.ToString());
                request.AddQueryParameter("username", _dms_username);
                request.AddQueryParameter("roomname", _dms_roomname);
                request.AddQueryParameter("clientIp", "c69d4109-4262-4241-91b9-8ef637fd1550.local");
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string CopyDocumentandFoldertoAnotherFolder(long node_id, long parent_id, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("copyNode", Method.GET);
                request.AddQueryParameter("nodeId", node_id.ToString());
                request.AddQueryParameter("parentId", parent_id.ToString());
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string MoveFolderToAnotherFolder(long cut_node_id, long parent_id, string session_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cutPasteNode", Method.GET);
                request.AddQueryParameter("cutNodeId", cut_node_id.ToString());
                request.AddQueryParameter("parentId", parent_id.ToString());
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("globalLogEnableVal", "Disable");
                request.AddQueryParameter("globalLogLevelVal", "Disable");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string GetNodeData(string session_id, long node_id, long node_type_id, long sort_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("getNodeData", Method.GET);
                request.AddQueryParameter("nodeId", node_id.ToString());
                request.AddQueryParameter("nodeType", node_type_id.ToString());
                request.AddQueryParameter("sort", sort_id.ToString());
                request.AddQueryParameter("adminVal", "1");
                request.AddQueryParameter("sessionId", session_id);
                request.AddQueryParameter("username", _dms_username);
                request.AddQueryParameter("roomname", _dms_roomname);
                request.AddQueryParameter("globalLogEnableVal", "");
                request.AddQueryParameter("globalLogLevelVal", "");
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string SearchCabinetByCabinetName(string session_id, string cabinet_name)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappSearchCabinets", Method.POST);
                request.AddQueryParameter("multirow", "false");
                request.AddQueryParameter("sessionid", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("cabinetName", cabinet_name);
                request.AddQueryParameter("roomName", _dms_roomname);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string SearchDrawerByDrawerNameandParentCabinetId(string session_id, string drawer_name, string parent_cabinet_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappSearchDrawerInsideCabinet", Method.POST);
                request.AddQueryParameter("multirow", "false");
                request.AddQueryParameter("sessionid", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("drawerName", drawer_name);
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("parentId", parent_cabinet_id);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal string SearchFolderByFolderNameandParentDrawerOrFolderId(string session_id, string folder_name, string parent_drawer_or_folder_id)
        {
            try
            {
                string Err = "";
                RestRequest request = new RestRequest("cvapp/cvappSearchFolderInsideNode", Method.POST);
                request.AddQueryParameter("multirow", "false");
                request.AddQueryParameter("sessionid", session_id);
                request.AddQueryParameter("userName", _dms_username);
                request.AddQueryParameter("folderName", folder_name);
                request.AddQueryParameter("roomName", _dms_roomname);
                request.AddQueryParameter("parentId", parent_drawer_or_folder_id);
                string istrResult = request.Execute<string>(_restclientcvweb, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }

                return istrResult;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
