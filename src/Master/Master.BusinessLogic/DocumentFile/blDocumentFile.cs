using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DMSRestAPIIntegration;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Google.Protobuf;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.BusinessObject;
using Master.Entity;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Master.BusinessLogic
{
    public class blDocumentFile : blBase
    {
        public busDocumentFile ibusDocumentFile { get; private set; }

        public blDocumentFile(busDocumentFile abusDocumentFile)
            : base(abusDocumentFile)
        {
            ibusDocumentFile = abusDocumentFile;
            iDLBase = new dlBase(abusDocumentFile.idoBase);
        }


        #region New Document File
        public void CreateDocumentFile()
        {
            try
            {
                ibusDocumentFile = new busDocumentFile();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        #endregion

        #region Save Document File
        public override busBase BeforeSave()
        {
            if (ibusDocumentFile.idoBase.iOldColumnValues != null &&
             ibusDocumentFile.idoBase.iOldColumnValues.Count > 0)
            {
                if (ibusDocumentFile.idoBase.iOldColumnValues != null &&
             ibusDocumentFile.idoBase.iOldColumnValues.Count > 0)
                {
                    ibusDocumentFile.idoBase.previous_document_file_name = ApplicationWrapper.GetOldColumnValue(ibusDocumentFile.idoBase.iOldColumnValues["DOCUMENT_FILE_NAME"]);
                }
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusDocumentFile;
        }

        public void SaveDocumentFile()
        {
            try
            {
                ibusDocumentFile.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null && !string.IsNullOrWhiteSpace(ibusDocumentFile.idoBase.file_content))
                {
                    ibusDocumentFile.errorMsgList = new List<uMessage>();
                    if(!string.IsNullOrEmpty(ibusDocumentFile.idoBase.file_content))
                    {
                        Save();
                    }
                    
                    //InsertDocumentFileLink();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void ValidateDocumentFile()
        {
            try
            {
                if (string.IsNullOrEmpty(ibusDocumentFile.idoBase.document_file_name))
                {
                    //File name Type can not be empty.
                    AddDocumentFileErrorMsg(314);
                }

                if (string.IsNullOrEmpty(ibusDocumentFile.idoBase.relative_path))
                {
                    //Relative Path can not be empty.
                    AddDocumentFileErrorMsg(315);
                }

                //if (ibusDocumentFile.idoBase.file_size == 0)
                //{
                //    //File Size can not be zero.
                //    AddDocumentFileErrorMsg(317);
                //}

                if (string.IsNullOrEmpty(ibusDocumentFile.idoBase.document_type))
                {
                    //File Type cannot be empty.
                    AddDocumentFileErrorMsg(316);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public override busBase AfterSave()
        {
            // LoadUploadedBy();
            return base.AfterSave();
        }

        private void InsertDocumentFileLink()
        {

            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    if (ibusDocumentFile.ibusDocumentFileLink == null)
                        ibusDocumentFile.ibusDocumentFileLink = new busDocumentFileLink();

                    if (ibusDocumentFile.ibusDocumentFileLink.idoBase.document_file_id == 0)
                    {
                        ibusDocumentFile.ibusDocumentFileLink.idoBase.document_file_id =
                       ibusDocumentFile.idoBase.document_file_id;
                        blDocumentFileLink lblDocumentFileLink = new blDocumentFileLink(ibusDocumentFile.ibusDocumentFileLink);
                        lblDocumentFileLink.SaveDocumentFileLink();

                        if (ibusDocumentFile.ibusDocumentFileLink.errorMsgList != null &&
                            ibusDocumentFile.ibusDocumentFileLink.errorMsgList.Count > 0)
                        {
                            ibusDocumentFile.errorMsgList = ibusDocumentFile.ibusDocumentFileLink.errorMsgList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Load Document File
        public void LoadDocumentFile()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    //Open();

                    string query = @"
select  DOCUMENT_FILE_ID
      ,REFERENCE_TYPE_ID
      ,REFERENCE_TYPE_VALUE
      ,RELATIVE_PATH
      ,DOCUMENT_SIZE
      ,DOCUMENT_TYPE
      ,DOCUMENT_FILE_NAME
      ,CREATED_BY
      ,CREATED_DATE
      ,MODIFIED_BY
      ,MODIFIED_DATE
      ,DELETED_FLAG
      ,UPDATE_SEQ
      ,DMS_REF_NO
      ,DMS_FOLDER_ID
      ,SOURCE_ID
      ,SOURCE_REFERENCE_NO
      ,'' AS FILE_CONTENT
      ,SOURCE_REFERENCE_ID from APP_DOCUMENT_FILE  with(nolock) where DOCUMENT_FILE_ID =@DOCUMENT_FILE_ID";
                    busDocumentFile lbusDocumentFile = dlBase.Select<busDocumentFile>(query, new string[] { "@DOCUMENT_FILE_ID"}, new object[] { ibusDocumentFile.idoBase.document_file_id }).FirstOrDefault();
                    
                    if(lbusDocumentFile != null && lbusDocumentFile.idoBase != null)
                    {
                        ibusDocumentFile = lbusDocumentFile;
                        LoadUploadedBy();
                    }

                   
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(319);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }


        public void OpenDocumentFilewithContent()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    Open();
                    LoadUploadedBy();
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(319);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        #endregion

        #region Delete Document File

        public void DeleteDocumentFileByDocumentFileId()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    LoadDocumentFile();

                    if (ibusDocumentFile.errorMsgList == null || ibusDocumentFile.errorMsgList.Count == 0)
                    {
                        bool IsDocumentFileLinkDeleted = false;

                        //if (ibusDocumentFile.ibusDocumentFileLink == null)
                        //    ibusDocumentFile.ibusDocumentFileLink = new busDocumentFileLink();

                        //IsDocumentFileLinkDeleted = new blDocumentFileLink(ibusDocumentFile.ibusDocumentFileLink).DeleteDocumentFileLink();
                        //if (IsDocumentFileLinkDeleted)
                        //{
                        blDocumentFile lblDocumentFile = new blDocumentFile(ibusDocumentFile);
                        ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                        if (lblDocumentFile.HardDelete() >= 0)
                        {
                            DeleteDocumentFileFromDirectory();
                            // Selected Document file has been deleted successfully
                            ibusDocumentFile.infoMessge = ApplicationWrapper.GetuMessageByMessageNoForInfoMsgType(320);
                        }
                        else
                        {
                            // Roll Back
                            //"The system is unable to delete the document file. Please try again later."
                            AddDocumentFileErrorMsg(321);
                        }
                        //}
                        //else
                        //{
                        //    //"The system is unable to delete the document file. Please try again later."
                        //    AddDocumentFileErrorMsg(323);
                        //}
                    }
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(322);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private bool DeleteDocumentFileFromDirectory()
        {
            bool IsDocumentDeleted = true;
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    !string.IsNullOrEmpty(ibusDocumentFile.idoBase.relative_path) &&
                    !string.IsNullOrEmpty(ibusDocumentFile.idoBase.document_file_name))
                {
                    string file_path = FileWrapper.GetPlatFormFilePath(ibusDocumentFile.idoBase.relative_path);

                    if (FileWrapper.IsDirectoryExists(file_path))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, ibusDocumentFile.idoBase.document_file_name);
                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            FileWrapper.DeleteFile(actual_file_path);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IsDocumentDeleted = false;
            }

            return IsDocumentDeleted;
        }


        #endregion

        #region Save And Write Document File

        public void SaveAndWriteDocumentFile()
        {
            try
            {

                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null)
                {
                    ibusDocumentFile.errorMsgList = new List<uMessage>();
                    SaveDocumentFile();

                    if (ibusDocumentFile.errorMsgList != null && ibusDocumentFile.errorMsgList.Count > 0)
                        return;

                    string file_type = string.Empty;
                    string document_file_name = string.Empty;
                    string file_path = string.Empty;
                    string actual_file_path = string.Empty;

                    decimal file_size;
                    uMessage luMessage;

                    file_path = FileWrapper.GetPlatFormFilePath(ibusDocumentFile.idoBase.relative_path);

                    //if (!Directory.Exists(file_path))
                    //    Directory.CreateDirectory(file_path);



                    int index = ibusDocumentFile.idoBase.document_file_name.LastIndexOf('.');
                    file_type = ibusDocumentFile.idoBase.document_file_name.Substring(index, ibusDocumentFile.idoBase.document_file_name.Length - index);
                    document_file_name = ibusDocumentFile.idoBase.document_file_name.Substring(0, index);
                    document_file_name = document_file_name + file_type;

                    actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, ibusDocumentFile.idoBase.document_file_name);

                    int count = 1;
                Find:
                    if (FileWrapper.IsFileExists(actual_file_path))
                    {
                        document_file_name = ibusDocumentFile.idoBase.document_file_name.Substring(0, index);
                        document_file_name = document_file_name + "_" + file_type;
                        document_file_name = ibusDocumentFile.idoBase.document_file_name.Substring(0, index) + "(" + count.ToString() + ")";
                        document_file_name = document_file_name + file_type;
                        actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, document_file_name);
                        count++;
                        goto Find;
                    }

                    //actual_file_path = Path.Join(file_path, document_file_name);
                    //actual_file_path = CommonUtil.GetPlatformFilePath(actual_file_path);

                    if (FileWrapper.WriteFile(file_path, document_file_name, ibusDocumentFile.idoBase.base64_file_content, out file_size, out luMessage))
                    {

                        ibusDocumentFile.idoBase.document_file_name = document_file_name;
                        ibusDocumentFile.idoBase.relative_path = file_path;
                        ibusDocumentFile.idoBase.document_size = Convert.ToString(file_size);
                        //ibusDocumentFile.idoBase.document_type = ibusDocumentFile.idoBase.get_actual_file_type;
                        SaveDocumentFile();
                    }
                    else
                    {
                        ibusDocumentFile.errorMsgList.Add(luMessage);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region View or Download Document File

        public void ViewOrDownloadDocumentFileAsBase64ByDocumentFileId()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    Open();

                    if (!string.IsNullOrEmpty(ibusDocumentFile.idoBase.relative_path) &&
                        !string.IsNullOrEmpty(ibusDocumentFile.idoBase.document_file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(ibusDocumentFile.idoBase.relative_path, ibusDocumentFile.idoBase.document_file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            ibusDocumentFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);
                            //ibusDocumentFile.idoBase.base64_file_content = string.Format("data:{0};base64,{1}", ibusDocumentFile.idoBase.get_actual_file_type, Convert.ToBase64String(ibusDocumentFile.idoBase.byte_file_content));

                            if (string.IsNullOrEmpty(ibusDocumentFile.idoBase.base64_file_content))
                            {
                                AddDocumentFileErrorMsg(323);
                            }
                        }
                        else
                        {
                            //"The system is unable to find the document file. The document file does not exist.""
                            AddDocumentFileErrorMsg(323);
                        }
                    }
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(322);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        public void ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null &&
                    ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    Open();

                    if (!string.IsNullOrEmpty(ibusDocumentFile.idoBase.relative_path) &&
                        !string.IsNullOrEmpty(ibusDocumentFile.idoBase.document_file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(ibusDocumentFile.idoBase.relative_path, ibusDocumentFile.idoBase.document_file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            ibusDocumentFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);

                            if (ibusDocumentFile.idoBase.byte_file_content == null ||
                               ibusDocumentFile.idoBase.byte_file_content.Length == 0)
                            {
                                AddDocumentFileErrorMsg(323);
                            }
                        }
                        else
                        {
                            //"The system is unable to find the document file. The document file does not exist.""
                            AddDocumentFileErrorMsg(323);
                        }
                    }
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(322);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Get Document Files By Document File Id's

        public entDocumentFileList GetAllDocumentFilesByDocumentIds(string aDocumentIds)
        {
            entDocumentFileList lentDocumentFileList = new entDocumentFileList();
            try
            {
                if (!string.IsNullOrEmpty(aDocumentIds))
                {
                    DataSet ldataSet = dlBase.SelectSP(MasterConstants.SP.GetDocumentFileListByDocumentFileIds,
                        new string[] { "@DocumentFileIds" }, new object[] { aDocumentIds });
                    if (ldataSet?.Tables?[0]?.Rows?.Count > 0)
                    {
                        List<busDocumentFile> lstDocumentFiles = blBase.GetList<busDocumentFile>(ldataSet.Tables[0]);
                        lstDocumentFiles = LoadUploadedbyFullNameInDocumentFile(lstDocumentFiles);
                        lentDocumentFileList = ibusDocumentFile.GetentDocumentFileList(lstDocumentFiles);
                    }
                }
                else
                {
                    //Document File Id can not be empty.
                    AddDocumentFileErrorMsg(322);
                    ApplicationWrapper.Messages.SetMessages(ibusDocumentFile, lentDocumentFileList);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentDocumentFileList;
        }


        private List<busDocumentFile> LoadUploadedbyFullNameInDocumentFile(List<busDocumentFile> alstDocumentFiles)
        {
            try
            {
                if (alstDocumentFiles?.Count > 0)
                {

                    string _uploaded_by_users = string.Empty;

                    List<string> lstUploadedByUsers = alstDocumentFiles?.Select(x => x.idoBase.modified_by).ToList();

                    if (lstUploadedByUsers?.Count > 0)
                        _uploaded_by_users = string.Join(",", lstUploadedByUsers);

                    if (!string.IsNullOrEmpty(_uploaded_by_users))
                        _uploaded_by_users = _uploaded_by_users.Trim(',');

                    entUserList lstentUsers = AdminWrapper.GetListOfUserByUserLoginId(_uploaded_by_users);
                    if (lstentUsers?.IlstUser?.Count > 0)
                    {
                        foreach (busDocumentFile lbusDocumentFile in alstDocumentFiles)
                        {
                            lbusDocumentFile.idoBase.uploaded_by_fullname =
                                lstentUsers.IlstUser.Where(x => x.UserLoginId == lbusDocumentFile.idoBase.modified_by).FirstOrDefault()?.Fullname;
                        }
                    }
                }

                return alstDocumentFiles;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion



        public void LoadUploadedBy()
        {
            if (!string.IsNullOrEmpty(ibusDocumentFile.idoBase.modified_by))
            {
                ibusDocumentFile.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(ibusDocumentFile.idoBase.modified_by);
            }
        }
        private void LoadOldColumnValues()
        {
            try
            {
                if (ibusDocumentFile.idoBase.iOldColumnValues != null &&
              ibusDocumentFile.idoBase.iOldColumnValues.Count > 0)
                {
                    ibusDocumentFile.idoBase.previous_document_file_name = ApplicationWrapper.GetOldColumnValue(ibusDocumentFile.idoBase.iOldColumnValues["DOCUMENT_FILE_NAME"]);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void AddDocumentFileErrorMsg(int aMessageNo)
        {
            try
            {
                uMessage luMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(aMessageNo);

                if (ibusDocumentFile.errorMsgList == null)
                    ibusDocumentFile.errorMsgList = new List<uMessage>();

                ibusDocumentFile.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public string ValidateDocumentExpiryDate(entStringData3 lentStringData3)
        {
            try
            {
                string Validation = string.Empty;
                if (lentStringData3 != null)
                {
                    int configId = 0;
                    string Doc_COntatnt = lentStringData3.Data2;
                    DateTime EnteredExpiryDate = new DateTime();

                    if (!string.IsNullOrWhiteSpace(lentStringData3.Data3))
                    {
                        DateTime.TryParse(lentStringData3.Data3, out EnteredExpiryDate);
                    }

                    if (!string.IsNullOrWhiteSpace(lentStringData3.Data1))
                    {
                        if (lentStringData3.Data1 == MasterConstants.Address.ReferenceType.Employer_Registration)
                        {
                            configId = EmployerRegistrationConstants.EmployerRegistration.document_type_id;
                        }
                        else if (lentStringData3.Data1 == MasterConstants.Address.ReferenceType.Agent_Registration)
                        {
                            configId = AgentRegistrationConstants.AgentRegistration.document_type_id;
                        }
                    }

                    string Documentname = StorageService.LocalStore.GetConfigValueDescription(configId, Doc_COntatnt);

                    int intExpiryMonth = 0;

                    ///// Meli onfirmed with client about this validation

                    //DateTime EligileExpiryDate = LoadEligibleExpiryDateforDocument(configId, Doc_COntatnt,out intExpiryMonth);

                    if (EnteredExpiryDate.Date <= DateTime.Today)
                    {
                        Validation = AdminWrapper.GetMessageBasedOnMessageNo(1501); /// {0} is already expired. Please upload the latest Document.

                        Validation = string.Format(Validation, Documentname);
                        //Validation = Documentname + " document is already expired. Please upload the latest Document.";
                    }
                    //else if (EnteredExpiryDate.Date < EligileExpiryDate.Date)
                    //{
                    //    //Validation = AdminWrapper.GetMessageBasedOnMessageNo(1502); /// {0} is going to expire with in {1} months.  Please upload the latest Document.

                    //    Validation = Documentname + " document is going to expire with in "+ intExpiryMonth + " months.  Please upload the latest Document.";
                    //}
                }
                return Validation;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private static DateTime LoadEligibleExpiryDateforDocument(int configId, string Doc_COntatnt, out int intExpiryMonth)
        {
            try
            {
                string MetadatforExpiry = MasterConstants.Document.DocumentExpiryMetatdataNmae;

                string ExpiryMonth = AdminWrapper.GetMetadataValueBasedonMetadataName(configId, Doc_COntatnt, MetadatforExpiry);

                // int intExpiryMonth = 0;

                int.TryParse(ExpiryMonth, out intExpiryMonth);

                if (intExpiryMonth == 0)
                {
                    intExpiryMonth = MasterConstants.Document.DocumentExpiryDefaultMonth;
                }

                DateTime EligileExpiryDate = DateTime.Today.AddMonths(intExpiryMonth);

                return EligileExpiryDate;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SaveDocumentFileonly()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null)
                {
                    ibusDocumentFile.errorMsgList = new List<uMessage>();
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenDocumentFileonly()
        {
            try
            {
                if (ibusDocumentFile != null && ibusDocumentFile.idoBase != null)
                {
                    ibusDocumentFile.errorMsgList = new List<uMessage>();
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entByteData ViewDocumentFile()
        {
            entByteData Response = new entByteData();
            try
            {
                if (ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    Open();
                    string base64 = "";
                    if (ibusDocumentFile != null && !string.IsNullOrWhiteSpace(ibusDocumentFile.idoBase.file_content))
                    {
                        if (ibusDocumentFile.idoBase.file_content.Split(',').Count() >= 2)
                        {
                            base64 = ibusDocumentFile.idoBase.file_content.Split(',')[1];
                        }
                        else
                        {
                            base64 = ibusDocumentFile.idoBase.file_content.Split(',')[0];
                        }
                    }
                    else
                    {
                        base64 = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusDocumentFile.idoBase.dms_ref_no));
                    }
                    byte[] byteArr = Convert.FromBase64String(base64);
                    Response.ByteData = ByteString.CopyFrom(byteArr.ToArray());
                    Response.FileName = ibusDocumentFile.idoBase.document_file_name;
                    Response.ContentType = ibusDocumentFile.idoBase.document_type;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return Response;
        }

        public string OpenFileContentByDocumentFileId()
        {
            try
            {
                if (ibusDocumentFile.idoBase.document_file_id > 0)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ibusDocumentFile.idoBase.file_content;
        }
    }
}
