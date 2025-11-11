using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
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
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPersonPassportDetail : blBase
    {
        public blPersonPassportDetail(busPersonPassportDetail abusPersonPassportDetail) : base(abusPersonPassportDetail)
        {
            ibusPersonPassportDetail = abusPersonPassportDetail;
            iDLBase = new dlBase(abusPersonPassportDetail.idoBase);
        }

        [DataMember]
        public busPersonPassportDetail ibusPersonPassportDetail { get; private set; }

        public void SavePersonPassportDetail()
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

