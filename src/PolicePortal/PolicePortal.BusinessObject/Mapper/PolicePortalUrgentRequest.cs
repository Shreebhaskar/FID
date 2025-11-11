using ApplicationUtility;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PolicePortal.Entity;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessObject
{
    public partial class busPolicePortalUrgentRequest
    {
        public void GetBus(entPolicePortalUrgentRequest aentPolicePortalUrgentRequest)
        {
            Mapper.GetBus(aentPolicePortalUrgentRequest, this.idoBase);
        }

        public entPolicePortalUrgentRequest GetProto()
        {
            entPolicePortalUrgentRequest lentPolicePortalUrgentRequest = new entPolicePortalUrgentRequest();
            Mapper.GetProto(this.idoBase, lentPolicePortalUrgentRequest);

            ApplicationWrapper.Messages.SetMessages(this, lentPolicePortalUrgentRequest);
            return lentPolicePortalUrgentRequest;
        }
    }
}
