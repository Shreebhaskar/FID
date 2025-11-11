using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Master.Entity;
using ITGCommonServiceContract;
using Galaxy.Common;
using ApplicationServiceUtility;
using Grpc.Net.Client;

namespace ExternalServiceLogics
{
    public class PortalRegistrationLogic
    {
        #region Address

        public entAddress SavePortalAddress(entAddress aentAddress)
        {
            try
            {
                entAddress lentAddress = new entAddress();
                lentAddress = new srvMasterServiceUtility().SavePortalAddress(aentAddress);
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entAddress OpenAddress(long AddressId)
        {
            try
            {
                entAddress lentAddress = new entAddress();
                lentAddress = new srvMasterServiceUtility().OpenPortalAddress(AddressId);
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Address Cascading

        public entDDL GetIslandByProvince(entStringData aentStringData)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL = new srvMasterServiceUtility().GetIslandByProvince(aentStringData);
                return lentDDL;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entDDL GetTikinabyProvince(entStringData aentStringData)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL = new srvMasterServiceUtility().GetTikinabyProvince(aentStringData);
                return lentDDL;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entDDL GetCityorVillagebyTikina(entStringData aentStringData)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL = new srvMasterServiceUtility().GetCityorVillagebyTikina(aentStringData);
                return lentDDL;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        #endregion

        #region Document

        public entDDL LoadAllEnaledDocumentfromConfig(entLongData aConfigId)
        {
            try
            {
                entDDL lentDDL = new entDDL();
                lentDDL = new srvMasterServiceUtility().LoadAllEnaledDocumentfromConfig(aConfigId);
                return lentDDL;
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
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new srvMasterServiceUtility().SavePortalDocumentFile(aentDocumentFile);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDocumentFile OpenDocumentFile(long adocfileid)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(adocfileid);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDocumentFile DeleteDocumentFile(long adocfileid)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new srvMasterServiceUtility().DeleteDocumentFile(adocfileid);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entDocumentFile SaveAndWriteDocumentFile(entDocumentFile aentDocumentFile)
        {
            try
            {
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new srvMasterServiceUtility().SaveAndWriteDocumentFile(aentDocumentFile);
                return lentDocumentFile;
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
                entByteData lentDocumentFile = new entByteData();
                lentDocumentFile = new srvMasterServiceUtility().ViewOrDownloadDocumentFileAsByteArrayByDocumentFileId(alngDocumentFileId);
                return lentDocumentFile;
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
                entDocumentFile lentDocumentFile = new entDocumentFile();
                lentDocumentFile = new srvMasterServiceUtility().ViewOrDownloadDocumentFileAsBase64ByDocumentFileId(alngDocumentFileId);
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }






        #endregion

        #region PhotoFile

        public entPhotoFile OpenPhotoFile(long? photo_file_id)
        {
            try
            {
                entPhotoFile lentPhotoFile = new entPhotoFile();
                lentPhotoFile = new srvMasterServiceUtility().OpenPhotoFile(photo_file_id.Value);
                return lentPhotoFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entPhotoFile OpenPortalPhotoFile(long? photo_file_id)
        {
            try
            {
                entPhotoFile lentPhotoFile = new entPhotoFile();
                lentPhotoFile = new srvMasterServiceUtility().OpenPortalPhotoFile(photo_file_id.Value);
                return lentPhotoFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
        public entStringData ValidateCaptchaforLogin(string Captchaersponse)
        {
            try
            {
                entStringData lentStringData = new entStringData();
                lentStringData = new srvMasterServiceUtility().ValidateCaptchaforLogin(Captchaersponse);
                return lentStringData;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        #endregion

        public entAddress DeleteAddress(long AddressId)
        {
            try
            {
                entAddress lentAddress = new entAddress();
                lentAddress = new srvMasterServiceUtility().DeleteAddress(AddressId);
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }
    }
}
