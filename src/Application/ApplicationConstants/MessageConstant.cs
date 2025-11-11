using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
   
    public static class MessageConstant
    {

        public const string  OrganizationName = "2504"; // Organization Name Cannot be Empty

        public const string EmailID = "2508"; // EmailID Cannot be Empty

        public const string  ContactNumber = "2509"; // Contact Number Cannot be Empty

        public const string OrganizationNameAlredayExist = "2503";

        public const string EmailIDAlreadyExist = "2502";

        public const string ContactNumberAlreadyExist = "2510";

        


        public static class PermitApplication
        {
            public const int Please_check_the_Preferred_Title_checkbox_before_continuing_3503 = 3503;
            public const int Please_select_your_gender_3504= 3204;
            public const int Nationalityisblacklisted_3505 = 3505;
            public const int CountryofPassportisblacklisted_3506 = 3506;
            public const int PlaceofIssueisblacklisted_3507 = 3507;
        }
        public static class Message
        {
            public const int Message_Status_Id = 1014; //meassage_status_id 
            public const int Message_Category_Id = 1015;//Message_Category_iD 
            public const int Message_Type_Id = 1015;//Message_Category_iD 
            public const int Delivery_Status_Id = 1015;//Message_Category_iD 
            public const int Send_To_Type_id = 1016;//Send_To_Type_id 
            public const string Message_Status_UnRead = "UNRED";
            public const string Message_Type_Receive = "RECVE";
            public const string Delivery_Status_Received = "RECVD";
            public const string Message_Type_Send = "SEND";
            public const string Send_To_Specific_User = "SPURS";
            public const string Message_Status_Read = "READ";
            public const string Delivery_Status_New = "NEW";

            public static int Message_Configuration_Id = 1018;
            public static string Message_Config_Const = "MSGCF";
            public static string BodyMaxCharacterSize_MetadataName = "BodyMaxCharacterSize";
            public const string Reply_Message_Category_Value = "NOTFN";
            public static string CategoryValueForReply_MetadataName = "CategoryValueForReply";
            public const string Delivery_Status_Sent = "SENT";
            public static string Message_Delivery_Status_Received = "RECVD";
            public static string TotalMessageCountToSHow_MetadataName = "TotalMessageCountToSHow";
            public static string Message_Delivery_Status_Sent = "SENT";
            public static string Message_Status_Unread = "UNRED";
            public static string Message_Delivery_Status_New = "NEW";
            public static string Message_Send_To_SpecificMember = "SPURS";


        }
        public static class StoredProcudures
        {
            public const string SP_SendMessageToAllMobileAppUsers = "SP_SendMessageToAllMobileAppUsers";// sp not wriiten

        }






    }

}
