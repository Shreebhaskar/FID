using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerContactPermitType : blBase
    {
        public blEmployerContactPermitType(busEmployerContactPermitType abusEmployerContactPermitType) : base(abusEmployerContactPermitType)
        {
            ibusEmployerContactPermitType = abusEmployerContactPermitType;
            iDLBase = new dlBase(abusEmployerContactPermitType.idoBase);
        }

        [DataMember]
        public busEmployerContactPermitType ibusEmployerContactPermitType { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveEmployerContactPermitType()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
