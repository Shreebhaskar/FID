using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using PaymentInterface.BusinessLogics.Extension;
using PaymentInterface.BusinessObjects;
using System.Data;
using System.Globalization;

namespace PaymentInterface.BusinessLogics
{
    public class blProviderMaster : blBase
    {
        public blProviderMaster(busProviderMaster abusProviderMaster) : base(abusProviderMaster)
        {
            ibusProviderMaster = abusProviderMaster;
        }
        public busProviderMaster ibusProviderMaster { get; set; }

        public void OpenProviderMaster()
        {
            Open();
        }
        public void LoadProviderMasterAndChild()
        {
            OpenProviderMaster();
            LoadProviderMasterChilds();
        }
        internal void LoadProviderMasterChilds()
        {
            try
            {
                DataSet dataSet = dlBase.SelectSP("App_Sp_LoadProviderMasterChilds", new string[] { "@PROVIDER_MASTER_ID" }, 
                    new object[] { ibusProviderMaster.idoBase.provider_master_id});
                if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0)
                {
                    List<busProviderMasterLogo> ilstbusProviderMasterLogo = null; List<busProviderMasterCardType> ilstbusProviderMasterCardType = null;
                    List<busImmigrationProviderAccount> ilstbusImmigrationProviderAccount = null; List<busProviderCardTypeTransactionCharges> ilstbusProviderCardTypeTransactionCharges = null;

                    ilstbusProviderMasterLogo = blBase.GetList<busProviderMasterLogo>(dataSet.Tables[0]).ToList();
                    ilstbusProviderMasterCardType = blBase.GetList<busProviderMasterCardType>(dataSet.Tables[1]).ToList();
                    ilstbusImmigrationProviderAccount = blBase.GetList<busImmigrationProviderAccount>(dataSet.Tables[2]).ToList();
                    ilstbusProviderCardTypeTransactionCharges = blBase.GetList<busProviderCardTypeTransactionCharges>(dataSet.Tables[3]).ToList();

                    if (ilstbusProviderMasterLogo != null && ilstbusProviderMasterLogo.Count > 0)
                    {
                        ibusProviderMaster.ibusProviderMasterLogo = ilstbusProviderMasterLogo.Where(logo => logo.idoBase.provider_master_id ==
                        ibusProviderMaster.idoBase.provider_master_id).FirstOrDefault();
                    }
                    if (ilstbusImmigrationProviderAccount != null && ilstbusImmigrationProviderAccount.Count > 0)
                    {
                        ibusProviderMaster.ibusImmigrationProviderAccount = ilstbusImmigrationProviderAccount.Where(logo => logo.idoBase.provider_master_id ==
                        ibusProviderMaster.idoBase.provider_master_id).FirstOrDefault();
                    }
                    if (ilstbusProviderMasterCardType != null && ilstbusProviderMasterCardType.Count > 0)
                    {
                        ibusProviderMaster.ilstbusProviderMasterCardType = ilstbusProviderMasterCardType.Where(logo => logo.idoBase.provider_master_id ==
                        ibusProviderMaster.idoBase.provider_master_id).ToList();

                        blProviderMasterCardType.SetProviderMasterCardTransactionCharges(ilstbusProviderMasterCardType, ilstbusProviderCardTypeTransactionCharges);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void GetProviderMasterAndChildByType(string providerType)
        {
            if(string.IsNullOrWhiteSpace(providerType)) 
                return;

            cdoProviderMaster lcdoProviderMaster = GetProviderByType(providerType);
            if(lcdoProviderMaster != null)
            {
                ibusProviderMaster.idoBase = lcdoProviderMaster;
                LoadProviderMasterChilds();
            }
        }
        #region Static 

        public static cdoProviderMaster GetProviderByType(string providerType)
        {
            if (string.IsNullOrWhiteSpace(providerType))
                return null;

            return dlBaseExt.Select<cdoProviderMaster>("PROVIDER_TYPE_VALUE", "=", providerType).LastOrDefault();
        }
        public static string GetProviderUrl(string providerType)
        {
            return GetProviderByType(providerType).url ?? ConfigurationManager.AppSettings["MpaisaUrl"].ToString();
        }
        internal static List<busProviderMaster> LoadAllProviderDetails()
        {
            List<busProviderMaster> ilstbusProviderMaster = new List<busProviderMaster>();
            try
            {
                DataSet dataSet = dlBase.SelectSP("App_Pay_Sp_GetAllProviders", new string[] { }, new string[] { });
                if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0)
                {
                    ilstbusProviderMaster = blBase.GetList<busProviderMaster>(dataSet.Tables[0]).ToList();
                    if (ilstbusProviderMaster != null && ilstbusProviderMaster.Count > 0)
                    {
                        List<busProviderMasterLogo> ilstbusProviderMasterLogo = null;
                        List<busProviderMasterCardType> ilstbusProviderMasterCardType = null;
                        List<busImmigrationProviderAccount> ilstbusImmigrationProviderAccount = null;
                        List<busProviderCardTypeTransactionCharges> ilstbusProviderCardTypeTransactionCharges = null;

                        ilstbusProviderMasterLogo = blBase.GetList<busProviderMasterLogo>(dataSet.Tables[1]).ToList();
                        ilstbusProviderMasterCardType = blBase.GetList<busProviderMasterCardType>(dataSet.Tables[2]).ToList();
                        ilstbusImmigrationProviderAccount = blBase.GetList<busImmigrationProviderAccount>(dataSet.Tables[3]).ToList();
                        ilstbusProviderCardTypeTransactionCharges = blBase.GetList<busProviderCardTypeTransactionCharges>(dataSet.Tables[4]).ToList();

                        foreach (busProviderMaster lbusProviderMaster in ilstbusProviderMaster)
                        {
                            if (ilstbusProviderMasterLogo != null && ilstbusProviderMasterLogo.Count > 0)
                            {
                                lbusProviderMaster.ibusProviderMasterLogo = ilstbusProviderMasterLogo.Where(logo => logo.idoBase.provider_master_id ==
                                lbusProviderMaster.idoBase.provider_master_id).FirstOrDefault();
                            }
                            if (ilstbusImmigrationProviderAccount != null && ilstbusImmigrationProviderAccount.Count > 0)
                            {
                                lbusProviderMaster.ibusImmigrationProviderAccount = ilstbusImmigrationProviderAccount.Where(logo => logo.idoBase.provider_master_id ==
                                lbusProviderMaster.idoBase.provider_master_id).FirstOrDefault();
                            }
                            if (ilstbusProviderMasterCardType != null && ilstbusProviderMasterCardType.Count > 0)
                            {
                                lbusProviderMaster.ilstbusProviderMasterCardType = ilstbusProviderMasterCardType.Where(logo => logo.idoBase.provider_master_id ==
                                lbusProviderMaster.idoBase.provider_master_id).ToList();

                                blProviderMasterCardType.SetProviderMasterCardTransactionCharges(ilstbusProviderMasterCardType, ilstbusProviderCardTypeTransactionCharges);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return ilstbusProviderMaster;
        }

        #endregion
    }
}
