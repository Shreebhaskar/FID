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
    public class blEmbassyRegistrationContact : blBase
    {
        public blEmbassyRegistrationContact(busEmbassyRegistrationContacts abusEmbassyRegistrationContact) : base(abusEmbassyRegistrationContact)
        {
            ibusEmbassyRegistrationContact = abusEmbassyRegistrationContact;
            iDLBase = new dlBase(abusEmbassyRegistrationContact.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationContacts ibusEmbassyRegistrationContact { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CheckPrimaryContactContactNumberifAlreadyExists()
        {
            try
            {
                //cdoEmbassyRegistrationContact lcdoEmbassyRegistrationContact = dlBase.Select<cdoEmbassyRegistrationContact>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "AGENT_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmbassyRegistrationContact.idoBase.contact_phone_number, ibusEmbassyRegistrationContact.idoBase.embassy_registration_contact_id }
                //    ).FirstOrDefault();
                if(ibusEmbassyRegistrationContact.errorMsgList == null)
                {
                    ibusEmbassyRegistrationContact.errorMsgList = new List<uMessage>();
                }

                string quert = @"select ec.* from APP_AGENT_REGISTRATION_CONTACT EC with(nolock)
                                join APP_AGENT_REGISTRATION er with(nolock) on  ec.AGENT_REGISTRATION_ID = er.AGENT_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.AGENT_REGISTRATION_CONTACT_ID != @AGENT_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistrationContacts lcdoEmbassyRegistrationContact = dlBase.Select<busEmbassyRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@AGENT_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusEmbassyRegistrationContact.idoBase.contact_phone_number, ibusEmbassyRegistrationContact.idoBase.embassy_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoEmbassyRegistrationContact != null && lcdoEmbassyRegistrationContact.idoBase.embassy_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2510);// Entered Phone Number already used by another Embassy Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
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
                if (ibusEmbassyRegistrationContact.errorMsgList == null)
                    ibusEmbassyRegistrationContact.errorMsgList = new List<uMessage>();

                string quert = @"select ec.* from APP_EMBASSY_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_EMBASSY_REGISTRATION er with(nolock) on  ec.EMBASSY_REGISTRATION_ID = er.EMBASSY_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.EMBASSY_REGISTRATION_CONTACT_ID != @EMBASSY_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmbassyRegistrationContacts lcdoEmbassyRegistrationContact = dlBase.Select<busEmbassyRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@EMBASSY_REGISTRATION_CONTACT_ID" },
                    new object[] { ibusEmbassyRegistrationContact.idoBase.contact_mail_id, ibusEmbassyRegistrationContact.idoBase.embassy_registration_contact_id }
                   ).FirstOrDefault();

                if (lcdoEmbassyRegistrationContact != null && lcdoEmbassyRegistrationContact.idoBase.embassy_registration_contact_id > 0)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4502);// Entered Email already used by another Embassy Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveEmbassyRegistrationPrimaryContact()
        {
            try
            {
                if (ibusEmbassyRegistrationContact != null && ibusEmbassyRegistrationContact.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                  CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusEmbassyRegistrationContact.errorMsgList == null || ibusEmbassyRegistrationContact.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusEmbassyRegistrationContact.idoBase.contact_designation, EmbassyRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusEmbassyRegistrationContact.idoBase.contact_designation = EmbassyRegistrationConstants.Contacts.Primary_Contact_Description;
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
                if (ibusEmbassyRegistrationContact.errorMsgList == null)
                    ibusEmbassyRegistrationContact.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContact.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2512);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContact.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2513);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContact.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2514);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContact.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2515);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationContact.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2516);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmbassyRegistrationContact.errorMsgList.Add(luMessage);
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

                ibusEmbassyRegistrationContact.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmbassyRegistrationContact.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmbassyRegistrationContact.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmbassyRegistrationContact.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmbassyRegistrationContact.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmbassyRegistrationContact.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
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

                return ibusEmbassyRegistrationContact.ientAddress;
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
                if (ibusEmbassyRegistrationContact.errorMsgList == null || ibusEmbassyRegistrationContact.errorMsgList.Count == 0)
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
                if (ibusEmbassyRegistrationContact.ientAddress != null)
                {
                    ibusEmbassyRegistrationContact.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusEmbassyRegistrationContact.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Embassy_Registration_Primary_Contact;

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusEmbassyRegistrationContact.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusEmbassyRegistrationContact.ientAddress);

                    if (ibusEmbassyRegistrationContact.ientAddress != null && ibusEmbassyRegistrationContact.ientAddress.AddressId > 0 &&
                       ibusEmbassyRegistrationContact.ientAddress.UpdateSeq == 0)
                    {
                        ibusEmbassyRegistrationContact.idoBase.contact_address_id = ibusEmbassyRegistrationContact.ientAddress.AddressId;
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
