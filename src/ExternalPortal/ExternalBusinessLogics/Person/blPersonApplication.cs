using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPersonApplication : blBase
    {
        public blPersonApplication(busPersonApplication abusPersonApplication) : base(abusPersonApplication)
        {
            ibusPersonApplication = abusPersonApplication;
            iDLBase = new dlBase(abusPersonApplication.idoBase);
        }


        public long iPreviousDocumentFileId;

        [DataMember]
        public busPersonApplication ibusPersonApplication { get; private set; }

        public void SavePersonApplication()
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

