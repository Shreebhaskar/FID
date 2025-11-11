using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using PolicePortal.BusinessObject;
using System;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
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

    }
}

