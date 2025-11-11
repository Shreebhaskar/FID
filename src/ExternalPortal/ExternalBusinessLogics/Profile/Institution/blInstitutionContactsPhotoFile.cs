using AdminUtility;
using ApplicationConstants;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Grpc.Core;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blInstitutionContactsPhotoFile
    {
        public entPhotoFile ientPhotoFile { get; set; }
        public blInstitutionContactsPhotoFile(entPhotoFile aentPhotoFile, ServerCallContext _ServerCallContext = null)
        {
            ientPhotoFile = aentPhotoFile;
        }


        public entPhotoFile OpenPhotoFile()
        {
            try
            {
                if (ientPhotoFile != null && ientPhotoFile.PhotoFileId > 0)
                {
                    srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                    ientPhotoFile = lsrvMasterServiceUtility.OpenPortalPhotoFile(ientPhotoFile.PhotoFileId);
                }
                return ientPhotoFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal entPhotoFile SavePhotoFile()
        {
            try
            {
                if (ientPhotoFile != null)
                {
                    srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                    ientPhotoFile = lsrvMasterServiceUtility.SavePortalPhotoFile(ientPhotoFile);
                }
                return ientPhotoFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        internal entPhotoFile SaveAndWritePhotoFile(long alngMemberApplicationId, long alngMemberApplicationPhotoId = 0)
        {
            try
            {
                if (ientPhotoFile != null
                   && !string.IsNullOrEmpty(ientPhotoFile.Base64FileContent) &&
                   !string.IsNullOrEmpty(ientPhotoFile.FileName))
                {

                    blInstitutionContactsPhotoFile lblInstitutionContactsPhotoFile = null;
                    if (ientPhotoFile.PhotoFileId == 0)
                    {
                        if (string.IsNullOrEmpty(ientPhotoFile.FileName) ||
                  string.IsNullOrEmpty(ientPhotoFile.FileType) || string.IsNullOrEmpty(ientPhotoFile.FileSize))
                        {
                            return ientPhotoFile;
                        }
                    }
                    else if (ientPhotoFile.PhotoFileId > 0)
                    {
                        entPhotoFile loldentPhotoFile = new entPhotoFile();
                        blInstitutionContactsPhotoFile llblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(ientPhotoFile);
                        loldentPhotoFile = llblInstitutionContactsPhotoFile.OpenPhotoFile();
                        ientPhotoFile.PreviousPhotoFileName = loldentPhotoFile.FileName;

                        if (string.IsNullOrEmpty(ientPhotoFile.FileName) ||
                  string.IsNullOrEmpty(ientPhotoFile.FileType) || string.IsNullOrEmpty(ientPhotoFile.FileSize))
                        {
                            if (ientPhotoFile == null)
                                ientPhotoFile = new entPhotoFile();
                            blInstitutionPhotoFile lblRemovePhotoFile = new blInstitutionPhotoFile(ientPhotoFile);
                            ientPhotoFile = lblRemovePhotoFile.OpenPhotoFile();

                            string istrFileName = ientPhotoFile.FileName;
                            string istrFilePath = ientPhotoFile.RelativePath;
                            string istrExactPath = istrFilePath + @"\" + istrFileName;
                            if (File.Exists(istrExactPath))
                            {
                                File.Delete(istrExactPath);
                            }

                            ientPhotoFile.RelativePath = "";
                            ientPhotoFile.FileName = "";
                            ientPhotoFile.FileSize = "";
                            ientPhotoFile.FileType = "";

                            lblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(ientPhotoFile);
                            ientPhotoFile = lblInstitutionContactsPhotoFile.SavePhotoFile();
                            return ientPhotoFile;
                        }
                    }


                    if (string.Equals(ientPhotoFile.PreviousPhotoFileName,
                        ientPhotoFile.FileName))
                    {
                        return ientPhotoFile;
                    }


                    string istrFolderName = String.Empty;
                    istrFolderName = "InstitutionContactDocument";
                    string basePath = AdminWrapper.GetAttachmentFolderPath();
                    if (!basePath.EndsWith(@"\"))
                    {
                        basePath += "\\" + istrFolderName + "\\";
                    }
                    basePath = CommonUtil.GetPlatformFilePath(basePath);
                    string FolderPath = String.Empty;
                    if (alngMemberApplicationPhotoId > 0)
                    {
                        FolderPath = Path.Join(basePath, alngMemberApplicationId.ToString(), alngMemberApplicationPhotoId.ToString());
                    }
                    else
                    {
                        FolderPath = Path.Join(basePath, alngMemberApplicationId.ToString());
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


                    int index = ientPhotoFile.FileName.LastIndexOf('.');
                    string fileExtn = ientPhotoFile.FileName.Substring(index, ientPhotoFile.FileName.Length - index);
                    string fileName = ientPhotoFile.FileName.Substring(0, index);
                    fileName = fileName + fileExtn;
                    int count = 1;

                Find:
                    if (File.Exists( FolderPath + "/" + fileName))
                    {

                        fileName = ientPhotoFile.FileName.Substring(0, index);
                        fileName = fileName + "_" + fileExtn;
                        fileName = ientPhotoFile.FileName.Substring(0, index) + "(" + count.ToString() + ")";
                        fileName = fileName + fileExtn;
                        count++;
                        goto Find;
                    }



                    using (FileStream fileStr = new FileStream(FolderPath + "/" + fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        string base64 = ientPhotoFile.Base64FileContent.Split(',')[1];
                        byte[] byteArr = Convert.FromBase64String(base64);
                        fileStr.Write(byteArr, 0, byteArr.Length);
                        ientPhotoFile.FileName = fileName;
                        ientPhotoFile.RelativePath = FolderPath;
                        ientPhotoFile.IsNewFile = MasterConstants.YesConst;
                    }


                    if (ientPhotoFile.PhotoFileId > 0)
                    {
                        entPhotoFile lentPhotoFile = new entPhotoFile();
                        lentPhotoFile.PhotoFileId = ientPhotoFile.PhotoFileId;
                        lblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(lentPhotoFile);
                        lentPhotoFile = lblInstitutionContactsPhotoFile.OpenPhotoFile();
                        ientPhotoFile.UpdateSeq = lentPhotoFile.UpdateSeq;
                    }

                    string itmpFileContent = ientPhotoFile.Base64FileContent;
                    ientPhotoFile.RelativePath = CommonUtil.GetPlatformFilePath(ientPhotoFile.RelativePath);
                    lblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(ientPhotoFile);
                    ientPhotoFile = lblInstitutionContactsPhotoFile.SavePhotoFile();
                    ientPhotoFile.Base64FileContent = itmpFileContent;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ientPhotoFile;

        }

        internal entPhotoFile DeletePhotoFile()
        {
            try
            {
                if (ientPhotoFile != null && ientPhotoFile.PhotoFileId > 0)
                {
                    srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                    ientPhotoFile = lsrvMasterServiceUtility.DeletePhotoFile(ientPhotoFile.PhotoFileId);
                }
                return ientPhotoFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
