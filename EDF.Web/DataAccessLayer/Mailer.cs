using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class Mailer
    {

        // For Local
        //public static void SendMail(string to, string cc, string subject, string templateFile, Dictionary<string, string> replacements)
        //{
        //    try
        //    {
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        //        string smtpServer = ConfigurationManager.AppSettings["SmtpPrimaryMailServer"];
        //        string senderEmail = ConfigurationManager.AppSettings["SenderEmail"];
        //        string senderPass = ConfigurationManager.AppSettings["SenderPass"];
        //        int port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
        //        bool isSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSsl"]);

        //        string templatePath = ConfigurationManager.AppSettings["email_template_path"];
        //        string mailBody = File.ReadAllText(Path.Combine(templatePath, templateFile));

        //        // Replace all placeholders dynamically
        //        foreach (var item in replacements)
        //        {
        //            mailBody = mailBody.Replace(item.Key, item.Value);
        //        }

        //        using (var message = new MailMessage())
        //        {
        //            message.From = new MailAddress(senderEmail);
        //            message.To.Add(to);

        //            if (!string.IsNullOrEmpty(cc))
        //                message.CC.Add(cc);

        //            message.Subject = subject;
        //            message.Body = mailBody;
        //            message.IsBodyHtml = true;

        //            using (var smtp = new SmtpClient(smtpServer, port))
        //            {
        //                smtp.Credentials = new NetworkCredential(senderEmail, senderPass);
        //                smtp.EnableSsl = isSsl;
        //                smtp.Send(message);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        CommonHelper.write_log("Mail Error: " + ex.Message);
        //    }
        //}

        //public static void SendMail1(string to, string cc, string subject, string templateFile, string bodyReplacement)
        //{
        //    try
        //    {
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        string smtpServer = ConfigurationManager.AppSettings["SmtpPrimaryMailServer"];
        //        string senderEmail = ConfigurationManager.AppSettings["SenderEmail"];
        //        string senderPass = ConfigurationManager.AppSettings["SenderPass"];
        //        int port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
        //        bool isSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSsl"]);

        //        // Read HTML template
        //        string templatePath = ConfigurationManager.AppSettings["email_template_path"];
        //        string mailBody = File.ReadAllText(Path.Combine(templatePath, templateFile));

        //        mailBody = mailBody.Replace("{{BODY_CONTENT}}", bodyReplacement);

        //        using (var message = new MailMessage())
        //        {
        //            message.From = new MailAddress(senderEmail);
        //            //message.From = new MailAddress("Durgesh.Patle@Cylsys.com");
        //            message.To.Add(to);

        //            if (!string.IsNullOrEmpty(cc))
        //                message.CC.Add(cc);

        //            message.Subject = subject;
        //            message.Body = mailBody;
        //            message.IsBodyHtml = true;

        //            using (var smtp = new SmtpClient(smtpServer, port))
        //            {
        //                smtp.Credentials = new NetworkCredential(senderEmail, senderPass);
        //                //smtp.EnableSsl = true;

        //                smtp.EnableSsl = isSsl;

        //                // uncomment only Production
        //                smtp.Send(message);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        CommonHelper.write_log("StackTrace: " + ex.StackTrace);
        //        CommonHelper.write_log("Source: " + ex.Source);
        //    }
        //}


        // For UTI UAT / Production 

        public static void SendMail(string to, string cc, string subject, string templateFile, Dictionary<string, string> replacements)
        {
            CommonHelper.write_log("========== SEND MAIL  TRIGGER START ==========");
            CommonHelper.write_log($"To: {to}");

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string smtpServer = ConfigurationManager.AppSettings["SmtpPrimaryMailServer"];
                string senderEmail = ConfigurationManager.AppSettings["SenderEmail"];
                int port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
                bool isSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSsl"]);


                // Read HTML template
                string templatePath = ConfigurationManager.AppSettings["email_template_path"];
                string mailBody = File.ReadAllText(Path.Combine(templatePath, templateFile));

                // Replace all placeholders dynamically
                foreach (var item in replacements)
                {
                    mailBody = mailBody.Replace(item.Key, item.Value);
                }

                using (MailMessage message = new MailMessage())
                {

                    message.From = new MailAddress(senderEmail);
                    message.To.Add(to);

                    if (!string.IsNullOrWhiteSpace(cc))
                        message.CC.Add(cc);

                    message.Subject = subject;
                    message.Body = mailBody;
                    message.IsBodyHtml = true;

                    using (SmtpClient smtp = new SmtpClient(smtpServer, port))
                    {

                        smtp.EnableSsl = isSsl;
                        smtp.UseDefaultCredentials = true;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                        smtp.Send(message);
                    }
                }
                CommonHelper.write_log("✅ Mail sent successfully");
            }
            catch (Exception ex)
            {
                CommonHelper.write_log("Mail Send Failed ❌");
                CommonHelper.write_log("Message: " + ex.Message);
                CommonHelper.write_log("StackTrace: " + ex.StackTrace);

                if (ex.InnerException != null)
                {
                    CommonHelper.write_log("Inner Exception: " + ex.InnerException.Message);
                }

                ExceptionLogging.LogException(ex);
            }
        }

    }
}