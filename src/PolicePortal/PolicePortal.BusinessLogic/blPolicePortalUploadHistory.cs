using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using PolicePortal.BusinessObject;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessLogic
{
    public class blPolicePortalUploadHistory : blBase
    {
        public busPolicePortalUploadHistory ibusPolicePortalUploadHistory { get; private set; }

        public blPolicePortalUploadHistory(busPolicePortalUploadHistory abusPolicePortalUploadHistory)
            : base(abusPolicePortalUploadHistory)
        {
            ibusPolicePortalUploadHistory = abusPolicePortalUploadHistory;
            iDLBase = new dlBase(abusPolicePortalUploadHistory.idoBase);
        }

        public void SaveUploadHistory()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public busPolicePortalUploadHistory OpenPolicePortalUploadHistory()
        {
            try
            {
                busPolicePortalUploadHistory lbusPolicePortalUploadHistory = null;

                if (ibusPolicePortalUploadHistory != null &&
                    ibusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id != null)
                {
                    lbusPolicePortalUploadHistory = dlBase.Select<busPolicePortalUploadHistory>(
                        new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID" },
                        new string[] { "=" },
                        new object[] { ibusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id }
                    ).LastOrDefault();
                }

                return lbusPolicePortalUploadHistory;
            }
            catch (Exception ex)
            {
                // You might want to log this exception or add more context.
                throw;
            }
        }

        public List<busPolicePortalUploadHistory> LoadPolicePortalUploadHistoryForDeleted()
        {
            List<busPolicePortalUploadHistory> lstbusPolicePortalUploadHistoryList = new List<busPolicePortalUploadHistory>();

            try
            {
                if (ibusPolicePortalUploadHistory != null &&
    ibusPolicePortalUploadHistory.idoBase != null &&
    ibusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id != null)
                {
                    lstbusPolicePortalUploadHistoryList = dlBase.Select<busPolicePortalUploadHistory>(
                        new string[] { "POLICE_PORTAL_UPLOAD_DOCUMENT_ID" },
                        new string[] { "=" },
                        new object[] { ibusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id }
                    );
                    if (lstbusPolicePortalUploadHistoryList != null)
                        lstbusPolicePortalUploadHistoryList = lstbusPolicePortalUploadHistoryList.OrderByDescending(x => x.idoBase.police_portal_upload_history_id).ToList();
                }
            }
            catch (Exception ex)
            {

                // Optionally return an empty list, or you can rethrow if needed
                throw ex;  // If you want to propagate the error
            }

            return lstbusPolicePortalUploadHistoryList ?? new List<busPolicePortalUploadHistory>();
        }


    }
}

