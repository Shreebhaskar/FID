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
    public class blEmployerContacts : blBase
    {
        public blEmployerContacts(busEmployerContacts abusEmployerContacts) : base(abusEmployerContacts)
        {
            ibusEmployerContacts = abusEmployerContacts;
            iDLBase = new dlBase(abusEmployerContacts.idoBase);
        }

        [DataMember]
        public busEmployerContacts ibusEmployerContacts { get; private set; }

        public void OpenEmployerContact()
        {
            try
            {
                if (ibusEmployerContacts?.idoBase?.employer_contact_id > 0)
                {
                    Open();
                    ibusEmployerContacts.ientAddress = LoadAddress(ibusEmployerContacts.idoBase.address_id);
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

        internal void SaveEmployerContact()
        {
            try
            {

                Save();

                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    LoadEmployerContactPermitType();
                    if (ibusEmployerContacts.ilstbusEmployerContactPermitType != null && ibusEmployerContacts.ilstbusEmployerContactPermitType.Count > 0)
                    {
                        foreach (var obj in ibusEmployerContacts.ilstbusEmployerContactPermitType)
                        {
                            obj.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                            obj.idoBase.is_checked = MasterConstants.YesConst;
                            blEmployerContactPermitType lblEmployerContactPermitType = new blEmployerContactPermitType(obj);
                            lblEmployerContactPermitType.SaveEmployerContactPermitType();

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void SaveEmployerContactPermitType()
        {
            try
            {

                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    LoadEmployerContactPermitType();
                    if (ibusEmployerContacts.ilstbusEmployerContactPermitType != null && ibusEmployerContacts.ilstbusEmployerContactPermitType.Count > 0)
                    {
                        foreach (var obj in ibusEmployerContacts.ilstbusEmployerContactPermitType)
                        {
                            obj.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                            obj.idoBase.is_checked = MasterConstants.YesConst;
                            blEmployerContactPermitType lblEmployerContactPermitType = new blEmployerContactPermitType(obj);
                            lblEmployerContactPermitType.SaveEmployerContactPermitType();

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void SaveEmployerContactPermitTypeForClearExemption()
        {
            try
            {

                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    LoadEmployerContactPermitType();
                    if (ibusEmployerContacts.ilstbusEmployerContactPermitType != null && ibusEmployerContacts.ilstbusEmployerContactPermitType.Count > 0)
                    {
                        foreach (var obj in ibusEmployerContacts.ilstbusEmployerContactPermitType)
                        {
                            if (obj.idoBase.contact_permit_type_value == PermitApplicationConstants.PermitApplication.exemption_category)                                
                            {

                                obj.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                                obj.idoBase.is_checked = MasterConstants.NoConst;
                                blEmployerContactPermitType lblEmployerContactPermitType = new blEmployerContactPermitType(obj);
                                lblEmployerContactPermitType.SaveEmployerContactPermitType();
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void LoadEmployerContactPermitType()
        {
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    List<busEmployerContactPermitType> ilstbusEmployerContactPermitType = dlBase.Select<busEmployerContactPermitType>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_contact_id });
                    if (ilstbusEmployerContactPermitType != null && ilstbusEmployerContactPermitType.Count > 0)
                    {
                        ibusEmployerContacts.ilstbusEmployerContactPermitType = ilstbusEmployerContactPermitType;
                    }
                }
                LoadInitialEmployerContactPermitType(ibusEmployerContacts.ilstbusEmployerContactPermitType);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmployerContactPermitType(List<busEmployerContactPermitType> alstbusEmployerContactPermitType)
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerConstants.Employer.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" },
                 new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_id }).FirstOrDefault();

                    if (ibusEmployerContacts.ilstbusEmployerContactPermitType == null)
                    {
                        ibusEmployerContacts.ilstbusEmployerContactPermitType = new List<busEmployerContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(alstbusEmployerContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busEmployerContactPermitType lbusEmployerContactPermitType = new busEmployerContactPermitType();
                            lbusEmployerContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusEmployerContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusEmployerContactPermitType.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                            ibusEmployerContacts.ilstbusEmployerContactPermitType.Add(lbusEmployerContactPermitType);
                        }
                    }
                    if (lcdoEmployer != null && (lcdoEmployer.is_applicable_for_applying_exemption == null || lcdoEmployer.is_applicable_for_applying_exemption == "N"))
                    {
                       
                            var itemsToRemove = ibusEmployerContacts.ilstbusEmployerContactPermitType
                                   .Where(x => x.idoBase.contact_permit_type_value == PermitApplicationConstants.PermitApplication.exemption_category)
                                      .ToList();

                            foreach (var item in itemsToRemove)
                            {
                                ibusEmployerContacts.ilstbusEmployerContactPermitType.Remove(item);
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

        private bool CheckPermitTypeAlreadyExists(List<busEmployerContactPermitType> ilstbusEmployerContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusEmployerContactPermitType != null && ilstbusEmployerContactPermitType.Count > 0)
                {
                    busEmployerContactPermitType lbusEmployerContactPermitType = ilstbusEmployerContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusEmployerContactPermitType != null)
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
