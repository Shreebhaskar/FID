using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using CommonEntity;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;
using static ApplicationConstants.AgentConstants;
using static ApplicationConstants.MasterConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPerson : blBase
    {
        public blPerson(busPerson abusPerson) : base(abusPerson)
        {
            ibusPerson = abusPerson;
            iDLBase = new dlBase(abusPerson.idoBase);
        }

        [DataMember]
        public busPerson ibusPerson { get; private set; }

        public void SavePerson()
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
