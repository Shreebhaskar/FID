
using DocumentFormat.OpenXml.Office2016.Excel;
using Galaxy.Common;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessObjects;

namespace PaymentInterface.Entity
{
    public partial class entProviderMaster
    {
        public void GetBus(busProviderMaster abusProviderMaster)
        {
            Mapper.GetBus(this, abusProviderMaster.idoBase);
            if (this.IentProviderMasterLogo != null)
            {
                this.IentProviderMasterLogo.GetBus(abusProviderMaster.ibusProviderMasterLogo);
            }
            if (this.IentImmigrationProviderAccount != null)
            {
                this.IentImmigrationProviderAccount.GetBus(abusProviderMaster.ibusImmigrationProviderAccount);
            }
            if (this.IentProviderMasterCardType != null)
            {
                this.IentProviderMasterCardType.GetBus(abusProviderMaster.ibusProviderMasterCardType);
            }
            if (this.IlstentProviderMasterCardType != null && this.IlstentProviderMasterCardType.Count > 0)
            {
                foreach (var obj in this.IlstentProviderMasterCardType)
                {
                    busProviderMasterCardType lbusProviderMasterCardType = new busProviderMasterCardType();
                    obj.GetBus(lbusProviderMasterCardType);
                    abusProviderMaster.ilstbusProviderMasterCardType.Add(lbusProviderMasterCardType);
                }
            }
        }

        public entProviderMaster GetProto(busProviderMaster abusProviderMaster)
        {
            Mapper.GetProto(abusProviderMaster.idoBase, this);
            if (abusProviderMaster.ibusProviderMasterLogo != null)
            {
                this.IentProviderMasterLogo = new entProviderMasterLogo();
                this.IentProviderMasterLogo.GetProto(abusProviderMaster.ibusProviderMasterLogo);
            }
            if (abusProviderMaster.ibusImmigrationProviderAccount != null)
            {
                this.IentImmigrationProviderAccount = new entImmigrationProviderAccount();
                this.IentImmigrationProviderAccount.GetProto(abusProviderMaster.ibusImmigrationProviderAccount);
            }
            if (abusProviderMaster.ibusProviderMasterCardType != null)
            {
                this.IentProviderMasterCardType = new entProviderMasterCardType();
                this.IentProviderMasterCardType.GetProto(abusProviderMaster.ibusProviderMasterCardType);
            }
            if (abusProviderMaster.ilstbusProviderMasterCardType != null && abusProviderMaster.ilstbusProviderMasterCardType.Count > 0)
            {
                foreach (var obj in abusProviderMaster.ilstbusProviderMasterCardType)
                {
                    this.IlstentProviderMasterCardType.Add(new entProviderMasterCardType().GetProto(obj));
                }
            }
            ITGAdminServiceContract.CommonMapper.SetMessages(abusProviderMaster, this);
            return this;
        }
    }
    public partial class entProviderMasterLogo
    {
        public void GetBus(busProviderMasterLogo abusProviderMasterLogo)
        {
            Mapper.GetBus(this, abusProviderMasterLogo.idoBase);
        }

        public entProviderMasterLogo GetProto(busProviderMasterLogo abusProviderMasterLogo)
        {
            Mapper.GetProto(abusProviderMasterLogo.idoBase, this);
            ITGAdminServiceContract.CommonMapper.SetMessages(abusProviderMasterLogo, this);
            return this;
        }
    }
    public partial class entProviderMasterCardType
    {
        public void GetBus(busProviderMasterCardType abusProviderMasterCardType)
        {
            Mapper.GetBus(this, abusProviderMasterCardType.idoBase);
            if (this.IentProviderCardTypeTransactionCharges != null)
            {
                this.IentProviderCardTypeTransactionCharges.GetBus(abusProviderMasterCardType.ibusProviderCardTypeTransactionCharges);
            }
            if (this.IlstentProviderCardTypeTransactionCharges != null && this.IlstentProviderCardTypeTransactionCharges.Count > 0)
            {
                foreach (var obj in this.IlstentProviderCardTypeTransactionCharges)
                {
                    busProviderCardTypeTransactionCharges lbusProviderCardTypeTransactionCharges = new busProviderCardTypeTransactionCharges();
                    obj.GetBus(lbusProviderCardTypeTransactionCharges);
                    abusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges.Add(lbusProviderCardTypeTransactionCharges);
                }
            }
        }

        public entProviderMasterCardType GetProto(busProviderMasterCardType abusProviderMasterCardType)
        {
            Mapper.GetProto(abusProviderMasterCardType.idoBase, this);
            if (abusProviderMasterCardType.ibusProviderCardTypeTransactionCharges != null)
            {
                this.IentProviderCardTypeTransactionCharges = new entProviderCardTypeTransactionCharges();
                this.IentProviderCardTypeTransactionCharges.GetProto(abusProviderMasterCardType.ibusProviderCardTypeTransactionCharges);
            }
            if (abusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges != null && abusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges.Count > 0)
            {
                foreach (var obj in abusProviderMasterCardType.ilstbusProviderCardTypeTransactionCharges)
                {
                    this.IlstentProviderCardTypeTransactionCharges.Add(new entProviderCardTypeTransactionCharges().GetProto(obj));
                }
            }
            ITGAdminServiceContract.CommonMapper.SetMessages(abusProviderMasterCardType, this);
            return this;
        }
    }
    public partial class entProviderCardTypeTransactionCharges
    {
        public void GetBus(busProviderCardTypeTransactionCharges abusProviderCardTypeTransactionCharges)
        {
            Mapper.GetBus(this, abusProviderCardTypeTransactionCharges.idoBase);
        }

        public entProviderCardTypeTransactionCharges GetProto(busProviderCardTypeTransactionCharges abusProviderCardTypeTransactionCharges)
        {
            Mapper.GetProto(abusProviderCardTypeTransactionCharges.idoBase, this);
            ITGAdminServiceContract.CommonMapper.SetMessages(abusProviderCardTypeTransactionCharges, this);
            return this;
        }
    }
    public partial class entImmigrationProviderAccount
    {
        public void GetBus(busImmigrationProviderAccount abusImmigrationProviderAccount)
        {
            Mapper.GetBus(this, abusImmigrationProviderAccount.idoBase);
        }

        public entImmigrationProviderAccount GetProto(busImmigrationProviderAccount abusImmigrationProviderAccount)
        {
            Mapper.GetProto(abusImmigrationProviderAccount.idoBase, this);
            ITGAdminServiceContract.CommonMapper.SetMessages(abusImmigrationProviderAccount, this);
            return this;
        }
    }
    public partial class ConfigValue
    {
        public ITGAdminServiceContract.entConfigValue GetBus(busConfigValue request)
        {
            ITGAdminServiceContract.entConfigValue lentConfigValue = new ITGAdminServiceContract.entConfigValue();
            Mapper.GetBus(lentConfigValue, request.idoBase);
            return lentConfigValue;
        }

        public ITGAdminServiceContract.entConfigValue GetProto(busConfigValue request)
        {
            ITGAdminServiceContract.entConfigValue lentConfigValue = new ITGAdminServiceContract.entConfigValue();
            Mapper.GetProto(request.idoBase, lentConfigValue);
            ITGAdminServiceContract.CommonMapper.SetMessages(request, lentConfigValue);
            return lentConfigValue;
        }
    }
    public partial class ConfigMetaData
    {
        public ITGAdminServiceContract.entConfigMetaData GetBus(busConfigMetaData request)
        {
            ITGAdminServiceContract.entConfigMetaData response = new ITGAdminServiceContract.entConfigMetaData();
            Mapper.GetBus(response, request.idoBase);
            return response;
        }

        public ITGAdminServiceContract.entConfigMetaData GetProto(busConfigMetaData request)
        {
            ITGAdminServiceContract.entConfigMetaData lentConfigMetaData = new ITGAdminServiceContract.entConfigMetaData();
            Mapper.GetProto(request.idoBase, lentConfigMetaData);
            ITGAdminServiceContract.CommonMapper.SetMessages(request, lentConfigMetaData);
            return lentConfigMetaData;
        }
    }
    public partial class ConfigValueList
    {
        public ITGAdminServiceContract.entconfigValueList GetBus(List<busConfigValue> request)
        {
            return new ITGAdminServiceContract.entconfigValueList();
        }

        public ITGAdminServiceContract.entconfigValueList GetProto(List<busConfigValue> request)
        {
            ITGAdminServiceContract.entconfigValueList lentconfigValueList = new ITGAdminServiceContract.entconfigValueList();
            if(request != null && request.Count > 0)
            {
                foreach(var obj in  request)
                {
                    ITGAdminServiceContract.entConfigValue configValue = new ITGAdminServiceContract.entConfigValue();
                    configValue = new ConfigValue().GetProto(obj);
                    lentconfigValueList.IlistConfigValue.Add(configValue);
                }
            }
            return lentconfigValueList;
        }
    }

    public partial class entclient
    {
        public void GetBus(busClient abusClient)
        {
            Mapper.GetBus(this, abusClient.idoBase);
        }

        public entclient GetProto(busClient abusClient)
        {
            Mapper.GetProto(abusClient.idoBase, this);
            ITGAdminServiceContract.CommonMapper.SetMessages(abusClient, this);
            return this;
        }
    }

}
