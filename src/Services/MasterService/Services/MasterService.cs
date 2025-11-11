using Grpc.Core;
using MasterService;
using Galaxy.SecurityServices;
using ApplicationUtility;
using Galaxy.DBUtility;
using Master.BusinessObject;
using Master.BusinessLogic;
using ITGCommonServiceContract;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Google.Protobuf.WellKnownTypes;
using Google.Protobuf;
using Microsoft.AspNetCore.Authorization;
using ITGAdminServiceContract;
using System.Data;
using Master.Entity;
using Master.BusinessLogic;
using ApplicationConstants;
using AdminUtility;
using DocumentFormat.OpenXml.Office2016.Drawing.Charts;
using Galaxy.Workflow.Runtime;
using ExternalBusinessLogics;

namespace MasterService
{
    public class MasterService : Master.Entity.MasterService.MasterServiceBase
    {
        public MasterService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region JWT Token

        [AllowAnonymous]
        public override Task<entStringData> GetJwt(entCredential aentCredentials, ServerCallContext aServerCallContext)
        {
            JWTUserData userdata = new JWTUserData
            {
                user_login_id = aentCredentials.UserLoginId,
                user_serial_id = aentCredentials.UserSerialId,
                user_code = aentCredentials.Clientcode
            };
            string gtr = JsonUtility.SerializeObject(userdata);
            entStringData lStringData = new entStringData();
            lStringData.Data = StorageService.GenerateJWT(gtr, aentCredentials.UserLoginId);
            return Task.FromResult(lStringData);
        }

        #endregion

        #region Address

        public override Task<entAddress> CreateNewAddress(Empty empty, ServerCallContext aServerCallContext)
        {
            //ApplicationWrapper.SetUserInfo();
            try
            {
                busAddress lbusAddress = new busAddress();
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.CreateNewAddress();
                return Task.FromResult(lbusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAddress> SaveAddress(entAddress aentAddress, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busAddress lbusAddress = new busAddress();
                lbusAddress.GetBus(aentAddress);
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.SaveAddress();
                DBInfo.iDBInfo.EndTransaction();
                return Task.FromResult(lbusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAddress> SavePortalAddress(entAddress aentAddress, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                //DBInfo.iDBInfo.BeginTransaction();
                busAddress lbusAddress = new busAddress();
                lbusAddress.GetBus(aentAddress);
                lbusAddress.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.SaveAddress();
                lblAddress.LoadAddressByAddressId();
                //DBInfo.iDBInfo.EndTransaction();
                return Task.FromResult(lblAddress.ibusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        public override Task<entAddress> OpenAddress(entLongData alngAddressId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busAddress lbusAddress = new busAddress();
                lbusAddress.idoBase.address_id = alngAddressId.Data;
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.LoadAddressByAddressId();
                return Task.FromResult(lblAddress.ibusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAddress> OpenPortalAddress(entLongData alngAddressId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busAddress lbusAddress = new busAddress();
                lbusAddress.idoBase.address_id = alngAddressId.Data;
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.LoadAddressByAddressId();
                return Task.FromResult(lblAddress.ibusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAddress> DeleteAddress(entLongData alngAddressId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busAddress lbusAddress = new busAddress();
                lbusAddress.idoBase.address_id = alngAddressId.Data;
                blAddress lblAddress = new blAddress(lbusAddress);
                lblAddress.DeleteAddressByAddressId();
                if (lbusAddress.errorMsgList == null || lbusAddress.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusAddress.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAddressList> GetAllAddressByAddressIds(entStringData aentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                entAddressList lentAddressList = new entAddressList();
                blAddress lblAddress = new blAddress(new busAddress());
                lentAddressList = lblAddress.GetAllAddressByAddressIds(aentStringData.Data);
                return Task.FromResult(lentAddressList);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDDLClass> GetCountryByType(entStringData aType, ServerCallContext aServerCallContext)
        {
            try
            {
                ApplicationWrapper.SetUserInfo();
                entDDLClass lDDLClass = new entDDLClass();
                busAddress lbusAddress = new busAddress();
                blAddress lblAddress = new blAddress(lbusAddress);
                if (aType != null && !string.IsNullOrEmpty(aType.Data))
                {
                    lDDLClass.LstDDLClass.AddRange(lblAddress.GetAllCountryByType(aType.Data));
                }
                else
                {
                    // Country Type Cannot be empty.
                    lblAddress.AddAddressErrorMsg(341);
                    ApplicationWrapper.Messages.SetMessages(lbusAddress, lDDLClass);
                }
                return Task.FromResult(lDDLClass);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDDLClass> GetProvinceByCountry(entStringData aCountry, ServerCallContext aServerCallContext)
        {
            try
            {
                ApplicationWrapper.SetUserInfo();
                entDDLClass lDDLClass = new entDDLClass();
                busAddress lbusAddress = new busAddress();
                blAddress lblAddress = new blAddress(lbusAddress);
                if (aCountry != null && !string.IsNullOrEmpty(aCountry.Data))
                {
                    lDDLClass.LstDDLClass.AddRange(lblAddress.GetAllProvincesByCountry(aCountry.Data));
                }
                else
                {
                    // Country Cannot be empty.
                    lblAddress.AddAddressErrorMsg(303);
                    ApplicationWrapper.Messages.SetMessages(lbusAddress, lDDLClass);
                }
                return Task.FromResult(lDDLClass);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }



        public override Task<entDDLClass> GetLocationByIsland(entStringData aIsland, ServerCallContext aServerCallContext)
        {
            try
            {
                ApplicationWrapper.SetUserInfo();
                entDDLClass lDDLClass = new entDDLClass();
                busAddress lbusAddress = new busAddress();
                blAddress lblAddress = new blAddress(lbusAddress);
                if (aIsland != null && !string.IsNullOrEmpty(aIsland.Data))
                {
                    lDDLClass.LstDDLClass.AddRange(lblAddress.GetAllLocationByIsland(aIsland.Data));
                }
                else
                {
                    // Island Cannot be empty.
                    lblAddress.AddAddressErrorMsg(305);
                    ApplicationWrapper.Messages.SetMessages(lbusAddress, lDDLClass);
                }
                return Task.FromResult(lDDLClass);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDDLClass> GetMuncipalityByLocation(entStringData aLocation, ServerCallContext aServerCallContext)
        {

            try
            {
                ApplicationWrapper.SetUserInfo();
                entDDLClass lDDLClass = new entDDLClass();
                busAddress lbusAddress = new busAddress();
                blAddress lblAddress = new blAddress(lbusAddress);
                if (aLocation != null && !string.IsNullOrEmpty(aLocation.Data))
                {
                    lDDLClass.LstDDLClass.AddRange(lblAddress.GetAllMunicipalityByLocation(aLocation.Data));
                }
                else
                {
                    // Location Cannot be empty.
                    lblAddress.AddAddressErrorMsg(306);
                    ApplicationWrapper.Messages.SetMessages(lbusAddress, lDDLClass);
                }
                return Task.FromResult(lDDLClass);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Document File

        public override Task<entDocumentFile> CreateNewDocumentFile(Empty empty, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busDocumentFile lbusDocumentFile = new busDocumentFile();
                blDocumentFile lblDocumentFile = new blDocumentFile(lbusDocumentFile);
                lblDocumentFile.CreateDocumentFile();
                return Task.FromResult(lbusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> SaveDocumentFile(entDocumentFile aentDocumentFile, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busDocumentFile lbusDocumentFile = new busDocumentFile();
                lbusDocumentFile.GetBus(aentDocumentFile);
                blDocumentFile lblDocumentFile = new blDocumentFile(lbusDocumentFile);
                lblDocumentFile.SaveDocumentFile();
                if (lbusDocumentFile.errorMsgList == null || lbusDocumentFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> SavePortalDocumentFile(entDocumentFile aentDocumentFile, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                //DBInfo.iDBInfo.BeginTransaction();
                busDocumentFile lbusDocumentFile = new busDocumentFile();
                lbusDocumentFile.GetBus(aentDocumentFile);
                blDocumentFile lblDocumentFile = new blDocumentFile(lbusDocumentFile);
                lblDocumentFile.SaveDocumentFile();
                //if (lbusDocumentFile.errorMsgList == null || lbusDocumentFile.errorMsgList.Count == 0)
                //    DBInfo.iDBInfo.EndTransaction();
                //else
                //    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> OpenDocumentFileByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.LoadDocumentFile();
                return Task.FromResult(lblDocumentFile.ibusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> OpenPortalDocumentFileByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.LoadDocumentFile();
                return Task.FromResult(lblDocumentFile.ibusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> OpenDocumentFilewithContent(entLongData alngDocumentFileId, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.OpenDocumentFilewithContent();
                return Task.FromResult(lblDocumentFile.ibusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entByteData> OpenFileContentByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                entByteData lentStringData = new entByteData();
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.Open();
                byte[] lbyte = new byte[0];
                if (!string.IsNullOrEmpty(lblDocumentFile.ibusDocumentFile.idoBase.file_content))
                {
                    string Base64String = string.Empty;
                    Base64String = lblDocumentFile.ibusDocumentFile.idoBase.file_content;
                    if (lblDocumentFile.ibusDocumentFile.idoBase.file_content.Split(',').Count() >= 2)
                    {
                        Base64String = lblDocumentFile.ibusDocumentFile.idoBase.file_content.Split(',')[1];
                    }
                    else
                    {
                        Base64String = lblDocumentFile.ibusDocumentFile.idoBase.file_content.Split(',')[0];
                    }
                    lentStringData.ByteData = ByteString.CopyFrom(Convert.FromBase64String(Base64String));
                    lentStringData.ContentType = lblDocumentFile.ibusDocumentFile.idoBase.document_type;
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFile> DeleteDocumentFileByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();

                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.DeleteDocumentFileByDocumentFileId();

                if (lblDocumentFile.ibusDocumentFile.errorMsgList == null ||
                    lblDocumentFile.ibusDocumentFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();

                return Task.FromResult(lblDocumentFile.ibusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        public override Task<entDocumentFile> ViewOrDownloadDocumentFileAsBase64ByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.ViewOrDownloadDocumentFileAsBase64ByDocumentFileId();
                return Task.FromResult(lblDocumentFile.ibusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        public override Task<entByteData> ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                entByteData lentByteData = new entByteData();
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile { idoBase = { document_file_id = alngDocumentFileId.Data } });
                lblDocumentFile.ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId();
                if (lblDocumentFile.ibusDocumentFile.idoBase.byte_file_content != null && lblDocumentFile.ibusDocumentFile.idoBase.byte_file_content.Length > 0)
                {
                    lentByteData = new entByteData();
                    lentByteData.ByteData = ByteString.CopyFrom(lblDocumentFile.ibusDocumentFile.idoBase.byte_file_content);
                    //lentByteData.ContentType = lblDocumentFile.ibusDocumentFile.idoBase.get_actual_file_type;
                }
                ApplicationWrapper.Messages.SetMessages(lblDocumentFile.ibusDocumentFile, lentByteData);
                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }



        public override Task<entDocumentFile> SaveAndWriteDocumentFile(entDocumentFile aentDocumentFile, ServerCallContext acontext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busDocumentFile lbusDocumentFile = new busDocumentFile();
                lbusDocumentFile.GetBus(aentDocumentFile);
                blDocumentFile lblDocumentFile = new blDocumentFile(lbusDocumentFile);
                lblDocumentFile.SaveAndWriteDocumentFile();
                if (lbusDocumentFile.errorMsgList == null || lbusDocumentFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusDocumentFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDocumentFileList> GetDocumentFileListByDocumentFileIds(entStringData aentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                entDocumentFileList lentDocumentFileList = new entDocumentFileList();
                blDocumentFile lblDocumentFile = new blDocumentFile(new busDocumentFile());
                lentDocumentFileList = lblDocumentFile.GetAllDocumentFilesByDocumentIds(aentStringData.Data);
                return Task.FromResult(lentDocumentFileList);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Document File Link

        public override Task<entDocumentFileLink> SaveDocumentFileLink(entDocumentFileLink aentDocumentFileLink, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busDocumentFileLink lbusDocumentFileLink = new busDocumentFileLink();
                lbusDocumentFileLink.GetBus(aentDocumentFileLink);
                blDocumentFileLink lblDocumentFileLink = new blDocumentFileLink(lbusDocumentFileLink);
                lblDocumentFileLink.SaveDocumentFileLink();
                DBInfo.iDBInfo.EndTransaction();
                return Task.FromResult(lbusDocumentFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        public override Task<entDocumentFileLink> LoadDocumentFileLinkByDocumentFileLinkId(entLongData alngDocumentFileLinkId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busDocumentFileLink lbusDocumentFileLink = new busDocumentFileLink();
                lbusDocumentFileLink.idoBase.document_file_link_id = alngDocumentFileLinkId.Data;
                blDocumentFileLink lblDocumentFileLink = new blDocumentFileLink(lbusDocumentFileLink);
                lblDocumentFileLink.LoadDocumentFileLinkByDocumentFileLinkId();
                return Task.FromResult(lbusDocumentFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        public override Task<entDocumentFileLink> LoadDocumentFileLinkByDocumentFileId(entLongData alngDocumentFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busDocumentFileLink lbusDocumentFileLink = new busDocumentFileLink();
                lbusDocumentFileLink.idoBase.document_file_id = alngDocumentFileId.Data;
                blDocumentFileLink lblDocumentFileLink = new blDocumentFileLink(lbusDocumentFileLink);
                lblDocumentFileLink.LoadDocumentFileLinkByDocumentFileId();
                return Task.FromResult(lbusDocumentFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        #endregion

        #region Photo File

        public override Task<entPhotoFile> CreateNewPhotoFile(Empty empty, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPhotoFile lbusPhotoFile = new busPhotoFile();
                blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
                lblPhotoFile.CreatePhotoFile();
                return Task.FromResult(lbusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFile> SavePhotoFile(entPhotoFile aentPhotoFile, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busPhotoFile lbusPhotoFile = new busPhotoFile();
                lbusPhotoFile.GetBus(aentPhotoFile);
                blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
                lblPhotoFile.SavePhotoFile();
                if (lbusPhotoFile.errorMsgList == null || lbusPhotoFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFile> SavePortalPhotoFile(entPhotoFile aentPhotoFile, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busPhotoFile lbusPhotoFile = new busPhotoFile();
                lbusPhotoFile.GetBus(aentPhotoFile);
                blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
                lblPhotoFile.SavePhotoFile();
                if (lbusPhotoFile.errorMsgList == null || lbusPhotoFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFile> OpenPhotoFileByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                blPhotoFile lblPhotoFile = new blPhotoFile(new busPhotoFile { idoBase = { photo_file_id = alngPhotoFileId.Data } });
                lblPhotoFile.LoadPhotoFile();
                return Task.FromResult(lblPhotoFile.ibusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFile> OpenPortalPhotoFileByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        {
            busPhotoFile lbusPhotoFile = new busPhotoFile();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusPhotoFile.idoBase.photo_file_id = alngPhotoFileId.Data;
                blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
                lblPhotoFile.LoadPhotoFile();
                return Task.FromResult(lblPhotoFile.ibusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFile> DeletePhotoFileByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                blPhotoFile lblPhotoFile = new blPhotoFile(new busPhotoFile { idoBase = { photo_file_id = alngPhotoFileId.Data } });
                lblPhotoFile.DeletePhotoFileByPhotoFileId();
                if (lblPhotoFile.ibusPhotoFile.errorMsgList == null || lblPhotoFile.ibusPhotoFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lblPhotoFile.ibusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }



        //public override Task<entPhotoFile> ViewOrDownloadPhotoFileAsBase64ByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        busPhotoFile lbusPhotoFile = new busPhotoFile();
        //        lbusPhotoFile.idoBase.photo_file_id = alngPhotoFileId.Data;
        //        blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
        //        lblPhotoFile.ViewOrDownloadPhotoFileAsBase64ByPhotoFileId();
        //        return Task.FromResult(lbusPhotoFile.GetProto());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex.ReThrowException();
        //    }
        //}

        //public override Task<entByteData> ViewOrDownloadPhotoFileAsByteArrayByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        entByteData lentByteData = new entByteData();
        //        busPhotoFile lbusPhotoFile = new busPhotoFile();
        //        lbusPhotoFile.idoBase.photo_file_id = alngPhotoFileId.Data;
        //        blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
        //        lblPhotoFile.ViewOrDownloadPhotoFileAsByteArrayByPhotoFileId();
        //        if (lbusPhotoFile.idoBase.byte_file_content != null && lbusPhotoFile.idoBase.byte_file_content.Length > 0)
        //        {
        //            lentByteData = new entByteData();
        //            lentByteData.ByteData = ByteString.CopyFrom(lbusPhotoFile.idoBase.byte_file_content.ToArray());
        //            lentByteData.ContentType = lbusPhotoFile.idoBase.get_actual_file_type;
        //        }

        //        ApplicationWrapper.Messages.SetMessages(lbusPhotoFile, lentByteData);
        //        return Task.FromResult(lentByteData);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex.ReThrowException();
        //    }
        //}

        public override Task<entPhotoFile> SaveAndWritePhotoFile(entPhotoFile aentPhotoFile, ServerCallContext acontext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busPhotoFile lbusPhotoFile = new busPhotoFile();
                lbusPhotoFile.GetBus(aentPhotoFile);
                blPhotoFile lblPhotoFile = new blPhotoFile(lbusPhotoFile);
                lblPhotoFile.SaveAndWritePhotoFile();
                if (lbusPhotoFile.errorMsgList == null || lbusPhotoFile.errorMsgList.Count == 0)
                    DBInfo.iDBInfo.EndTransaction();
                else
                    DBInfo.iDBInfo.RollbackTransaction();
                return Task.FromResult(lbusPhotoFile.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        //public override Task<entPhotoFileList> GetPhotoFileListByPhotoFileIds(entStringData aentStringData, ServerCallContext context)
        //{
        //    ApplicationWrapper.SetUserInfo();
        //    try
        //    {
        //        entPhotoFileList lentPhotoFileList = new entPhotoFileList();
        //        blPhotoFile lblPhotoFile = new blPhotoFile(new busPhotoFile());
        //        List<busPhotoFile> lstbusPhotoFiles = lblPhotoFile.GetAllPhotoFilesByPhotoIds(aentStringData.Data);
        //        lentPhotoFileList = lblPhotoFile.ibusPhotoFile.GetentPhotoFileList(lstbusPhotoFiles);
        //        ApplicationWrapper.Messages.SetMessages(lblPhotoFile.ibusPhotoFile, lentPhotoFileList);
        //        return Task.FromResult(lentPhotoFileList);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex.ReThrowException();
        //    }
        //}




        #endregion

        #region Photo File Link

        public override Task<entPhotoFileLink> SavePhotoFileLink(entPhotoFileLink aentPhotoFileLink, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                DBInfo.iDBInfo.BeginTransaction();
                busPhotoFileLink lbusPhotoFileLink = new busPhotoFileLink();
                lbusPhotoFileLink.GetBus(aentPhotoFileLink);
                blPhotoFileLink lblPhotoFileLink = new blPhotoFileLink(lbusPhotoFileLink);
                lblPhotoFileLink.SavePhotoFileLink();
                DBInfo.iDBInfo.EndTransaction();
                return Task.FromResult(lbusPhotoFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entPhotoFileLink> LoadPhotoFileLinkByPhotoFileLinkId(entLongData alngPhotoFileLinkId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPhotoFileLink lbusPhotoFileLink = new busPhotoFileLink();
                lbusPhotoFileLink.idoBase.photo_file_link_id = alngPhotoFileLinkId.Data;
                blPhotoFileLink lblPhotoFileLink = new blPhotoFileLink(lbusPhotoFileLink);
                lblPhotoFileLink.LoadPhotoFileLinkByPhotoFileLinkId();
                return Task.FromResult(lbusPhotoFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        public override Task<entPhotoFileLink> LoadPhotoFileLinkByPhotoFileId(entLongData alngPhotoFileId, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {
                busPhotoFileLink lbusPhotoFileLink = new busPhotoFileLink();
                lbusPhotoFileLink.idoBase.photo_file_id = alngPhotoFileId.Data;
                blPhotoFileLink lblPhotoFileLink = new blPhotoFileLink(lbusPhotoFileLink);
                lblPhotoFileLink.LoadPhotoFileLinkByPhotoFileId();
                return Task.FromResult(lbusPhotoFileLink.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        #endregion

        public override Task<entDDL> GetIslandByProvince(entStringData request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                List<entDDLClass> lentDDLClass = new List<entDDLClass>();
                blAddress lblAddress = new blAddress(new busAddress());
                lentDDLClass = lblAddress.GetAllIslandByProvince(request.Data);
                lentDDL.Key = "DDLIsland";
                lentDDL.Value.AddRange(lentDDLClass);

                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        public override Task<entDDL> GetTikinabyProvince(entStringData request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                List<entDDLClass> lentDDLClass = new List<entDDLClass>();
                blAddress lblAddress = new blAddress(new busAddress());
                lentDDLClass = lblAddress.GetAllTIkinaByProvince(request.Data);
                lentDDL.Key = "DDLTikina";
                lentDDL.Value.AddRange(lentDDLClass);

                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        public override Task<entDDL> GetCityorVillagebyTikina(entStringData request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                List<entDDLClass> lentDDLClass = new List<entDDLClass>();
                blAddress lblAddress = new blAddress(new busAddress());
                lentDDLClass = lblAddress.GetAllCity_VillagebyTikina(request.Data);
                lentDDL.Key = "DDLCity_Village";
                lentDDL.Value.AddRange(lentDDLClass);

                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entDDL> LoadAllEnaledDocumentfromConfig(entLongData request, ServerCallContext context)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                if (request != null && request.Data > 0)
                {
                    lentDDL = MasterUtility.LoadAllEnaledDocumentfromConfig(request.Data);
                }

                return Task.FromResult(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entStringData3> GetDataFromURLforOTPandPassword(entStringData3 request, ServerCallContext context)
        {
            try
            {
                entStringData3 lDecodedString = new entStringData3();
                if (request != null)
                {
                    lDecodedString = MasterUtility.GetDataFromURLforOTPandPassword(request);
                }
                return Task.FromResult(lDecodedString);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entStringData> ValidateDocumentExpiryDate(entStringData3 request, ServerCallContext context)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                if (request != null)
                {
                    blDocumentFile lblDoc = new blDocumentFile(new busDocumentFile());
                    lentStringData.Data = lblDoc.ValidateDocumentExpiryDate(request);
                }
                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entStringData> ValidateCaptchawhileLogin(entStringData request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (request != null && !string.IsNullOrWhiteSpace(request.Data))
                {
                    lentStringData.Data = MasterUtility.ValidateGoogleCaptcha(request.Data);
                }
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        #region LoadAllMProvince
        public override Task<entDDL> LoadAllMProvince(entLongData request, ServerCallContext context)
        {
            entDDL lentDDL = new entDDL();
            busMProvince lbusMProvince = new busMProvince();
            try
            {
                blMProvince lblMProvince = new blMProvince(lbusMProvince, context);
                lentDDL = lblMProvince.LoadAllMProvince();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDL);
        }

        #endregion

        #region LoadAllMIslandswithProvince
        public override Task<entIslanddetailsList> LoadAllMIslandswithProvince(entLongData request, ServerCallContext context)
        {
            entIslanddetailsList lentIslanddetailsList = new entIslanddetailsList();


            try
            {
                DataSet dtSet = dlBase.SelectSP(MasterConstants.Const_SP_Names.App_SP_loadAllIslandandbasedonProvince,
                           new string[] { "@PROVINCE_ID" },
                       new object[] { request.Data });
                if (dtSet != null && dtSet.Tables != null && dtSet.Tables.Count > 0 && dtSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dtSet.Tables[0].Rows)
                    {
                        entIslanddetails lentDDL = new entIslanddetails();
                        if (dr["M_PROVINCE_ID"] != DBNull.Value)
                        {
                            lentDDL.ProvinceId = Convert.ToInt32(dr["M_PROVINCE_ID"]);
                        }
                        if (dr["M_ISLAND_ID"] != DBNull.Value)
                        {
                            lentDDL.IslandId = Convert.ToInt32(dr["M_ISLAND_ID"]);
                        }

                        if (dr["PROVINCE_NAME"] != DBNull.Value)
                        {
                            lentDDL.ProvinceName = Convert.ToString(dr["PROVINCE_NAME"]);
                        }
                        if (dr["ISLAND_NAME"] != DBNull.Value)
                        {
                            lentDDL.IslandName = Convert.ToString(dr["ISLAND_NAME"]);
                        }

                        lentIslanddetailsList.PlistentIslanddetails.Add(lentDDL);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentIslanddetailsList);

        }
        #endregion

        public override Task<entDDL> LoadAllMVillageAddress(entLongData request, ServerCallContext context)
        {
            entDDL lentDDL = new entDDL();
            busMVillage lbusMVillage = new busMVillage();
            try
            {
                blMVillage lblMVillage = new blMVillage(lbusMVillage, context);
                lentDDL = lblMVillage.LoadAllMVillage(request.Data);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDL);
        }

        public override Task<entTikinadetailsList> LoadTikinaDetailsbasedonProvinceIslandAddress(entLongData1 request, ServerCallContext context)
        {
            entTikinadetailsList lentTikinadetailsList = new entTikinadetailsList();
            try
            {
                DataSet dtSet = dlBase.SelectSP(MasterConstants.Const_SP_Names.App_SP_loadTikinabasedonProvinveIsland,
                       new string[] { "@PROVINCE_ID", "@ISLAND_ID" },
                   new object[] { request.Data1, request.Data2 });
                if (dtSet != null && dtSet.Tables != null && dtSet.Tables.Count > 0 && dtSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dtSet.Tables[0].Rows)
                    {
                        entTikinadetails lentDDL = new entTikinadetails();
                        if (dr["M_PROVINCE_ID"] != DBNull.Value)
                        {
                            lentDDL.ProvinceId = Convert.ToInt32(dr["M_PROVINCE_ID"]);
                        }
                        if (dr["M_ISLAND_ID"] != DBNull.Value)
                        {
                            lentDDL.IslandId = Convert.ToInt32(dr["M_ISLAND_ID"]);
                        }
                        if (dr["M_TIKINA_ID"] != DBNull.Value)
                        {
                            lentDDL.TikinaId = Convert.ToInt32(dr["M_TIKINA_ID"]);
                        }
                        if (dr["PROVINCE_NAME"] != DBNull.Value)
                        {
                            lentDDL.ProvinceName = Convert.ToString(dr["PROVINCE_NAME"]);
                        }
                        if (dr["ISLAND_NAME"] != DBNull.Value)
                        {
                            lentDDL.IslandName = Convert.ToString(dr["ISLAND_NAME"]);
                        }
                        if (dr["TIKINA_NAME"] != DBNull.Value)
                        {
                            lentDDL.TikinaName = Convert.ToString(dr["TIKINA_NAME"]);
                        }
                        lentTikinadetailsList.PlistentTikinadetails.Add(lentDDL);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentTikinadetailsList);
        }

        [AllowAnonymous]
        public override Task<entByteData> ViewDocumentFile(entLongData lngDocumentfileid, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (lngDocumentfileid.Data > 0)
                {
                    busDocumentFile lbusDocumentFile = new busDocumentFile();
                    lbusDocumentFile.idoBase.document_file_id = lngDocumentfileid.Data;
                    blDocumentFile lblDocumentFile = new blDocumentFile(lbusDocumentFile);
                    lentByteData = lblDocumentFile.ViewDocumentFile();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        [AllowAnonymous]
        public override Task<entStringData> CheckService(Empty lEmpty, ServerCallContext aServerCallContext)
        {
            ApplicationWrapper.SetUserInfo();
            try
            {

                entStringData lentStringData = new entStringData();
                lentStringData.Data = "Success";

                return Task.FromResult(lentStringData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }


        [AllowAnonymous]
        public override Task<entDDLData> GetDivisionInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {

                entDDL lentDDL = new entDDL();
                busMVillage lbusMVillage = new busMVillage();
                blAddress lblAddress = new blAddress(new busAddress());
                DataSet ldateSet = new DataSet();
                ldateSet = lblAddress.LoadMasterAddress();
                if (ldateSet?.Tables?[0]?.Rows?.Count > 0)
                {
                    lentDDL = lblAddress.LoadDivision(ldateSet.Tables[0]);
                }
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        [AllowAnonymous]
        public override Task<entDDLData> GetProvinceInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {

                entDDL lentDDL = new entDDL();
                blAddress lblAddress = new blAddress(new busAddress());
                DataSet ldateSet = new DataSet();
                ldateSet = lblAddress.LoadMasterAddress();
                if (ldateSet?.Tables?[0]?.Rows?.Count > 0)
                {
                    lentDDL = lblAddress.LoadProvince(ldateSet.Tables[1]);
                }
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        [AllowAnonymous]
        public override Task<entDDLData> GetTikinaInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {

                entDDL lentDDL = new entDDL();
                blAddress lblAddress = new blAddress(new busAddress());
                DataSet ldateSet = new DataSet();
                ldateSet = lblAddress.LoadMasterAddress();
                if (ldateSet?.Tables?[0]?.Rows?.Count > 0)
                {
                    lentDDL = lblAddress.LoadTikina(ldateSet.Tables[2]);
                }
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        [AllowAnonymous]
        public override Task<entDDLData> GetCityInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                entDDL lentDDL = new entDDL();
                blAddress lblAddress = new blAddress(new busAddress());
                DataSet ldateSet = new DataSet();
                ldateSet = lblAddress.LoadMasterAddress();
                if (ldateSet?.Tables?[0]?.Rows?.Count > 0)
                {
                    lentDDL = lblAddress.LoadVillage(ldateSet.Tables[3]);
                }
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);

        }

        #region Compute TAT
        public override Task<entStringData3> ComputeTat(entLongData aworkflowid, ServerCallContext aServerCallContext)
        {
            entStringData3 lentStringData3 = new entStringData3();
            ApplicationWrapper.SetUserInfo();
            try
            {
                if (aworkflowid.Data > 0)
                {
                    busWorkflow lbusWorkflow = new busWorkflow();
                    lbusWorkflow.idoBase.workflow_id = aworkflowid.Data;
                    lbusWorkflow.idoBase.workflow_id = aworkflowid.Data;
                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                    lblWorkflow.CalculateCompletedInProgressAndRemainingTATForWorkflow(lbusWorkflow.idoBase.workflow_id);
                    lentStringData3.Data1 = Convert.ToString(lbusWorkflow.idoBase.completed_tat_days);
                    lentStringData3.Data2 = Convert.ToString(lbusWorkflow.idoBase.total_tat_days);

                    busPermitApplication lbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "WORK_FLOW_ID" }, new string[] { "=" }, new object[] { lbusWorkflow.idoBase.workflow_id }).FirstOrDefault();
                    if(lbusPermitApplication!=null)
                    {
                        lbusPermitApplication.idoBase.completed_tat = lentStringData3.Data1;
                        lbusPermitApplication.idoBase.total_tat = lentStringData3.Data2;
                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                        lblPermitApplication.Save();
                    }

                }
                else
                {
                    lentStringData3.Data1 = "0";
                    lentStringData3.Data2 = "0";
                }

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentStringData3);
        }
        #endregion


        #region Document Tool Tip


        public override Task<entDDL> GetDDLTooltipDocument(entIntData confiid, ServerCallContext context)
        {
            entDDL lentDDL = new entDDL();
            try
            {
                if(confiid.Data>0)
                {
                    int DocumentTypeid=confiid.Data;
                    lentDDL = new entDDL().GetDDLTooltipDocument("tooltip", DocumentTypeid);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return Task.FromResult(lentDDL);

        }

        #endregion

    }


}
