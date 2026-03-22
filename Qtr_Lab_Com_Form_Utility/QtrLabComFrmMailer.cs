using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Qtr_Lab_Com_Form_Utility.Models;
using Npgsql;

namespace Qtr_Lab_Com_Form_Utility
{
    internal class QtrLabComFrmMailer
    {

        #region Send Mailer For Entire Application
        public static void SendMail(string to, string cc, string subject, string bodyReplacement)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string smtpServer = ConfigurationManager.AppSettings["SmtpPrimaryMailServer"];
                string senderEmail = ConfigurationManager.AppSettings["SenderEmail"];
                string senderPass = ConfigurationManager.AppSettings["SenderPass"];
                int port = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
                bool isSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSsl"]);

                // Read HTML template
                //string templatePath = ConfigurationManager.AppSettings["email_template_path"];
                //string mailBody = File.ReadAllText(Path.Combine(templatePath, templateFile));


                //mailBody = mailBody.Replace("{{BODY_CONTENT}}", bodyReplacement);

                string mailBody = bodyReplacement;

                using (var message = new MailMessage())
                {
                    message.From = new MailAddress(senderEmail);
                    message.To.Add(to);

                    if (!string.IsNullOrEmpty(cc))
                        message.CC.Add(cc);

                    message.Subject = subject;
                    message.Body = mailBody;
                    message.IsBodyHtml = true;

                    using (var smtp = new SmtpClient(smtpServer, port))
                    {

                        // For Local 
                        //smtp.Credentials = new NetworkCredential(senderEmail, senderPass);
                        //smtp.EnableSsl = isSsl;

                        //// Production me uncomment karna
                        //smtp.Send(message);

                        // For UTI UAT
                        smtp.EnableSsl = isSsl;                  // false for non-SSL servers
                        smtp.UseDefaultCredentials = true;       //  No authentication
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                        //smtp.Timeout = 100000;                   // optional but recommended

                        smtp.Send(message);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.write_log(
                    $"SendMail FAILED | To={to}, CC={cc}, Subject={subject},  | Error={ex.Message} "
                );
            }

            ErrorLogger.write_log($"SendMail  | To={to}, CC={cc}");
        }
        #endregion

        #region Quarterly Labour Compliance Form Auto Mailer 
        public static List<CMDetailModel> GetPendingComplianceEmployees()
        {
            var employees = new List<CMDetailModel>();

            string connString = ConfigurationManager.ConnectionStrings["mycon"].ConnectionString;

            //string query = "SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_rpt_by_filters(NULL, NULL, 'Not Submitted')";
            //string query = "SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_rpt_by_ftr(NULL, NULL, 'Not Submitted')";
            string query = "SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_not_submitted();";

            bool isTestMode = Convert.ToBoolean(ConfigurationManager.AppSettings["IsTest"]);

            string testCMEmailId = ConfigurationManager.AppSettings["CMEmailId"];
            string testRHEmailId = ConfigurationManager.AppSettings["RHEmailId"];
            string testZHEmailId = ConfigurationManager.AppSettings["ZHEmailId"];

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var emp = new CMDetailModel
                            {
                                CMName = reader["employee_name"]?.ToString(),
                                CMEmail = reader["employee_email"]?.ToString(),

                                ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                ZonalHeadEmail = reader["zonal_head_email"]?.ToString(),

                                RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                RegionalHeadEmail = reader["regional_head_email"]?.ToString(),

                                CurrentFinancialYear = reader["fy_year"]?.ToString(),
                                Quarter = reader["quarter"]?.ToString(),
                                UFCName = reader["zone"]?.ToString(),
                                Status = reader["submission_status"]?.ToString()
                            };

                            //if (!string.Equals(emp.Status, "Not Submitted", StringComparison.OrdinalIgnoreCase))
                            //{
                                employees.Add(emp);
                            //}
                        }
                    }
                }

                if (isTestMode && employees.Any())
                {
                    foreach (var emp in employees)
                    {
                        emp.CMEmail = testCMEmailId;
                        emp.RegionalHeadEmail = testRHEmailId;
                        emp.ZonalHeadEmail = testZHEmailId;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.write_log($"GetPendingComplianceEmployees FAILED | Error={ex.Message} | Stack={ex.StackTrace}");
            }

            return employees;
        }

        public static void SendReminderToCM()
        {
            var employees = GetPendingComplianceEmployees();

            string formLink = ConfigurationManager.AppSettings["FormLink"];

            foreach (var emp in employees)
            {
                string template = GetTemplate("initial_cm_reminder.html");
                string body = template.Replace("{{CM_NAME}}", emp.CMName)
                                      .Replace("{{QUARTER}}", emp.Quarter)
                                      .Replace("{{FORM_LINK}}", formLink);

                string subject = $"Quarterly Labour Compliance Reminder - {emp.Quarter}";

                //SendMail(emp.CMEmail, "", subject, "initial_cm_reminder.html", body);
                SendMail(emp.CMEmail, "", subject, body);
            }
        }

        public static void SendReminderToCMWithRH()
        {
            var employees = GetPendingComplianceEmployees();

            string formLink = ConfigurationManager.AppSettings["FormLink"];

            foreach (var emp in employees)
            {
                string template = GetTemplate("cm_escalation_with_rh_cc.html");

                string body = template.Replace("{{CM_NAME}}", emp.CMName)
                                      .Replace("{{QUARTER}}", emp.Quarter)
                                      .Replace("{{FORM_LINK}}", formLink);

                string subject = $"Immediate Action Required: Labour Compliance Pending - {emp.Quarter}";

                //SendMail(emp.CMEmail, emp.RegionalHeadEmail, subject, "cm_escalation_with_rh_cc.html", body);
                SendMail(emp.CMEmail, emp.RegionalHeadEmail, subject, body);
            }
        }

        public static void SendReminderToRHWithZH()
        {
            var employees = GetPendingComplianceEmployees();

            var grouped = employees.GroupBy(e => new
            {
                e.RegionalHeadName,
                e.RegionalHeadEmail,
                e.ZonalHeadEmail
            });

            foreach (var grp in grouped)
            {
                StringBuilder tableRows = new StringBuilder();
                foreach (var emp in grp)
                {
                    tableRows.AppendLine($"<tr><td>{emp.UFCName}</td><td>{emp.CMName}</td></tr>");
                }

                string template = GetTemplate("rh_reminder_with_zh_cc.html");

                string body = template.Replace("{{RH_NAME}}", grp.Key.RegionalHeadName)
                                      .Replace("{{UFC_TABLE}}", tableRows.ToString());

                string subject = $"Immediate Attention Required: CM Compliance Form Submission Still Pending - {DateTime.Now:MMMM yyyy}";

                SendMail(grp.Key.RegionalHeadEmail, grp.Key.ZonalHeadEmail, subject, body);
            }
        }

        private static string GetTemplate(string file)
        {
            string path = ConfigurationManager.AppSettings["email_template_path"];
            return File.ReadAllText(Path.Combine(path, file));
        }

    }
    #endregion
}
