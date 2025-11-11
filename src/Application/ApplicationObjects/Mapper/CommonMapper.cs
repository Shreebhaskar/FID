using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ApplicationObjects
{
    public static class CommonMapper
    {
        public static bool HasProperty(dynamic obj, string name)
        {
            Type objType = obj.GetType();
            PropertyInfo lpropetyinfo = objType.GetProperty("Msg");
            if (lpropetyinfo != null)
            {
                return true;
            }
            return false;
        }

        public static void SetMessages(busBase abusBase, dynamic Proto)
        {

            if (HasProperty(Proto, "Msg"))
            {
                Proto.Msg = new entIEMessage();
                if (abusBase.errorMsgList != null)
                {
                    foreach (var obj in abusBase.errorMsgList)
                    {
                        entMsgDetail md = new entMsgDetail();
                        md.MsgID = obj.errorID;
                        md.MsgType = (entMessageType)obj.errorMsgType;
                        md.MsgDescription = obj.errorMsg;
                        Proto.Msg.ErrorMessage.Add(md);
                    }
                    if (Proto.Msg.ErrorMessage != null && Proto.Msg.ErrorMessage.Count > 0)
                    {
                        Proto.Msg.HasError = true;
                    }
                }
                if (abusBase.infoMessge != null)
                {
                    entMsgDetail md = new entMsgDetail();
                    md.MsgID = abusBase.infoMessge.errorID;
                    md.MsgType = (entMessageType)abusBase.infoMessge.errorMsgType;
                    md.MsgDescription = "";
                    if (abusBase.infoMessge.errorMsg != null)
                    {
                        md.MsgDescription = (string)abusBase.infoMessge.errorMsg;
                    }
                    Proto.Msg.InfoMessage = md;
                }

            }
        }
    }
}
