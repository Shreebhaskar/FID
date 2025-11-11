using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using Galaxy.Workflow.Template;
using ITGAdminServiceContract;
using Master.Entity;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.EmployerConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationRejectReason : blBase
    {
        public blPermitApplicationRecommendationRejectReason(busPermitApplicationRecommendationRejectReason abusPermitApplicationRecommendationRejectReason) : base(abusPermitApplicationRecommendationRejectReason)
        {
            ibusPermitApplicationRecommendationRejectReason = abusPermitApplicationRecommendationRejectReason;
            iDLBase = new dlBase(abusPermitApplicationRecommendationRejectReason.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationRejectReason ibusPermitApplicationRecommendationRejectReason { get; private set; }
    }
}
