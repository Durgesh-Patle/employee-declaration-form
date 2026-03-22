using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using Npgsql;
using System.IO;
using Org.BouncyCastle.Asn1.Mozilla;


namespace EDF.Web.DataAccessLayer.ExitDeclaration
{
    public class DALApproveRejectUndertakingform
    {
        public List<ExitDeclarationFormVM> GetUndertakingFormList()
        {
            List<ExitDeclarationFormVM> employees = new List<ExitDeclarationFormVM>();
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    string query = "SELECT * FROM public.edf_fn_get_exit_dec_undertaking_form_list_all()";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        con.Open();
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ExitDeclarationFormVM emp = new ExitDeclarationFormVM
                                {
                                    id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    last_place_of_posting = reader["last_place_of_posting"]?.ToString(),

                                    date_of_appointment = reader["date_of_appointment"] != DBNull.Value ? (DateTime?)reader["date_of_appointment"] : null,

                                    mobile_no = reader["contact_number"]?.ToString(),
                                    alternate_contact_no = reader["alternate_contact_number"]?.ToString(),
                                    personal_email_id = reader["personalemailaddress"]?.ToString(),
                                    permanent_address = reader["permanent_address"]?.ToString(),
                                    current_address = reader["current_address"]?.ToString(),

                                    date_of_relieving = reader["date_of_relieving"] != DBNull.Value ? (DateTime?)reader["date_of_relieving"] : null,

                                    total_period_of_service = reader["total_period_of_service"]?.ToString(),
                                    separation_id = reader["sepration_type_id"] != DBNull.Value ? Convert.ToInt32(reader["sepration_type_id"]) : 0,
                                    separation_type = reader["separation_type_name"]?.ToString(),
                                    created_by = reader["created_by"]?.ToString(),
                                    created_date = reader["created_date"] != DBNull.Value ? (DateTime)reader["created_date"] : DateTime.Now,
                                    is_save_for_later = reader["is_save_for_later"] != DBNull.Value ? Convert.ToBoolean(reader["is_save_for_later"]) : false,
                                    IsApproved = reader["is_approved"] != DBNull.Value ? Convert.ToBoolean(reader["is_approved"]) : (bool?)null
                                };

                                employees.Add(emp);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                CommonHelper.write_log($"Error occurred while fetching Undertaking Form List:  GetUndertakingFormList() + {ex.Message}");
            }

            return employees;
        }

        public ResponseModel UndertakingFormAppRejAction(int id, string empcd, bool approved, string remarks)
        {
            var response = new ResponseModel();
            DALUndertakingForm objForm = new DALUndertakingForm();
            string employeeCode = UserManager.User.employeecode;
            bool isTest = Convert.ToBoolean(ConfigurationManager.AppSettings["IsTest"]);
            string testEmail = ConfigurationManager.AppSettings["TestEmail"];
            string FormLink = ConfigurationManager.AppSettings["FormLink"];

            try
            {
                string resultMessage;

                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT edf_fn_update_undertaking_frm_isapprove_status(@p_id, @p_is_approved, @p_employeecode, @p_date, @p_rejected_remarks)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_is_approved", approved);
                        cmd.Parameters.AddWithValue("p_employeecode", employeeCode);
                        cmd.Parameters.AddWithValue("p_date", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("p_rejected_remarks", remarks ?? (object)DBNull.Value);

                        resultMessage = cmd.ExecuteScalar()?.ToString();
                    }
                }

                response.Status = true;
                response.Message = resultMessage;

                if (approved == false && resultMessage != null && resultMessage.Contains("successfully"))
                {
                    var empdetails = objForm.GetEmployeeDetailsAutofilled(empcd);
                    string employeeEmail = empdetails.First().employee_email;

                    if (isTest)
                    {
                        employeeEmail = testEmail;
                    }

                    if (!string.IsNullOrEmpty(employeeEmail))
                    {
                        //string subject = "Undertaking Form Rejected";
                        string subject = "Action Required: Rejected Undertaking Form";
                        string templateFile = "undertaking_form_reject_temp.html";
                        //string bodyReplacement = $"Your undertaking form (ID: {id}) has been rejected by {employeeCode} on {DateTime.UtcNow:dd-MMM-yyyy HH:mm}." +
                        //                         (string.IsNullOrEmpty(remarks) ? "" : $" Remarks: {remarks}");

                        var replacements = new Dictionary<string, string>
                                            {
                                                { "{{REMARKS}}", string.IsNullOrEmpty(remarks) ? "No remarks provided." : remarks },
                                                { "{{FORM_URL}}", FormLink + "?id=" + id }
                                            };


                        Mailer.SendMail(employeeEmail, "", subject, templateFile, replacements);
                    }
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                CommonHelper.write_log($"Error: UndertakingFormAppRejAction()  + {ex.Message}");
            }

            return response;
        }

    }
}