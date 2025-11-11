using Galaxy.APIUtility;
using Galaxy.Common;
using Grpc.Net.Client;
using Google.Protobuf.WellKnownTypes;
using Galaxy.SecurityServices;
using Master.Entity;
using System;
using ITGCommonServiceContract;
using ITGAdminServiceContract;
//using Galaxy.Workflow.Runtime;
using Newtonsoft.Json;
using Galaxy.Workflow.Runtime;
using System.Security.Policy;
using IBMSIntegrationEntity;
using ApplicationEntity;
using BiReportEntityService;

namespace ApplicationServiceUtility
{
    public class srvMasterServiceUtility
    {

        private gRPCMetadata gRPCMetadata;
        private MasterService.MasterServiceClient? _master_service_client = null;
        private IBMSIntegrationService.IBMSIntegrationServiceClient? _ibmsintegration_service_client = null;

        public srvMasterServiceUtility()
        {
            try
            {
                string token = Galaxy.SecurityServices.JsonToken.Instance.CurrentUserToken;
                gRPCMetadata = new gRPCMetadata(token);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #region Address
        public entDDLClass GetCountryByAddressType(entStringData aAddressType)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDLClass lentDDLClass = _master_service_client.GetCountryByType
                        (aAddressType, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDDLClass GetProvinceByCountry(entStringData aCountry)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDLClass lentDDLClass = _master_service_client.GetProvinceByCountry(aCountry, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        //public entDDLClass GetAddressTypeByResidingAt(entStringData aResidingAt)
        //{
        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
        //        {
        //            _master_service_client = new MasterService.MasterServiceClient(channel1);
        //            entDDLClass lentDDLClass = _master_service_client.GetAddressTypeByResidingAt(aResidingAt, gRPCMetadata.metadata);
        //            return lentDDLClass;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}
        public entDDL GetIslandByProvince(entStringData aProvince)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDL lentDDLClass = _master_service_client.GetIslandByProvince(aProvince, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDDL GetTikinabyProvince(entStringData aProvince)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDL lentDDLClass = _master_service_client.GetTikinabyProvince(aProvince, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDDL GetCityorVillagebyTikina(entStringData aProvince)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDL lentDDLClass = _master_service_client.GetCityorVillagebyTikina(aProvince, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDDL LoadAllEnaledDocumentfromConfig(entLongData aConfigId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDL lentDDLClass = _master_service_client.LoadAllEnaledDocumentfromConfig(aConfigId, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDDLClass GetLocationByIsland(entStringData aIsland)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDLClass lentDDLClass = _master_service_client.GetLocationByIsland(aIsland, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDDLClass GetMuncipalityByLocation(entStringData aLocation)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDDLClass lentDDLClass = _master_service_client.GetMuncipalityByLocation(aLocation, gRPCMetadata.metadata);
                    return lentDDLClass;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entAddress CreateNewAddress()
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    Empty empty = new Empty();
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = _master_service_client.CreateNewAddress(empty, gRPCMetadata.metadata);
                    return lentAddress;
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entAddress SaveAddress(entAddress aentAddress)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentAddress = _master_service_client.SaveAddress(aentAddress, gRPCMetadata.metadata);
                    return aentAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }
        public entAddress SavePortalAddress(entAddress aentAddress)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentAddress = _master_service_client.SavePortalAddress(aentAddress, gRPCMetadata.metadata);
                    return aentAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }
        public entAddress OpenAddress(long alngAddressId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = alngAddressId;
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = _master_service_client.OpenAddress(lentLongData, gRPCMetadata.metadata);
                    return lentAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entAddress OpenPortalAddress(long alngAddressId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = alngAddressId;
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = _master_service_client.OpenPortalAddress(lentLongData, gRPCMetadata.metadata);
                    return lentAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entAddress DeleteAddress(long AddressId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = AddressId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = _master_service_client.DeleteAddress(lentLongData, gRPCMetadata.metadata);
                    return lentAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entAddressList GetAllAddressesByAddressIds(string aAddressIds)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entStringData lentStringData = new entStringData() { Data = aAddressIds };
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entAddressList lentAddressList = _master_service_client.GetAllAddressByAddressIds(lentStringData, gRPCMetadata.metadata);
                    return lentAddressList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Document File
        public entDocumentFile CreateNewDocumentFile()
        {

            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.CreateNewDocumentFile(new Empty(), gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDocumentFile SaveDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentDocumentFile = _master_service_client.SaveDocumentFile(aentDocumentFile, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return aentDocumentFile;
        }
        public entDocumentFile SavePortalDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentDocumentFile = _master_service_client.SavePortalDocumentFile(aentDocumentFile, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return aentDocumentFile;
        }
        public entDocumentFile SaveAndWriteDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentDocumentFile = _master_service_client.SaveAndWriteDocumentFile(aentDocumentFile, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
            return aentDocumentFile;
        }
        public entDocumentFile OpenDocumentFile(long aDocumentFileId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = aDocumentFileId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.OpenDocumentFileByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entDocumentFile OpenDocumentFileWithContent(long aDocumentFileId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = aDocumentFileId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.OpenDocumentFilewithContent(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entDocumentFile OpenPortalDocumentFile(long aDocumentFileId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = aDocumentFileId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.OpenPortalDocumentFileByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entByteData OpenPortalFileContent(long aDocumentFileId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = aDocumentFileId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entByteData lentStringData = _master_service_client.OpenFileContentByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentStringData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDocumentFile DeleteDocumentFile(long aDocumentFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = aDocumentFileId;
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.DeleteDocumentFileByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entByteData ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId(long alngDocumentFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = alngDocumentFileId;
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entByteData lentByteData = _master_service_client.ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentByteData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDocumentFile ViewOrDownloadDocumentFileAsBase64ByDocumentFileId(long alngDocumentFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = alngDocumentFileId;
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFile lentDocumentFile = _master_service_client.ViewOrDownloadDocumentFileAsBase64ByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entDocumentFileList GetAllDocumentFilesByDocumentFileIds(string aDocumentFileIds)
        {

            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entStringData lentStringData = new entStringData() { Data = aDocumentFileIds };
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFileList lentDocumentFileList = _master_service_client.GetDocumentFileListByDocumentFileIds(lentStringData, gRPCMetadata.metadata);
                    return lentDocumentFileList;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }
        #endregion

        #region DocumentFileLink
        public entDocumentFileLink SaveDocumentFileLink(entDocumentFileLink aentDocumentFileLink)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    aentDocumentFileLink = _master_service_client.SaveDocumentFileLink(aentDocumentFileLink, gRPCMetadata.metadata);
                    return aentDocumentFileLink;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }
        public entDocumentFileLink LoadDocumentFileLinkByDocumentFileId(long alngDocumentFileId)
        {
            try
            {
                entLongData lentLongData = new entLongData();
                lentLongData.Data = alngDocumentFileId;
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    entDocumentFileLink lentDocumentFileLink = _master_service_client.LoadDocumentFileLinkByDocumentFileId(lentLongData, gRPCMetadata.metadata);
                    return lentDocumentFileLink;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }



        #endregion

        #region Photo File

        public entPhotoFile SavePhotoFile(entPhotoFile aentPhotoFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    aentPhotoFile = client1.SavePhotoFile(aentPhotoFile, gRPCMetadata.metadata);
                    return aentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entPhotoFile SavePortalPhotoFile(entPhotoFile aentPhotoFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    aentPhotoFile = client1.SavePortalPhotoFile(aentPhotoFile, gRPCMetadata.metadata);
                    return aentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entPhotoFile SaveAndWritePhotoFile(entPhotoFile aentPhotoFile)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    aentPhotoFile = client1.SaveAndWritePhotoFile(aentPhotoFile, gRPCMetadata.metadata);
                    return aentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entPhotoFile OpenPhotoFile(long aPhotoFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = aPhotoFileId;
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    entPhotoFile lentPhotoFile = client1.OpenPhotoFileByPhotoFileId(lentLongData, gRPCMetadata.metadata);
                    return lentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entPhotoFile OpenPortalPhotoFile(long aPhotoFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = aPhotoFileId;
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    entPhotoFile lentPhotoFile = client1.OpenPortalPhotoFileByPhotoFileId(lentLongData, gRPCMetadata.metadata);
                    return lentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entPhotoFile DeletePhotoFile(long aPhotoFileId)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entLongData lentLongData = new entLongData();
                    lentLongData.Data = aPhotoFileId;
                    MasterService.MasterServiceClient client1 = new MasterService.MasterServiceClient(channel1);
                    entPhotoFile lentPhotoFile = client1.DeletePhotoFileByPhotoFileId(lentLongData, gRPCMetadata.metadata);
                    return lentPhotoFile;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        //public entPhotoFile ViewOrDownloadPhotoFileAsBase64ByPhotoFileId(long alngPhotoFileId)
        //{
        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
        //        {
        //            entLongData lentLongData = new entLongData();
        //            lentLongData.Data = alngPhotoFileId;
        //            _master_service_client = new MasterService.MasterServiceClient(channel1);
        //            entPhotoFile lentPhotoFile = _master_service_client.ViewOrDownloadPhotoFileAsBase64ByPhotoFileId(lentLongData, gRPCMetadata.metadata);
        //            return lentPhotoFile;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}
        //public entByteData ViewOrDownloadPhotoFileAsByteArrayByPhotoFileId(long alngPhotoFileId)
        //{
        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
        //        {
        //            entLongData lentLongData = new entLongData();
        //            lentLongData.Data = alngPhotoFileId;
        //            _master_service_client = new MasterService.MasterServiceClient(channel1);
        //            entByteData lentByteData = _master_service_client.ViewOrDownloadPhotoFileAsByteArrayByPhotoFileId(lentLongData, gRPCMetadata.metadata);
        //            return lentByteData;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}

        //public entPhotoFileList GetAllPhotoFilesByPhotoFileIds(string alstPhotoIds)
        //{

        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
        //        {
        //            entStringData lentStringData = new entStringData() { Data = alstPhotoIds };
        //            _master_service_client = new MasterService.MasterServiceClient(channel1);
        //            entPhotoFileList lentPhotoFileList = _master_service_client.GetPhotoFileListByPhotoFileIds(lentStringData, gRPCMetadata.metadata);
        //            return lentPhotoFileList;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}


        #endregion


        //public busWorkflowElementStep AssignWorkflowstepToUser(busWorkflowParams lbusWorkflowParams)
        //{
        //    try
        //    {
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("WorkflowService");
        //        {
        //           Galaxy.Workflow.Entity.entWorkflowParams lentWorkflowParams = new Galaxy.Workflow.Entity.entWorkflowParams();
        //            lentWorkflowParams.WorkflowId = lbusWorkflowParams.workflow_id;
        //            lentWorkflowParams.WorkflowStepId = lbusWorkflowParams.workflow_step_id;
        //            lentWorkflowParams.AssignToUserLoginId = lbusWorkflowParams.assign_to_user_login_id;
        //            var _master_service_client = new Galaxy.Workflow.Entity.WorkflowService.WorkflowServiceClient(channel1);
        //           var e = _master_service_client.ReAssignWorkflowElementStep(lentWorkflowParams, gRPCMetadata.metadata);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //    return new busWorkflowElementStep();
        //}

        #region

        public entStringData ValidateCaptchaforLogin(string response)
        {
            try
            {
                entStringData llentStringData = new entStringData();
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entStringData lentStringData = new entStringData() { Data = response };
                    _master_service_client = new MasterService.MasterServiceClient(channel1);
                    llentStringData = _master_service_client.ValidateCaptchawhileLogin(lentStringData, gRPCMetadata.metadata);
                    return llentStringData;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }


        //public entDocumentFile SaveOfflinePaymentTransactionDocument(entDocumentFile aentDocumentFile)
        //{
        //    entDocumentFile lentDocumentFile = new entDocumentFile();
        //    try
        //    {              
        //        using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
        //        {
        //            _master_service_client = new MasterService.MasterServiceClient(channel1);
        //            lentDocumentFile = _master_service_client.SaveDocumentFile(aentDocumentFile, gRPCMetadata.metadata);
        //            return lentDocumentFile;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }
        //}


        #endregion



        #region Document Tool Tip

        public entDDL GetDocumentTooltipFromMetaData(int aconfigid)
        {
            try
            {
                using GrpcChannel channel1 = gRPCChannel.GetChannel("MasterService");
                {
                    entDDL lentDDL = new entDDL();
                    if (aconfigid>0)
                    {
                        entIntData lentIntData = new entIntData();
                        lentIntData.Data=aconfigid;
                        _master_service_client = new MasterService.MasterServiceClient(channel1);
                        lentDDL = _master_service_client.GetDDLTooltipDocument(lentIntData, gRPCMetadata.metadata);
                       
                    }
                    return lentDDL;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion


        #region Bi Report Service

        public  entReportResponse GenerateBiReports(entReportRequest request)
        {
            try
            {
                using GrpcChannel channel = gRPCChannel.GetChannel("BiReportService");
                {
                    ReportServerService.ReportServerServiceClient client = new ReportServerService.ReportServerServiceClient(channel);
                    entReportResponse response =  client.GenerateReport(request, gRPCMetadata.metadata);
                    return response;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion


    }
}
