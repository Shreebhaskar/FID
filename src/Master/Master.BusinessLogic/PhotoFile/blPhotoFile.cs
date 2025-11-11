using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using Master.BusinessObject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


namespace Master.BusinessLogic
{
    public class blPhotoFile : blBase
    {
        public busPhotoFile ibusPhotoFile { get; private set; }
        public blPhotoFile(busPhotoFile abusPhotoFile)
            : base(abusPhotoFile)
        {
            ibusPhotoFile = abusPhotoFile;
            iDLBase = new dlBase(abusPhotoFile.idoBase);
        }

        #region New Photo File
        public void CreatePhotoFile()
        {
            try
            {
                ibusPhotoFile = new busPhotoFile();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        #endregion

        #region Save Photo File
        public override busBase BeforeSave()
        {
            if (ibusPhotoFile.idoBase.iOldColumnValues != null &&
              ibusPhotoFile.idoBase.iOldColumnValues.Count > 0)
            {
                ibusPhotoFile.idoBase.previous_photo_file_name = ApplicationWrapper.GetOldColumnValue(ibusPhotoFile.idoBase.iOldColumnValues["FILE_NAME"]);
            }
            ValidatePhotoFile();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

            return ibusPhotoFile;
        }

        public void SavePhotoFile()
        {
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null)
                {
                    ibusPhotoFile.errorMsgList = new List<uMessage>();
                    Save();
                    //InsertPhotoFileLink();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void ValidatePhotoFile()
        {
            try
            {
                if (string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_name))
                {
                    //File name Type can not be empty.
                    AddPhotoFileErrorMsg(328);
                }

                if (string.IsNullOrEmpty(ibusPhotoFile.idoBase.relative_path))
                {
                    //Relative Path can not be empty.
                    AddPhotoFileErrorMsg(329);
                }

                //if (ibusPhotoFile.idoBase.file_size == 0)
                //{
                //    //File Size can not be zero.
                //    AddPhotoFileErrorMsg(330);
                //}

                if (string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_type))
                {
                    //File Type cannot be empty.
                    AddPhotoFileErrorMsg(331);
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
            //LoadOldColumnValues();
            LoadUploadedBy();
            return base.AfterSave();
        }
        private void InsertPhotoFileLink()
        {

            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                ibusPhotoFile.idoBase.photo_file_id > 0)
                {
                    if (ibusPhotoFile.ibusPhotoFileLink == null)
                        ibusPhotoFile.ibusPhotoFileLink = new busPhotoFileLink();

                    if (ibusPhotoFile.ibusPhotoFileLink.idoBase.photo_file_id == 0)
                    {
                        ibusPhotoFile.ibusPhotoFileLink.idoBase.photo_file_id =
                       ibusPhotoFile.idoBase.photo_file_id;
                        blPhotoFileLink lblPhotoFileLink = new blPhotoFileLink(ibusPhotoFile.ibusPhotoFileLink);
                        lblPhotoFileLink.SavePhotoFileLink();

                        if (ibusPhotoFile.ibusPhotoFileLink.errorMsgList != null &&
                            ibusPhotoFile.ibusPhotoFileLink.errorMsgList.Count > 0)
                        {
                            ibusPhotoFile.errorMsgList = ibusPhotoFile.ibusPhotoFileLink.errorMsgList;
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

        #region Load Photo File
        public void LoadPhotoFile()
        {
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                    ibusPhotoFile.idoBase.photo_file_id > 0)
                {
                    Open();
                    if (!string.IsNullOrEmpty(ibusPhotoFile.idoBase.relative_path) &&
                        !string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(ibusPhotoFile.idoBase.relative_path, ibusPhotoFile.idoBase.file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            ibusPhotoFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);
                            ibusPhotoFile.idoBase.base64_file_content = string.Format("data:{0};base64,{1}", ibusPhotoFile.idoBase.file_type, Convert.ToBase64String(ibusPhotoFile.idoBase.byte_file_content));

                            if (string.IsNullOrEmpty(ibusPhotoFile.idoBase.base64_file_content))
                            {
                                //"The system is unable to find the photo file. The photo file does not exist.""
                                AddPhotoFileErrorMsg(336);
                            }
                        }
                        else
                        {
                            //"The system is unable to find the photo file. The photo file does not exist.""
                            AddPhotoFileErrorMsg(336);
                        }
                    }
                }
                else
                {
                    //Photo File Id can not be empty.
                    AddPhotoFileErrorMsg(333);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Delete Photo File

        public void DeletePhotoFileByPhotoFileId()
        {
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                    ibusPhotoFile.idoBase.photo_file_id > 0)
                {
                    LoadPhotoFile();

                    if (ibusPhotoFile.errorMsgList == null || ibusPhotoFile.errorMsgList.Count == 0)
                    {
                        bool IsPhotoFileLinkDeleted = false;

                        if (ibusPhotoFile.ibusPhotoFileLink == null)
                            ibusPhotoFile.ibusPhotoFileLink = new busPhotoFileLink();

                        IsPhotoFileLinkDeleted = new blPhotoFileLink(ibusPhotoFile.ibusPhotoFileLink).DeletePhotoFileLink();
                        if (IsPhotoFileLinkDeleted)
                        {
                            blPhotoFile lblPhotoFile = new blPhotoFile(ibusPhotoFile);
                            if (lblPhotoFile.HardDelete() >= 0)
                            {
                                DeletePhotoFileFromDirectory();
                                // Selected Photo file has been deleted successfully
                                ibusPhotoFile.infoMessge = ApplicationWrapper.GetuMessageByMessageNoForInfoMsgType(0);
                            }
                            else
                            {
                                //"The system is unable to delete the photo file. Please try again later."
                                AddPhotoFileErrorMsg(335);
                            }
                        }
                        else
                        {
                            //"The system is unable to delete the photo file. Please try again later."
                            AddPhotoFileErrorMsg(336);
                        }
                    }
                }
                else
                {
                    //Photo File Id can not be empty.
                    AddPhotoFileErrorMsg(333);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        private bool DeletePhotoFileFromDirectory()
        {
            bool IsPhotoFileDeleted = true;
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                    !string.IsNullOrEmpty(ibusPhotoFile.idoBase.relative_path) &&
                    !string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_name))
                {
                    string file_path = FileWrapper.GetPlatFormFilePath(ibusPhotoFile.idoBase.relative_path);

                    if (FileWrapper.IsDirectoryExists(file_path))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, ibusPhotoFile.idoBase.file_name);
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
                IsPhotoFileDeleted = false;
            }

            return IsPhotoFileDeleted;
        }


        #endregion

        #region Save And Write Photo File

        public void SaveAndWritePhotoFile()
        {
            try
            {

                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null)
                {
                    ibusPhotoFile.errorMsgList = new List<uMessage>();
                    SavePhotoFile();

                    if (ibusPhotoFile.errorMsgList != null && ibusPhotoFile.errorMsgList.Count > 0)
                        return;

                    string file_type = string.Empty;
                    string file_name = string.Empty;
                    string file_path = string.Empty;
                    string actual_file_path = string.Empty;

                    decimal file_size;
                    uMessage luMessage;

                    file_path = FileWrapper.GetPlatFormFilePath(ibusPhotoFile.idoBase.relative_path);

                    //if (!Directory.Exists(file_path))
                    //    Directory.CreateDirectory(file_path);

                    int index = ibusPhotoFile.idoBase.file_name.LastIndexOf('.');
                    file_type = ibusPhotoFile.idoBase.file_name.Substring(index, ibusPhotoFile.idoBase.file_name.Length - index);
                    file_name = ibusPhotoFile.idoBase.file_name.Substring(0, index);
                    file_name = file_name + file_type;

                    actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, ibusPhotoFile.idoBase.file_name);

                    int count = 1;
                Find:
                    if (FileWrapper.IsFileExists(actual_file_path))
                    {
                        file_name = ibusPhotoFile.idoBase.file_name.Substring(0, index);
                        file_name = file_name + "_" + file_type;
                        file_name = ibusPhotoFile.idoBase.file_name.Substring(0, index) + "(" + count.ToString() + ")";
                        file_name = file_name + file_type;
                        actual_file_path = FileWrapper.GetPlatFormFilePath(file_path, file_name);
                        count++;
                        goto Find;
                    }

                    //actual_file_path = Path.Join(file_path, file_name);
                    //actual_file_path = CommonUtil.GetPlatformFilePath(actual_file_path);

                    if (FileWrapper.WriteFile(file_path, file_name, ibusPhotoFile.idoBase.base64_file_content, out file_size, out luMessage))
                    {

                        ibusPhotoFile.idoBase.file_name = file_name;
                        ibusPhotoFile.idoBase.relative_path = file_path;
                        ibusPhotoFile.idoBase.file_size = file_size;
                        SavePhotoFile();
                    }
                    else
                    {
                        ibusPhotoFile.errorMsgList.Add(luMessage);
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

        #region View or Download Photo File

        public void ViewOrDownloadPhotoFileAsBase64ByPhotoFileId()
        {
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                    ibusPhotoFile.idoBase.photo_file_id > 0)
                {
                    Open();

                    if (!string.IsNullOrEmpty(ibusPhotoFile.idoBase.relative_path) &&
                        !string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(ibusPhotoFile.idoBase.relative_path, ibusPhotoFile.idoBase.file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            ibusPhotoFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);
                            ibusPhotoFile.idoBase.base64_file_content = string.Format("data:{0};base64,{1}", ibusPhotoFile.idoBase.file_type, Convert.ToBase64String(ibusPhotoFile.idoBase.byte_file_content));

                            if(string.IsNullOrEmpty(ibusPhotoFile.idoBase.base64_file_content))
                            {
                                //"The system is unable to find the photo file. The photo file does not exist.""
                                AddPhotoFileErrorMsg(336);
                            }
                        }
                        else
                        {
                            //"The system is unable to find the photo file. The photo file does not exist.""
                            AddPhotoFileErrorMsg(336);
                        }
                    }
                }
                else
                {
                    //Photo File Id can not be empty.
                    AddPhotoFileErrorMsg(333);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void ViewOrDownloadPhotoFileAsByteArrayByPhotoFileId()
        {
            try
            {
                if (ibusPhotoFile != null && ibusPhotoFile.idoBase != null &&
                    ibusPhotoFile.idoBase.photo_file_id > 0)
                {
                    List<string> ImageExtensions = new List<string> { "JPG", "JPE", "JPEG", "BMP", "GIF", "TIF", "PNG", "JFIF" };

                    Open();

                    if (!string.IsNullOrEmpty(ibusPhotoFile.idoBase.relative_path) &&
                        !string.IsNullOrEmpty(ibusPhotoFile.idoBase.file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(ibusPhotoFile.idoBase.relative_path, ibusPhotoFile.idoBase.file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            ibusPhotoFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);
                           
                            if(ibusPhotoFile.idoBase.byte_file_content == null ||
                                ibusPhotoFile.idoBase.byte_file_content.Length == 0)
                            {
                                //"The system is unable to find the photo file. The photo file does not exist.""
                                AddPhotoFileErrorMsg(336);
                            }
                        }
                        else
                        {
                            //"The system is unable to find the photo file. The photo file does not exist.""
                            AddPhotoFileErrorMsg(336);
                        }
                    }
                }
                else
                {
                    //Photo File Id can not be empty.
                    AddPhotoFileErrorMsg(333);
                }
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
            if (!string.IsNullOrEmpty(ibusPhotoFile.idoBase.modified_by))
            {
                ibusPhotoFile.idoBase.uploaded_by_fullname = AdminWrapper.GetUserFullNameByUserLoginId(ibusPhotoFile.idoBase.modified_by);
            }
        }
        private void LoadOldColumnValues()
        {
            try
            {
                
                if (ibusPhotoFile.idoBase.iOldColumnValues != null &&
              ibusPhotoFile.idoBase.iOldColumnValues.Count > 0)
                {
                    ibusPhotoFile.idoBase.previous_photo_file_name = ApplicationWrapper.GetOldColumnValue(ibusPhotoFile.idoBase.iOldColumnValues["FILE_NAME"]);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        
       

        public List<busPhotoFile> GetAllPhotoFilesByPhotoIds(string aPhotoIds)
        {
            try
            {
                List<busPhotoFile> lstPhotoFiles = new List<busPhotoFile>();
                if (!string.IsNullOrEmpty(aPhotoIds))
                {
                    DataSet ldataSet = dlBase.SelectSP(MasterConstants.SP.GetPhotoFileListByPhotoFileIds,
                        new string[] { "@PhotoFileIds" }, new object[] { aPhotoIds });
                    if (ldataSet?.Tables?[0]?.Rows?.Count > 0)
                    {
                        lstPhotoFiles = blBase.GetList<busPhotoFile>(ldataSet.Tables[0]);
                        LoadUploadedbyFullNameInPhotoFile(lstPhotoFiles);
                        LoadPhotoFileContentAsBase64(lstPhotoFiles);
                    }
                }
                else
                {
                    //Photo File Id can not be empty.
                    AddPhotoFileErrorMsg(322);                    
                }
                return lstPhotoFiles;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void LoadUploadedbyFullNameInPhotoFile(List<busPhotoFile> alstPhotoFiles)
        {
            try
            {
                if (alstPhotoFiles?.Count > 0)
                {

                    string _uploaded_by_users = string.Empty;

                    List<string> lstUploadedByUsers = alstPhotoFiles?.Select(x => x.idoBase.modified_by).ToList();

                    if (lstUploadedByUsers?.Count > 0)
                        _uploaded_by_users = string.Join(",", lstUploadedByUsers);

                    if (!string.IsNullOrEmpty(_uploaded_by_users))
                        _uploaded_by_users = _uploaded_by_users.Trim(',');

                    entUserList lstentUsers = AdminWrapper.GetListOfUserByUserLoginId(_uploaded_by_users);
                    if (lstentUsers?.IlstUser?.Count > 0)
                    {
                        foreach (busPhotoFile lbusPhotoFile in alstPhotoFiles)
                        {
                            lbusPhotoFile.idoBase.uploaded_by_fullname =
                                lstentUsers.IlstUser.Where(x => x.UserLoginId == lbusPhotoFile.idoBase.modified_by).FirstOrDefault()?.UserFullName;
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
        private void LoadPhotoFileContentAsBase64(List<busPhotoFile> alstbusPhotoFiles)
        {
            if (alstbusPhotoFiles != null && alstbusPhotoFiles.Count > 0)
            {
                foreach (busPhotoFile lbusPhotoFile in alstbusPhotoFiles)
                {
                    if (!string.IsNullOrEmpty(lbusPhotoFile.idoBase?.relative_path) &&
                   !string.IsNullOrEmpty(lbusPhotoFile.idoBase?.file_name))
                    {
                        string actual_file_path = FileWrapper.GetPlatFormFilePath(lbusPhotoFile.idoBase.relative_path, lbusPhotoFile.idoBase.file_name);

                        if (FileWrapper.IsFileExists(actual_file_path))
                        {
                            lbusPhotoFile.idoBase.byte_file_content = FileWrapper.GetFileAsByteArrayFromFilePath(actual_file_path);
                            lbusPhotoFile.idoBase.base64_file_content = string.Format("data:{0};base64,{1}", lbusPhotoFile.idoBase.file_type, Convert.ToBase64String(lbusPhotoFile.idoBase.byte_file_content));
                        }
                    }
                }
            }
        }




        public void AddPhotoFileErrorMsg(int aMessageNo)
        {
            try
            {
                uMessage luMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(aMessageNo);

                if (ibusPhotoFile.errorMsgList == null)
                    ibusPhotoFile.errorMsgList = new List<uMessage>();

                ibusPhotoFile.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
    }
}
