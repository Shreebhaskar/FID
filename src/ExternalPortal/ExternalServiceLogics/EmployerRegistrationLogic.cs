using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Master.Entity;
using ITGCommonServiceContract;
using Galaxy.Common;
using ApplicationServiceUtility;

namespace ExternalServiceLogics
{
    public class PortalRegistrationLogic
    {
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
                lentAddress = new srvMasterServiceUtility().OpenAddress(AddressId);
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception(ex.Message);
            }
        }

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
    }
}
