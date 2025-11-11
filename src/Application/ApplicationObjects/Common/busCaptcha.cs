using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busCaptcha
    {
        [DataMember]
        public string captchaQuestion { get; set; }

        [DataMember]
        public string answerText { get; set; }

        [DataMember]
        public string captchaImage { get; set; }


        public void GenerateQuestion(ref busCaptcha abusCaptcha)
        {
            if (abusCaptcha != null)
            {
                Random rn = new Random();
                int num = rn.Next(1, 6);
                switch (num)
                {
                    case 1:
                        {
                            abusCaptcha.captchaQuestion = "Enter the first 2 characters.";
                            abusCaptcha.answerText = abusCaptcha.answerText.Substring(0, 2);
                            break;
                        }
                    case 2:
                        {
                            abusCaptcha.captchaQuestion = "Enter the last 2 characters.";
                            abusCaptcha.answerText = abusCaptcha.answerText.Substring(3, 2);
                            break;
                        }
                    case 3:
                        {
                            abusCaptcha.captchaQuestion = "Enter the 1st and 3rd characters.";
                            string answer = abusCaptcha.answerText.Substring(0, 1) + abusCaptcha.answerText.Substring(2, 1);
                            abusCaptcha.answerText = answer;
                            break;
                        }
                    case 4:
                        {
                            abusCaptcha.captchaQuestion = "Enter the first and last characters.";
                            string answer = abusCaptcha.answerText.Substring(0, 1) + abusCaptcha.answerText.Substring(4, 1);
                            abusCaptcha.answerText = answer;
                            break;
                        }
                    case 5:
                        {
                            abusCaptcha.captchaQuestion = "Enter the 2nd and 4th characters.";
                            string answer = abusCaptcha.answerText.Substring(1, 1) + abusCaptcha.answerText.Substring(3, 1);
                            abusCaptcha.answerText = answer;
                            break;
                        }
                    default:
                        {
                            abusCaptcha.captchaQuestion = "Enter the 2nd and 4th characters.";
                            string answer = abusCaptcha.answerText.Substring(1, 1) + abusCaptcha.answerText.Substring(3, 1);
                            abusCaptcha.answerText = answer;
                            break;
                        }
                }
            }
        }
    }
}
