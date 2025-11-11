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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudentPermitStatusHistory : blBase
    {
        public blStudentPermitStatusHistory(busStudentPermitStatusHistory abusStudentPermitStatusHistory) : base(abusStudentPermitStatusHistory)
        {
            ibusStudentPermitStatusHistory = abusStudentPermitStatusHistory;
            iDLBase = new dlBase(abusStudentPermitStatusHistory.idoBase);
        }

        [DataMember]
        public busStudentPermitStatusHistory ibusStudentPermitStatusHistory { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
