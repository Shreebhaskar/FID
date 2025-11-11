using ApplicationEntity;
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
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;

namespace IndividualPermitService
{
    [Authorize]
    public class IndividualPermitService : IndividualEntityService.IndividualPermitService.IndividualPermitServiceBase
    {
        public IndividualPermitService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
    }
}
