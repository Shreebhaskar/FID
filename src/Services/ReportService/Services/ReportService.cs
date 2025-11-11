
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ITGAdminServiceContract;
using ExternalBusinessLogics;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;
using System.Runtime.InteropServices;

namespace ReportServices
{
    [Authorize]
    public class ReportServices : ReportEntityService.ReportServices.ReportServicesBase
    {
        public ReportServices(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
    }
}
