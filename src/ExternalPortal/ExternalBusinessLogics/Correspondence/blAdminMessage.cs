using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
   
    [DataContract]
    [Serializable]
    public class blAdminMessage : blBase
    {
        public blAdminMessage(busAdminMessages abusAdminMessages) : base(abusAdminMessages)
        {
            ibusAdminMessages = abusAdminMessages;
            iDLBase = new dlBase(abusAdminMessages.idoBase);
        }

        [DataMember]
        public busAdminMessages ibusAdminMessages { get; private set; }
        public void SaveMobileAdminMessage(busUserMessage abusUserMessage)
        {
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null)
                {
                    if (ibusAdminMessages.idoBase.admin_message_id > 0)
                    {
                        cdoAdminMessage lcdoAdminMessage = dlBase.Select<cdoAdminMessage>(
                        new string[] { "ADMIN_MESSAGE_ID" }, new string[] { "=" },
                        new object[] { ibusAdminMessages.idoBase.admin_message_id }).FirstOrDefault();

                        if (lcdoAdminMessage != null)
                        {
                            ibusAdminMessages.idoBase.created_by = lcdoAdminMessage.created_by;
                            ibusAdminMessages.idoBase.created_date = lcdoAdminMessage.created_date;
                            ibusAdminMessages.idoBase.modified_by = lcdoAdminMessage.modified_by;
                            ibusAdminMessages.idoBase.modified_date = lcdoAdminMessage.modified_date;
                            ibusAdminMessages.idoBase.update_seq = lcdoAdminMessage.update_seq;
                            ibusAdminMessages.idoBase.deleted_flag = lcdoAdminMessage.deleted_flag;
                            ibusAdminMessages.idoBase.iOldColumnValues = lcdoAdminMessage.iOldColumnValues;
                            ibusAdminMessages.idoBase.idoObjState = lcdoAdminMessage.idoObjState;
                        }

                    }

                    if (ibusAdminMessages.userInfo == null)
                    {
                       // ibusAdminMessages.userInfo = new UserInfo();
                        ibusAdminMessages.userInfo.userLoginID = abusUserMessage.idoBase.user_id;
                        ibusAdminMessages.userInfo.UserName = abusUserMessage.idoBase.user_id;
                    }

                    blBase lblBase = new blBase(ibusAdminMessages);
                    lblBase.Save();

                    if (ibusAdminMessages.idoBase != null && ibusAdminMessages.idoBase.admin_message_id > 0 &&
                        abusUserMessage != null && abusUserMessage.idoBase != null && abusUserMessage.idoBase.user_meassage_id > 0)
                    {
                        busUserAdminMessage lbusUserAdminMessage = new busUserAdminMessage();
                        lbusUserAdminMessage.idoBase.admin_message_id = ibusAdminMessages.idoBase.admin_message_id;
                        lbusUserAdminMessage.idoBase.user_meassage_id = abusUserMessage.idoBase.user_meassage_id;
                        lbusUserAdminMessage.idoBase.user_id = abusUserMessage.idoBase.user_id;
                        lbusUserAdminMessage.idoBase.user_full_name = abusUserMessage.idoBase.user_full_name;

                        //lbusUserAdminMessage.userInfo = new UserInfo();
                        lbusUserAdminMessage.userInfo = abusUserMessage.userInfo;
                        blBase lblMobileAdminMessageSenderList = new blBase(lbusUserAdminMessage);
                        lblMobileAdminMessageSenderList.Save();
                    }
                }
            }
            catch (Exception ex)
            { throw ex; }
        }
    }
}
