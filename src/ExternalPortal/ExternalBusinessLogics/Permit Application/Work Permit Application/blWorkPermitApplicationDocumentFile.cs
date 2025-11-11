using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using ExternalServiceLogics;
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
    public class blWorkPermitApplicationDocumentFile
    {
        public entDocumentFile ientDocumentFile { get; set; }
        public blWorkPermitApplicationDocumentFile(entDocumentFile aentDocumentFile)
        {
            ientDocumentFile = aentDocumentFile;
        }

        public entDocumentFile OpenDocumentFile()
        {
            try
            {
                if (ientDocumentFile != null && ientDocumentFile.DocumentFileId > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ientDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(ientDocumentFile.DocumentFileId);
                }
                return ientDocumentFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal entDocumentFile SaveDocumentFile()
        {
            try
            {
                if (ientDocumentFile != null)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ientDocumentFile);
                }
                return ientDocumentFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entDocumentFile ViewDocumentFile()
        {
            try
            {
                if (ientDocumentFile != null && ientDocumentFile.DocumentFileId > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ientDocumentFile = lPortalRegistrationLogic.ViewOrDownloadDocumentFileAsBase64ByDocumentFileId(ientDocumentFile.DocumentFileId);
                }
                return ientDocumentFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal entDocumentFile SaveAndWriteDocumentFile(long alngMemberApplicationId, long alngMemberApplicationDocumentId = 0)
        {
            try
            {
                if (ientDocumentFile != null
                   && !string.IsNullOrEmpty(ientDocumentFile.FileContent) &&
                   !string.IsNullOrEmpty(ientDocumentFile.DocumentFileName))
                {

                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = null;
                    if (ientDocumentFile.DocumentFileId == 0)
                    {
                        if (string.IsNullOrEmpty(ientDocumentFile.DocumentFileName) ||
                  string.IsNullOrEmpty(ientDocumentFile.DocumentType) || string.IsNullOrEmpty(ientDocumentFile.DocumentSize))
                        {
                            return ientDocumentFile;
                        }
                    }
                    else if (ientDocumentFile.DocumentFileId > 0)
                    {
                        entDocumentFile loldentDocumentFile = new entDocumentFile();
                        blWorkPermitApplicationDocumentFile lbloldDocumentFile = new blWorkPermitApplicationDocumentFile(ientDocumentFile);
                        loldentDocumentFile = lbloldDocumentFile.OpenDocumentFile();
                        ientDocumentFile.PreviousDocumentFileName = loldentDocumentFile.DocumentFileName;

                        if (string.IsNullOrEmpty(ientDocumentFile.DocumentFileName) ||
                  string.IsNullOrEmpty(ientDocumentFile.DocumentType) || string.IsNullOrEmpty(ientDocumentFile.DocumentSize))
                        {
                            if (ientDocumentFile == null)
                                ientDocumentFile = new entDocumentFile();
                            blWorkPermitApplicationDocumentFile lblRemoveDocumentFile = new blWorkPermitApplicationDocumentFile(ientDocumentFile);
                            ientDocumentFile = lblRemoveDocumentFile.OpenDocumentFile();

                            string istrFileName = ientDocumentFile.DocumentFileName;
                            string istrFilePath = ientDocumentFile.RelativePath;
                            string istrExactPath = istrFilePath + @"\" + istrFileName;
                            if (File.Exists(istrExactPath))
                            {
                                File.Delete(istrExactPath);
                            }

                            ientDocumentFile.RelativePath = "";
                            ientDocumentFile.DocumentFileName = "";
                            ientDocumentFile.DocumentSize = "";
                            ientDocumentFile.DocumentType = "";

                            lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ientDocumentFile);
                            ientDocumentFile = lblWorkPermitApplicationDocumentFile.SaveDocumentFile();
                            return ientDocumentFile;
                        }
                    }


                    if (string.Equals(ientDocumentFile.PreviousDocumentFileName,
                        ientDocumentFile.DocumentFileName))
                    {
                        return ientDocumentFile;
                    }


                    string istrFolderName = String.Empty;
                    istrFolderName = "PermitApplicationDocuments";
                    string basePath = AdminWrapper.GetAttachmentFolderPath();
                    if (!basePath.EndsWith(@"\"))
                    {
                        basePath += "\\" + istrFolderName + "\\";
                    }

                    string FolderPath = String.Empty;
                    if (alngMemberApplicationDocumentId > 0)
                    {
                        FolderPath = Path.Join(basePath, alngMemberApplicationId.ToString(), alngMemberApplicationDocumentId.ToString());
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

                    int index = ientDocumentFile.DocumentFileName.LastIndexOf('.');
                    string fileExtn = ientDocumentFile.DocumentFileName.Substring(index, ientDocumentFile.DocumentFileName.Length - index);
                    string fileName = ientDocumentFile.DocumentFileName.Substring(0, index);
                    fileName = fileName + fileExtn;
                    int count = 1;

                Find:
                    if (File.Exists(FolderPath + "/" + fileName))
                    {

                        fileName = ientDocumentFile.DocumentFileName.Substring(0, index);
                        fileName = fileName + "_" + fileExtn;
                        fileName = ientDocumentFile.DocumentFileName.Substring(0, index) + "(" + count.ToString() + ")";
                        fileName = fileName + fileExtn;
                        count++;
                        goto Find;
                    }

                    using (FileStream fileStr = new FileStream(FolderPath + "/" + fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        string base64 = ientDocumentFile.FileContent.Split(',')[1];
                        byte[] byteArr = Convert.FromBase64String(base64);
                        fileStr.Write(byteArr, 0, byteArr.Length);
                        ientDocumentFile.DocumentFileName = fileName;
                        ientDocumentFile.RelativePath = FolderPath;
                    }

                    ientDocumentFile = new PortalRegistrationLogic().SaveAndWriteDocumentFile(ientDocumentFile);


                    
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ientDocumentFile;

        }

        internal entDocumentFile DeleteDocumentFile()
        {
            try
            {
                if (ientDocumentFile != null && ientDocumentFile.DocumentFileId > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ientDocumentFile.DocumentFileId);
                }
                return ientDocumentFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
