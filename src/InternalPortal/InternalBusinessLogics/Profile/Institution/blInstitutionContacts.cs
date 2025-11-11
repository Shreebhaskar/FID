using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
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
    public class blInstitutionContacts : blBase
    {
        public blInstitutionContacts(busInstitutionContacts abusInstitutionContacts) : base(abusInstitutionContacts)
        {
            ibusInstitutionContacts = abusInstitutionContacts;
            iDLBase = new dlBase(abusInstitutionContacts.idoBase);
        }

        [DataMember]
        public busInstitutionContacts ibusInstitutionContacts { get; private set; }

        public void OpenInstitutionContact()
        {
            try
            {
                if (ibusInstitutionContacts?.idoBase?.institution_contact_id > 0)
                {
                    Open();
                    ibusInstitutionContacts.ientAddress = LoadAddress(ibusInstitutionContacts.idoBase.address_id);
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
        internal void SaveInstitutionContact()
        {
            try
            {

                Save();

                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    LoadInstitutionContactPermitType();
                    if (ibusInstitutionContacts.ilstbusInstitutionContactPermitType != null && ibusInstitutionContacts.ilstbusInstitutionContactPermitType.Count > 0)
                    {
                        foreach (var obj in ibusInstitutionContacts.ilstbusInstitutionContactPermitType)
                        {
                            obj.idoBase.institution_contact_id = ibusInstitutionContacts.idoBase.institution_contact_id;
                            obj.idoBase.is_checked = MasterConstants.YesConst;
                            blInstitutionContactPermitType lblInstitutionContactPermitType = new blInstitutionContactPermitType(obj);
                            lblInstitutionContactPermitType.SaveInstitutionContactPermitType();

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadInstitutionContactPermitType()
        {
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    List<busInstitutionContactPermitType> ilstbusInstitutionContactPermitType = dlBase.Select<busInstitutionContactPermitType>(new string[] { "INSTITUTION_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.institution_contact_id });
                    if (ilstbusInstitutionContactPermitType != null && ilstbusInstitutionContactPermitType.Count > 0)
                    {
                        ibusInstitutionContacts.ilstbusInstitutionContactPermitType = ilstbusInstitutionContactPermitType;
                    }
                }
                LoadInitialInstitutionContactPermitType(ibusInstitutionContacts.ilstbusInstitutionContactPermitType);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialInstitutionContactPermitType(List<busInstitutionContactPermitType> lstbusInstitutionContactPermitType)
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(InstitutionRegistrationConstants.InstitutionRegistration.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusInstitutionContacts.ilstbusInstitutionContactPermitType == null)
                    {
                        ibusInstitutionContacts.ilstbusInstitutionContactPermitType = new List<busInstitutionContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(lstbusInstitutionContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busInstitutionContactPermitType lbusInstitutionContactPermitType = new busInstitutionContactPermitType();
                            lbusInstitutionContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusInstitutionContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusInstitutionContactPermitType.idoBase.institution_contact_id = ibusInstitutionContacts.idoBase.institution_contact_id;
                            ibusInstitutionContacts.ilstbusInstitutionContactPermitType.Add(lbusInstitutionContactPermitType);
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

        private bool CheckPermitTypeAlreadyExists(List<busInstitutionContactPermitType> ilstbusInstitutionContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusInstitutionContactPermitType != null && ilstbusInstitutionContactPermitType.Count > 0)
                {
                    busInstitutionContactPermitType lbusInstitutionContactPermitType = ilstbusInstitutionContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusInstitutionContactPermitType != null)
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
