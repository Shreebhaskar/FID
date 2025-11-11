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
    public class blAppealApplicationRequiredInformation : blBase
    {
        public blAppealApplicationRequiredInformation(busAppealApplicationRequiredInformation abusAppealApplicationRequiredInformation) : base(abusAppealApplicationRequiredInformation)
        {
            ibusAppealApplicationRequiredInformation = abusAppealApplicationRequiredInformation;
            iDLBase = new dlBase(abusAppealApplicationRequiredInformation.idoBase);
        }

        [DataMember]
        public busAppealApplicationRequiredInformation ibusAppealApplicationRequiredInformation { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveRequiredInfoComments()
        {
            try
            {
                Save();

                if (ibusAppealApplicationRequiredInformation != null && ibusAppealApplicationRequiredInformation.idoBase.APPEAL_APPLICATION_REQUIRED_INFORMATION_ID> 0)
                {
                    if (ibusAppealApplicationRequiredInformation != null && ibusAppealApplicationRequiredInformation.ilstbusWorkPermitApplicationDocuments != null)
                    {
                        foreach(var obj in ibusAppealApplicationRequiredInformation.ilstbusWorkPermitApplicationDocuments)
                        {
                            blWorkPermitApplicationDocuments lblWorkPermitApplicationDocuments = new blWorkPermitApplicationDocuments(obj);
                            lblWorkPermitApplicationDocuments.UploadDocumentusingReferenceType();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void SaveInvestorRequiredInfoComments()
        {
            try
            {
                Save();

                if (ibusAppealApplicationRequiredInformation != null && ibusAppealApplicationRequiredInformation.idoBase.APPEAL_APPLICATION_REQUIRED_INFORMATION_ID > 0)
                {
                    if (ibusAppealApplicationRequiredInformation != null && ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments != null)
                    {
                        foreach (var obj in ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments)
                        {
                            blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(obj);
                            lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
