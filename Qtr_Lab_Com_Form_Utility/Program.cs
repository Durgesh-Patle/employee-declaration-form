using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Qtr_Lab_Com_Form_Utility
{
    public class MailUtility
    {

        static void Main(string[] args)
        {
            bool triggerMailToCM = Convert.ToBoolean(ConfigurationManager.AppSettings["TriggerMailToCM"]);
            bool triggerMailToCMWithRH = Convert.ToBoolean(ConfigurationManager.AppSettings["TriggerMailToCMWithRH"]);
            bool triggerMailToRHWithZH = Convert.ToBoolean(ConfigurationManager.AppSettings["TriggerMailToRHWithZH"]);

            Console.WriteLine("=== Quarterly Compliance Mailer Started ===");

            if (triggerMailToCM)
            {
                TriggerMailToCM();
            }

            if (triggerMailToCMWithRH)
            {
                TriggerMailToCMWithRH();
            }

            if (triggerMailToRHWithZH)
            {
                TriggerMailToRHWithZH();
            }

            Console.WriteLine("=== Quarterly Compliance Mailer Complated ===");
        }

        public static string TriggerMailToCM()
        {
            QtrLabComFrmMailer.SendReminderToCM();
            return "Send Reminder To CM Complated !!.";
        }

        public static string TriggerMailToCMWithRH()
        {
            QtrLabComFrmMailer.SendReminderToCMWithRH();
            return "Send Reminder To CM With RH Complated !!.";
        }

        public static string TriggerMailToRHWithZH()
        {
            QtrLabComFrmMailer.SendReminderToRHWithZH();
            return "Send Reminder To RH With ZH Complated !!.";
        }

    }
}