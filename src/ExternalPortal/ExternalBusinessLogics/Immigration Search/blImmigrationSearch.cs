using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearch : blBase
    {
        public blImmigrationSearch(busImmigrationSearch abusImmigrationSearch) : base(abusImmigrationSearch)
        {
            ibusImmigrationSearch = abusImmigrationSearch;
            iDLBase = new dlBase(abusImmigrationSearch.idoBase);
        }

        [DataMember]
        public busImmigrationSearch ibusImmigrationSearch { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusImmigrationSearch.idoBase.old_value = string.Empty;
            ibusImmigrationSearch.idoBase.old_value = JsonUtility.SerializeObject(ibusImmigrationSearch.idoBase);
            return base.BeforeSave();
        }

        

        public void SaveImmigrationApplication()
        {
            try
            {
                if(ibusImmigrationSearch != null && ibusImmigrationSearch.idoBase != null)
                {
                    Save();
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
