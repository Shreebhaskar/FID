using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class blInstitutionRegistrationContact : blBase
    {
        public blInstitutionRegistrationContact(busInstitutionRegistrationContacts abusInstitutionRegistrationContact) : base(abusInstitutionRegistrationContact)
        {
            ibusInstitutionRegistrationContact = abusInstitutionRegistrationContact;
            iDLBase = new dlBase(abusInstitutionRegistrationContact.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationContacts ibusInstitutionRegistrationContact { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CheckPrimaryContactContactNumberifAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistrationContact lcdoInstitutionRegistrationContact = dlBase.Select<cdoInstitutionRegistrationContact>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "AGENT_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusInstitutionRegistrationContact.idoBase.contact_phone_number, ibusInstitutionRegistrationContact.idoBase.institution_registration_contact_id }
                //    ).FirstOrDefault();
                if(ibusInstitutionRegistrationContact.errorMsgList == null)
                {
                    ibusInstitutionRegistrationContact.errorMsgList = new List<uMessage>();
                }

                string quert = @"select ec.* from APP_AGENT_REGISTRATION_CONTACT EC with(nolock)
                                join APP_AGENT_REGISTRATION er with(nolock) on  ec.AGENT_REGISTRATION_ID = er.AGENT_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.AGENT_REGISTRATION_CONTACT_ID != @AGENT_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistrationContacts lcdoInstitutionRegistrationContact = dlBase.Select<busInstitutionRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@AGENT_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusInstitutionRegistrationContact.idoBase.contact_phone_number, ibusInstitutionRegistrationContact.idoBase.institution_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoInstitutionRegistrationContact != null && lcdoInstitutionRegistrationContact.idoBase.institution_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2510);// Entered Phone Number already used by another Institution Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckPrimaryContactEmailifAlreadyExists()
        {
            try
            {
                if (ibusInstitutionRegistrationContact.errorMsgList == null)
                    ibusInstitutionRegistrationContact.errorMsgList = new List<uMessage>();

                string quert = @"select ec.* from APP_INSTITUTION_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_INSTITUTION_REGISTRATION er with(nolock) on  ec.INSTITUTION_REGISTRATION_ID = er.INSTITUTION_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.INSTITUTION_REGISTRATION_CONTACT_ID != @INSTITUTION_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistrationContacts lcdoInstitutionRegistrationContact = dlBase.Select<busInstitutionRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@INSTITUTION_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusInstitutionRegistrationContact.idoBase.contact_mail_id, ibusInstitutionRegistrationContact.idoBase.institution_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoInstitutionRegistrationContact != null && lcdoInstitutionRegistrationContact.idoBase.institution_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5026);// Entered Email already used by another Institution Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveInstitutionRegistrationPrimaryContact()
        {
            try
            {
                if (ibusInstitutionRegistrationContact != null && ibusInstitutionRegistrationContact.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                  CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusInstitutionRegistrationContact.errorMsgList == null || ibusInstitutionRegistrationContact.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusInstitutionRegistrationContact.idoBase.contact_designation, InstitutionRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusInstitutionRegistrationContact.idoBase.contact_designation = InstitutionRegistrationConstants.Contacts.Primary_Contact_Description;
                        //}

                        Save();

                        SavePrimaryContactAddress();

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void ValidateEnteredContactdetails()
        {
            try
            {
                if (ibusInstitutionRegistrationContact.errorMsgList == null)
                    ibusInstitutionRegistrationContact.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContact.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2512);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContact.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2513);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContact.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2514);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContact.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2515);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContact.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2516);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress SetDefaultValuesBasedOnAddressType()
        {
            try
            {
                //entAddress lentAddress = new entAddress();

                ibusInstitutionRegistrationContact.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusInstitutionRegistrationContact.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusInstitutionRegistrationContact.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusInstitutionRegistrationContact.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusInstitutionRegistrationContact.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusInstitutionRegistrationContact.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
                //ientAddress.AddressTypeId = MasterConstants.Address.Type.Address_Type_Id;
                //ientAddress.CountryId = MasterConstants.Address.Country_Id;
                //ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                //ientAddress.IslandId = MasterConstants.Address.Island_Id;
                //ientAddress.LocationId = MasterConstants.Address.Location_Id;
                //ientAddress.MunicipalityId = MasterConstants.Address.Municipality_Id;
                //ientAddress.AddressType = MasterConstants.Address.Is_Local_Address;


                //if (string.Equals(ientAddress.IsForeigner,CommonConstants.Common.Is_Foreigner))
                //{
                //    ientAddress.MunicipalityValue = string.Empty;
                //    ientAddress.LocationValue = string.Empty;
                //    ientAddress.IslandValue = string.Empty;
                //    ientAddress.ProvinceValue = string.Empty;
                //}
                //else if (string.Equals(ientAddress.IsForeigner, CommonConstants.Common.Is_Local))
                //{
                //    ientAddress.MunicipalityCity = string.Empty;
                //    ientAddress.LocationCountry = string.Empty;
                //    ientAddress.IslandDistrict = string.Empty;
                //    ientAddress.ProvinceState = string.Empty;
                //    ientAddress.Country = string.Empty;
                //}

                return ibusInstitutionRegistrationContact.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEntereddetailsAlreadyintheSystem()
        {
            try
            {
                if (ibusInstitutionRegistrationContact.errorMsgList == null || ibusInstitutionRegistrationContact.errorMsgList.Count == 0)
                {
                    CheckPrimaryContactEmailifAlreadyExists();

                    //CheckPrimaryContactContactNumberifAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SavePrimaryContactAddress()
        {
            try
            {
                if (ibusInstitutionRegistrationContact.ientAddress != null)
                {
                    ibusInstitutionRegistrationContact.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusInstitutionRegistrationContact.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Institution_Registration_Primary_Contact;

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusInstitutionRegistrationContact.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusInstitutionRegistrationContact.ientAddress);

                    if (ibusInstitutionRegistrationContact.ientAddress != null && ibusInstitutionRegistrationContact.ientAddress.AddressId > 0 &&
                       ibusInstitutionRegistrationContact.ientAddress.UpdateSeq == 0)
                    {
                        ibusInstitutionRegistrationContact.idoBase.contact_address_id = ibusInstitutionRegistrationContact.ientAddress.AddressId;
                        Save();
                    }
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
