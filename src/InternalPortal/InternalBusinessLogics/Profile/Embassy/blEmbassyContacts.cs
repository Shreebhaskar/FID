using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ExternalBusinessLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmbassyContacts : blBase
    {
        public blEmbassyContacts(busEmbassyContacts abusEmbassyContacts) : base(abusEmbassyContacts)
        {
            ibusEmbassyContacts = abusEmbassyContacts;
            iDLBase = new dlBase(abusEmbassyContacts.idoBase);
        }

        [DataMember]
        public busEmbassyContacts ibusEmbassyContacts { get; private set; }

        public void OpenEmbassyContact()
        {
            try
            {
                if (ibusEmbassyContacts?.idoBase?.embassy_contact_id > 0)
                {
                    Open();
                    ibusEmbassyContacts.ientAddress = LoadAddress(ibusEmbassyContacts.idoBase.address_id);
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress LoadAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    lentAddress = lInternalServiceLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void SaveEmbassyContact()
        {
            try
            {

                Save();

                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    LoadEmbassyContactPermitType();
                    if (ibusEmbassyContacts.ilstbusEmbassyContactPermitType != null && ibusEmbassyContacts.ilstbusEmbassyContactPermitType.Count > 0)
                    {
                        foreach (var obj in ibusEmbassyContacts.ilstbusEmbassyContactPermitType)
                        {
                            obj.idoBase.embassy_contact_id = ibusEmbassyContacts.idoBase.embassy_contact_id;
                            obj.idoBase.is_checked = MasterConstants.YesConst;
                            blEmbassyContactPermitType lblEmbassyContactPermitType = new blEmbassyContactPermitType(obj);
                            lblEmbassyContactPermitType.SaveEmbassyContactPermitType();

                        }

                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void LoadEmbassyContactPermitType()
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType = dlBase.Select<busEmbassyContactPermitType>(new string[] { "EMBASSY_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_contact_id });
                    if (ilstbusEmbassyContactPermitType != null && ilstbusEmbassyContactPermitType.Count > 0)
                    {
                        ibusEmbassyContacts.ilstbusEmbassyContactPermitType = ilstbusEmbassyContactPermitType;
                    }
                }
                LoadInitialEmbassyContactPermitType(ibusEmbassyContacts.ilstbusEmbassyContactPermitType);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmbassyContactPermitType(List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType)
        {
            try
            {


                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmbassyRegistrationConstants.EmbassyRegistration.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusEmbassyContacts.ilstbusEmbassyContactPermitType == null)
                    {
                        ibusEmbassyContacts.ilstbusEmbassyContactPermitType = new List<busEmbassyContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(ilstbusEmbassyContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busEmbassyContactPermitType lbusEmbassyContactPermitType = new busEmbassyContactPermitType();
                            lbusEmbassyContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusEmbassyContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusEmbassyContactPermitType.idoBase.embassy_contact_id = ibusEmbassyContacts.idoBase.embassy_contact_id;
                            ibusEmbassyContacts.ilstbusEmbassyContactPermitType.Add(lbusEmbassyContactPermitType);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private bool CheckPermitTypeAlreadyExists(List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusEmbassyContactPermitType != null && ilstbusEmbassyContactPermitType.Count > 0)
                {
                    busEmbassyContactPermitType lbusEmbassyContactPermitType = ilstbusEmbassyContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusEmbassyContactPermitType != null)
                    {
                        Result = true;
                    }

                }
                return Result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
