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

namespace IndividualCorresspondenceService
{
    public class IndividualCorrespondenceService : IndividualEntityService.IndividualCorrespondenceService.IndividualCorrespondenceServiceBase
    {
        public IndividualCorrespondenceService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }
    }
}
