using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using PolicePortal.BusinessObject;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessLogic
{
    public class blPolicePortalUrgentRequest : blBase
    {
        public busPolicePortalUrgentRequest ibusPolicePortalUrgentRequest { get; private set; }

        public blPolicePortalUrgentRequest(busPolicePortalUrgentRequest abusPolicePortalUrgentRequest)
            : base(abusPolicePortalUrgentRequest)
        {
            ibusPolicePortalUrgentRequest = abusPolicePortalUrgentRequest;
            iDLBase = new dlBase(abusPolicePortalUrgentRequest.idoBase);
        }
    }
}
