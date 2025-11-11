using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blPermitApplicationRecommendationCustomerResponseDocumentDetail : blBase
    {
        public blPermitApplicationRecommendationCustomerResponseDocumentDetail(busPermitApplicationRecommendationCustomerResponseDocumentDetail abusPermitApplicationRecommendationCustomerResponseDocumentDetail) : base(abusPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            ibusPermitApplicationRecommendationCustomerResponseDocumentDetail = abusPermitApplicationRecommendationCustomerResponseDocumentDetail;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponseDocumentDetail ibusPermitApplicationRecommendationCustomerResponseDocumentDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveCustomerResponseDocumentsDetail()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile != null)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile);
                    if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.document_file_id = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.DocumentFileId;
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
