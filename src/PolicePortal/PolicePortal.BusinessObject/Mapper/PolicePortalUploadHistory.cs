using ApplicationUtility;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PolicePortal.Entity;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessObject
{
    public partial class busPolicePortalUploadHistory
    {
        public void GetBus(entPolicePortalUploadHistory aentPolicePortalUploadHistory)
        {
            Mapper.GetBus(aentPolicePortalUploadHistory, this.idoBase);
        }

        public entPolicePortalUploadHistory GetProto()
        {
            entPolicePortalUploadHistory lentPolicePortalUploadHistory = new entPolicePortalUploadHistory();
            Mapper.GetProto(this.idoBase, lentPolicePortalUploadHistory);

            ApplicationWrapper.Messages.SetMessages(this, lentPolicePortalUploadHistory);
            return lentPolicePortalUploadHistory;
        }
    }
}

