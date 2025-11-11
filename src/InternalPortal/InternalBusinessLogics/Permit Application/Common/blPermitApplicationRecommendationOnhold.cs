using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationOnhold : blBase
    {
        public blPermitApplicationRecommendationOnhold(busPermitApplicationRecommendationOnhold abusPermitApplicationRecommendationOnhold) : base(abusPermitApplicationRecommendationOnhold)
        {
            ibusPermitApplicationRecommendationOnhold = abusPermitApplicationRecommendationOnhold;
            iDLBase = new dlBase(abusPermitApplicationRecommendationOnhold.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationOnhold ibusPermitApplicationRecommendationOnhold { get; private set; }

        public void CreateNewPermitApplicationRecommendationOnhold()
        {
            try
            {
                LoadInitialPermitApplicationRecommendationOnholdReason();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialPermitApplicationRecommendationOnholdReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.onhold_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason == null)
                    {
                        ibusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason = new List<busPermitApplicationRecommendationOnholdReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busPermitApplicationRecommendationOnholdReason lbusPermitApplicationRecommendationOnholdReason = new busPermitApplicationRecommendationOnholdReason();
                        lbusPermitApplicationRecommendationOnholdReason.idoBase.onhold_reason_value = lentConfigValue.ConfigConstant;
                        lbusPermitApplicationRecommendationOnholdReason.idoBase.onhold_reason_description = lentConfigValue.ConfigConstDescription;
                        ibusPermitApplicationRecommendationOnhold.ilstbusPermitApplicationRecommendationOnholdReason.Add(lbusPermitApplicationRecommendationOnholdReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SavePermitApplicationRecommendationOnhold()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }


    }
}
