using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationPrimaryCitizenshipCollectionDetails : blBase
    {
        public blCitizenshipApplicationPrimaryCitizenshipCollectionDetails(busCitizenshipApplicationPrimaryCitizenshipCollectionDetails abusCitizenshipApplicationPrimaryCitizenshipCollectionDetails) : base(abusCitizenshipApplicationPrimaryCitizenshipCollectionDetails)
        {
            ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails = abusCitizenshipApplicationPrimaryCitizenshipCollectionDetails;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryCitizenshipCollectionDetails ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveCitizenshipApplicationPrimaryCitizenshipCollectionDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails != null && ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

        }
    }
}

