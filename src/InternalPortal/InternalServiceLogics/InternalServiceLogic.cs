using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Master.Entity;
using ITGCommonServiceContract;
using Galaxy.Common;
using ApplicationServiceUtility;
//using IBMSIntegrationEntity;
using System.Drawing;
using IBMSIntegrationEntity;
using IBMSServiceUtility;
using ITGAdminServiceContract;
using AdminUtility;
using ApplicationConstants;
//using IBMSServiceUtility;

namespace InternalServiceLogics
{
    public class InternalServiceLogic
    {
        #region Address

        public entAddress SavePortalAddress(entAddress aentAddress)
        {
            try
            {
                entAddress lentAddress = new entAddress();
                lentAddress = new srvMasterServiceUtility().SaveAddress(aentAddress);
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
                lentAddress = new srvMasterServiceUtility().OpenAddress(AddressId);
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
                lentDocumentFile = new srvMasterServiceUtility().SaveDocumentFile(aentDocumentFile);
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
                lentDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(adocfileid);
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

        #endregion


        #region IBMS Integration

        public entGetActiveControversiallist GetControversialList(entGetActiveControversiallistInput aentGetActiveControversiallistInput)
        {
            try
            {
                entGetActiveControversiallist lentGetActiveControversiallist = new entGetActiveControversiallist();
                lentGetActiveControversiallist = new IBMSServiceUtility.IBMSServiceUtility().GetControversialList(aentGetActiveControversiallistInput);
                return lentGetActiveControversiallist;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entTravelhistory GetTravelHistory(entTravelhistoryInput aentTravelhistoryInput)
        {
            try
            {
                entTravelhistory lentTravelhistory = new entTravelhistory();
                lentTravelhistory = new IBMSServiceUtility.IBMSServiceUtility().GetTravelHistory(aentTravelhistoryInput);
                return lentTravelhistory;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entLastTravelRecord CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput)
        {
            try
            {
                entLastTravelRecord lentLastTravelRecord = new entLastTravelRecord();
                lentLastTravelRecord = new IBMSServiceUtility.IBMSServiceUtility().CheckifPersonLeftCountry(aentLastTravelRecordInput);

                return lentLastTravelRecord;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }

        }

        public entGetListOfPassportInfo GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput)
        {
            try
            {
                entGetListOfPassportInfo lentGetListOfPassportInfo = new entGetListOfPassportInfo();
                lentGetListOfPassportInfo = new IBMSServiceUtility.IBMSServiceUtility().GetPassportList(aentGetListOfPassportInfoInput);
                return lentGetListOfPassportInfo;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        public entPermitInfo GetPermitDetails(entPermitInfoInput aentPermitInfoInput)
        {
            try
            {
                entPermitInfo lentPermitInfo = new entPermitInfo();
                lentPermitInfo = new IBMSServiceUtility.IBMSServiceUtility().GetPermitDetails(aentPermitInfoInput);

                entConfigMetaDataList permittypelist = new srvAdminServiceUtility().GetConfigMetaDataByConfigId(PermitApplicationConstants.PermitApplication.permit_category_id);
                entConfigMetaDataList permitstatuslist = new srvAdminServiceUtility().GetConfigMetaDataByConfigId(PermitApplicationConstants.PermitApplication.permit_status_id);

                if(permittypelist.IlistentConfigMetaData!=null&& permittypelist.IlistentConfigMetaData.Count>0)
                {
                    if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                    {                        
                        foreach (var obj in lentPermitInfo.PermitList)
                        {
                            entConfigMetaData permittype = permittypelist.IlistentConfigMetaData.Where(x=>x.MetaDataValue==obj.Permittype).FirstOrDefault();
                            obj.Permittype = permittype.MetaDataDescription;

                            entConfigMetaData permitstatus = permitstatuslist.IlistentConfigMetaData.Where(x => x.MetaDataValue == obj.Permitstatus).FirstOrDefault();
                            obj.Permitstatus = permitstatus.MetaDataDescription;
                        }
                    }
                }

                return lentPermitInfo;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

        //public entCreatePermit CreatePermit(entCreatePermitInput aentCreatePermitInput)
        //{
        //    try
        //    {
        //        entCreatePermit lentCreatePermit = new entCreatePermit();
        //        lentCreatePermit = new IBMSServiceUtility.IBMSServiceUtility().CreatePermit(aentCreatePermitInput);
        //        return lentCreatePermit;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw new Exception(ex.Message);
        //    }

        //}

        #endregion
    }
}
