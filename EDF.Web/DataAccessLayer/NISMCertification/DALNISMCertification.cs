using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.Models;
using EDF.Web.Models.NISMCertification;
using EDF.Web.Models.Nomination;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Numerics;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.DataAccessLayer.NISMCertification
{
    public class DALNISMCertification
    {

        //public static void SendMail(string to, string cc, string subject, string templateFile, string bodyReplacement)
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
        //                //smtp.Credentials = new NetworkCredential(senderEmail, senderPass);
        //                //smtp.EnableSsl = true;
        //                //// uncomment only Production
        //                //smtp.Send(message);

        //                smtp.UseDefaultCredentials = true;  
        //                smtp.EnableSsl = isSsl;              // usually false
        //                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        //                smtp.Send(message);
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //    }
        //}


        public List<EmployeesListModel> GetEmployeeList(string certName)
        {
            var res = new List<EmployeesListModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_employees_by_cert_name(@cert_name_param)", con))
                    {
                        cmd.Parameters.AddWithValue("cert_name_param", certName);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var emp = new EmployeesListModel
                                {
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    employeeid = reader["employeeid"] != DBNull.Value
                                                 ? new BigInteger(Convert.ToInt64(reader["employeeid"]))
                                                 : BigInteger.Zero,
                                    is_active = reader.GetBoolean(reader.GetOrdinal("is_active"))

                                };
                                res.Add(emp);
                            }
                        }
                    }

                }

                return res;
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return res;
            }
        }


        public ResponseModel SaveNismCertNtElgEmployee(string certName, string employeeCode, Boolean IsActive)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;
            DALUndertakingForm objForm = new DALUndertakingForm();

            var empdetails = objForm.GetEmployeeDetailsAutofilled(employeeCode).FirstOrDefault();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_insert_or_update_nism_cert_exception(@p_employeecode, @p_employeename, @p_email, @p_department,@p_created_by,@p_created_date,@p_is_active,@p_cert_name)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employeecode", empdetails.employeecode);
                        cmd.Parameters.AddWithValue("@p_employeename", empdetails.employeecode);
                        cmd.Parameters.AddWithValue("@p_email", empdetails.employee_email);
                        cmd.Parameters.AddWithValue("@p_department", empdetails.department);
                        //cmd.Parameters.AddWithValue("@p_employeeid", DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_created_by", empcode);
                        cmd.Parameters.AddWithValue("@p_created_date", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("@p_is_active", IsActive);
                        cmd.Parameters.AddWithValue("@p_cert_name", certName);

                        cmd.ExecuteNonQuery();
                    }
                    response.Status = true;
                    response.Message = "Employee record saved/updated successfully.";
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public ResponseModel SaveNismCertificationName(string certification_name, string department_ids, string department_names)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        //"SELECT public.edf_fn_insert_nism_certification_names_mast(@p_certification_name, @p_created_by, @p_is_active, @p_created_date)", con))
                        "SELECT public.edf_fn_insert_nism_certification_names_mast(@p_certification_name, @p_department_id, @p_department_name, @p_created_by, @p_is_active, @p_created_date)", con))

                    {
                        cmd.Parameters.AddWithValue("@p_certification_name", certification_name);
                        cmd.Parameters.AddWithValue("@p_department_id", department_ids);
                        cmd.Parameters.AddWithValue("@p_department_name", department_names);

                        cmd.Parameters.AddWithValue("@p_created_by", empcode);
                        cmd.Parameters.AddWithValue("@p_is_active", true);
                        cmd.Parameters.AddWithValue("@p_created_date", DateTime.UtcNow);

                        var newId = cmd.ExecuteScalar();
                        response.Status = newId != null;
                        response.Message = response.Status
                            ? "NISM Certification Name saved successfully!"
                            : "Failed to save certification.";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public List<NismCertificationModel> GetAllCertificationNames()
        {
            var certifications = new List<NismCertificationModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_nism_certification_names_mast()", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                certifications.Add(new NismCertificationModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Cert_Name = reader.GetString(reader.GetOrdinal("certification_name")),
                                    Department_Id = reader.GetString(reader.GetOrdinal("department_id")),
                                    Department_Name = reader.GetString(reader.GetOrdinal("department_name")),
                                    //CreatedBy = reader.GetString(reader.GetOrdinal("created_by")),
                                    //CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date")),
                                    Is_Active = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return certifications;
        }


        public ResponseModel IsActiveNismNames(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_nism_cert_name_is_active(@p_id, @p_is_active)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);
                        //cmd.Parameters.AddWithValue("p_modify_by", modifyBy);
                        //cmd.Parameters.AddWithValue("p_modify_date", DateTime.UtcNow);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }


        public bool CheckNISMCertRecordExists(string empcode, string nismType)
        {
            string query = "SELECT COUNT(1) FROM edf_tbl_nism_cert_details_save WHERE employeecode = @empcode and nismtype = @nismType";

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@empcode", empcode.Trim());
                    //cmd.Parameters.AddWithValue("@nismType", nismType.Trim());
                    cmd.Parameters.AddWithValue("@nismType", string.IsNullOrEmpty(nismType) ? (object)DBNull.Value : nismType);

                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return false;
            }
        }


        public string GetNismCertStatusMessage(string empcode, string nismType)
        {
            string query = "SELECT public.edf_nism_fn_get_nism_cert_status(@empcode, @p_nismtype);";

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@empcode", empcode);
                    // cmd.Parameters.AddWithValue("@p_nismtype", nismType);
                    cmd.Parameters.AddWithValue("@p_nismtype", string.IsNullOrEmpty(nismType) ? (object)DBNull.Value : nismType);

                    con.Open();

                    var result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? result.ToString() : string.Empty;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return string.Empty;
            }
        }


        public string GetLatestCertificateStatus(string empcode, string nismType)
        {
            string query = "SELECT public.edf_nism_fn_get_latest_certificate_status(@empcode, @p_nismtype);";

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@empcode", empcode);
                    // cmd.Parameters.AddWithValue("@p_nismtype", nismType);
                    cmd.Parameters.AddWithValue("@p_nismtype", string.IsNullOrEmpty(nismType) ? (object)DBNull.Value : nismType);

                    con.Open();

                    var result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? result.ToString() : string.Empty;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return string.Empty;
            }
        }



        //public DateTime? GetLatestCertificateTillDate(string empcode)
        //{
        //    string query = @"
        //        SELECT MAX(tilldate)
        //        FROM edf_tbl_nism_cert_details_save
        //        WHERE employeecode = @empcode";

        //    try
        //    {
        //        using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
        //        using (var cmd = new NpgsqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@empcode", empcode.Trim());
        //            con.Open();
        //            var result = cmd.ExecuteScalar();
        //            if (result != DBNull.Value && result != null)
        //                return Convert.ToDateTime(result);

        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        return null;
        //    }
        //}


        //public bool GetReimbursementEligiableEmp(string empcode)
        //{
        //     string query = @"
        //        SELECT MAX(tilldate)
        //        FROM edf_tbl_nism_cert_details_save
        //        WHERE employeecode = @empcode";

        //    try
        //    {
        //        using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
        //        using (var cmd = new NpgsqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@empcode", empcode.Trim());
        //            con.Open();

        //            var result = cmd.ExecuteScalar();
        //            if (result != DBNull.Value && result != null)
        //            {
        //                DateTime tillDate = Convert.ToDateTime(result);
        //                DateTime today = DateTime.Today;
        //                DateTime sixMonthsBefore = today.AddMonths(-6);

        //                // Reimbursement eligible only if TillDate is within last 6 months
        //                return tillDate >= sixMonthsBefore && tillDate <= today;
        //            }

        //            // No record exists → not eligible
        //            return false;
        //        }
        //    }
        //    catch (NpgsqlException ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        return false;
        //    }
        //}


        public List<CertificationNamesModel> GetActiveNISMCertNames()
        {
            var certNames = new List<CertificationNamesModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM get_active_nism_certification_names()";

                    using (var cmd = new NpgsqlCommand(query, con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            certNames.Add(new CertificationNamesModel
                            {
                                cert_name_id = rdr["id"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["id"]),
                                cert_name = rdr["certification_name"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return certNames;
        }


        public List<DepartmentModel> GetDepartmentList()
        {
            var departments = new List<DepartmentModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM edf_fn_get_department_names()";

                    using (var cmd = new NpgsqlCommand(query, con))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            departments.Add(new DepartmentModel
                            {
                                DepartmentId = rdr["department_id"].ToString(),
                                DepartmentName = rdr["department"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return departments;
        }

        public DepartmentInfo GetDepartmentByCert(int certId)
        {
            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var cmd = new NpgsqlCommand(@"SELECT department_id, department_name FROM edf_tbl_nism_certification_names_mast WHERE id = @certId", con))
                    {
                        cmd.Parameters.AddWithValue("@certId", certId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new DepartmentInfo
                                {
                                    DepartmentIds = reader["department_id"]?.ToString() ?? "",
                                    DepartmentNames = reader["department_name"]?.ToString() ?? ""
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return new DepartmentInfo { DepartmentIds = "", DepartmentNames = "" };
            }

            return new DepartmentInfo { DepartmentIds = "", DepartmentNames = "" };
        }



        public ResponseModel ValidateIssueDate(string empCode, string nismType, DateTime issueDate)
        {
            ResponseModel result = new ResponseModel();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    // Wrap the function call in a subquery and select only boolean and message
                    using (var cmd = new NpgsqlCommand(
                        @"SELECT is_valid, message 
                  FROM public.edf_nism_fn_validate_issue_date(@empCode, @nismType, @issueDate)", conn))
                    {
                        cmd.Parameters.AddWithValue("@empCode", NpgsqlTypes.NpgsqlDbType.Text, empCode);
                        cmd.Parameters.AddWithValue("@nismType", NpgsqlTypes.NpgsqlDbType.Text, nismType);
                        cmd.Parameters.AddWithValue("@issueDate", NpgsqlTypes.NpgsqlDbType.Date, issueDate.Date);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result.Status = reader.GetBoolean(reader.GetOrdinal("is_valid"));
                                result.Message = reader.GetString(reader.GetOrdinal("message"));
                            }
                            else
                            {
                                result.Status = false;
                                result.Message = "Validation failed.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Status = false;
                result.Message = "An error occurred: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return result;
        }




        public ResponseModel SaveNismCertificationForm(NismCertificationModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT edf_fn_insert_nism_certification_form_mast(@cert_name_id, @cert_name, @department_id, @department_name, @cert_type, @cert_amount, @created_by)", con))
                    {
                        cmd.Parameters.AddWithValue("@cert_name_id", model.Cert_Id);
                        cmd.Parameters.AddWithValue("@cert_name", model.Cert_Name);
                        cmd.Parameters.AddWithValue("@department_id", model.Department_Id);
                        cmd.Parameters.AddWithValue("@department_name", model.Department_Name);
                        cmd.Parameters.AddWithValue("@cert_type", model.Cert_Type);
                        cmd.Parameters.AddWithValue("@cert_amount", model.Cert_Amount);
                        cmd.Parameters.AddWithValue("@created_by", empcode);

                        var newId = cmd.ExecuteScalar();
                        response.Status = newId != null;
                        response.Message = response.Status ? "Certification form saved successfully!" : "Failed to save certification.";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public List<NismCertificationModel> NISMCertificationsFormsList(int? id = null)
        {
            var list = new List<NismCertificationModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    string sql = id.HasValue
                        ? "SELECT * FROM edf_fn_get_nism_certifications(@p_id)"
                        : "SELECT * FROM edf_fn_get_nism_certifications()";

                    using (var cmd = new NpgsqlCommand(sql, con))
                    {
                        if (id.HasValue)
                            cmd.Parameters.AddWithValue("p_id", id.Value);

                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(new NismCertificationModel
                                {
                                    Id = rdr["id"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["id"]),
                                    Cert_Id = rdr["cert_id"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["cert_id"]),
                                    Cert_Name = rdr["cert_name"]?.ToString() ?? string.Empty,
                                    Department_Id = rdr["department_id"]?.ToString() ?? string.Empty,
                                    Department_Name = rdr["department_name"]?.ToString() ?? string.Empty,
                                    Cert_Type = rdr["cert_type"]?.ToString() ?? string.Empty,
                                    Cert_Amount = rdr["cert_amount"]?.ToString() ?? string.Empty,
                                    //Created_Date = rdr["created_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rdr["created_date"]),
                                    //Created_By = rdr["created_by"]?.ToString(),
                                    //Modify_By = rdr["modify_by"]?.ToString(),
                                    //Modify_Date = rdr["modify_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rdr["modify_date"]),
                                    Is_Active = rdr["is_active"] == DBNull.Value ? false : Convert.ToBoolean(rdr["is_active"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return list;
        }


        public ResponseModel CertificationIsActive(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_update_nism_certification_status(@p_id, @p_is_active, @p_modify_by, @p_modify_date)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);
                        cmd.Parameters.AddWithValue("p_modify_by", modifyBy);
                        cmd.Parameters.AddWithValue("p_modify_date", DateTime.UtcNow);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }


        public ResponseModel UpdateNismCertificationForm(NismCertificationModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_update_nism_certification(" +
                        "@p_id, @p_cert_id, @p_cert_name, @p_department_id, @p_department_name, @p_cert_type, @p_cert_amount, @p_modify_by, @p_modify_date)", con))
                    {
                        cmd.Parameters.AddWithValue("p_id", model.Id);
                        cmd.Parameters.AddWithValue("p_cert_id", model.Cert_Id);
                        cmd.Parameters.AddWithValue("p_cert_name", model.Cert_Name);
                        cmd.Parameters.AddWithValue("p_department_id", model.Department_Id);
                        cmd.Parameters.AddWithValue("p_department_name", model.Department_Name);
                        cmd.Parameters.AddWithValue("p_cert_type", model.Cert_Type);
                        cmd.Parameters.AddWithValue("p_cert_amount", model.Cert_Amount);
                        cmd.Parameters.AddWithValue("p_modify_by", empcode);
                        cmd.Parameters.AddWithValue("p_modify_date", DateTime.UtcNow);

                        var result = cmd.ExecuteScalar();
                        bool isUpdated = result != null && result != DBNull.Value && Convert.ToBoolean(result);

                        response.Status = isUpdated;
                        response.Message = isUpdated ? "Certification updated successfully." : "No record updated.";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "An error occurred while updating certification.";
            }

            return response;
        }


        public List<string> GetNismCertDropDownValues(string department)
        {
            var result = new List<string>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_nism_cert_type_dept(@empcode, @dept)", conn))
                    {
                        cmd.Parameters.AddWithValue("dept", department ?? string.Empty);
                        cmd.Parameters.AddWithValue("empcode", UserManager.User.employeecode);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Add(reader["cert_name"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public List<CertificationNamesModel> GetReimbursementTypesValues(string nismType)
        {
            var result = new List<CertificationNamesModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_nism_reimbursement_types(@p_cert_name)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_cert_name", nismType ?? string.Empty);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new CertificationNamesModel
                                {
                                    cert_name_id = !reader.IsDBNull(reader.GetOrdinal("id"))
                                        ? reader.GetInt32(reader.GetOrdinal("id"))
                                        : 0,

                                    cert_name = !reader.IsDBNull(reader.GetOrdinal("cert_type"))
                                        ? reader.GetString(reader.GetOrdinal("cert_type"))
                                        : string.Empty,
                                    cert_amount = !reader.IsDBNull(reader.GetOrdinal("cert_amount"))
                                        ? reader.GetString(reader.GetOrdinal("cert_amount"))
                                        : string.Empty
                                };
                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public ResponseModel NismCertFormSave(NismCertSaveModel model)
        {
            bool p_is_submitted = true;
            var response = new ResponseModel();
            string empcd = UserManager.User.employeecode;

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT edf_fn_nism_cert_details_save(@employeecode, @employeename, @employee_email, @designation, @department, @sub_department,@role, @date_of_appointment,@exitdate, @nismtype, @certificationnumber, @issuedate, @validfromdate, @tilldate, @applyforreimbursement, @nismreimbursementtype, @certificationamount, @certificatepath, @certificateName, @certificateExtention, @receipt_file_path, @receipt_file_name, @receipt_file_extention, @created_by, @created_date, @is_submitted);", conn))
                    {
                        cmd.Parameters.Add("employeecode", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.employeecode ?? (object)DBNull.Value;
                        cmd.Parameters.Add("employeename", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.employeename ?? (object)DBNull.Value;
                        cmd.Parameters.Add("employee_email", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.employee_email ?? (object)DBNull.Value;
                        cmd.Parameters.Add("designation", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.designation ?? (object)DBNull.Value;
                        cmd.Parameters.Add("department", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.department ?? (object)DBNull.Value;
                        cmd.Parameters.Add("sub_department", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.sub_department ?? (object)DBNull.Value;
                        cmd.Parameters.Add("role", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.role ?? (object)DBNull.Value;
                        cmd.Parameters.Add("date_of_appointment", NpgsqlTypes.NpgsqlDbType.Date).Value = model.date_of_appointment ?? (object)DBNull.Value;
                        cmd.Parameters.Add("exitdate", NpgsqlTypes.NpgsqlDbType.Date).Value = model.exitdate ?? (object)DBNull.Value;
                        cmd.Parameters.Add("nismtype", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.nismtype ?? (object)DBNull.Value;
                        cmd.Parameters.Add("certificationnumber", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.certificationnumber ?? (object)DBNull.Value;
                        cmd.Parameters.Add("issuedate", NpgsqlTypes.NpgsqlDbType.Date).Value = model.issuedate;
                        cmd.Parameters.Add("validfromdate", NpgsqlTypes.NpgsqlDbType.Date).Value = model.validfromdate;
                        cmd.Parameters.Add("tilldate", NpgsqlTypes.NpgsqlDbType.Date).Value = model.tilldate;

                        // cmd.Parameters.Add("applyforreimbursement", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.applyforreimbursement ?? (object)DBNull.Value;
                        //cmd.Parameters.Add("nismreimbursementtype", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.nismreimbursementtype ?? (object)DBNull.Value;
                        //cmd.Parameters.Add("certificationamount", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.certificationamount ?? (object)DBNull.Value;

                        cmd.Parameters.Add("applyforreimbursement", NpgsqlTypes.NpgsqlDbType.Varchar).Value = string.IsNullOrWhiteSpace(model.applyforreimbursement) || model.applyforreimbursement == "undefined" ? (object)DBNull.Value : model.applyforreimbursement;
                        cmd.Parameters.Add("nismreimbursementtype", NpgsqlTypes.NpgsqlDbType.Varchar).Value = string.IsNullOrWhiteSpace(model.nismreimbursementtype) || model.nismreimbursementtype == "undefined" ? (object)DBNull.Value : model.nismreimbursementtype;
                        cmd.Parameters.Add("certificationamount", NpgsqlTypes.NpgsqlDbType.Varchar).Value = string.IsNullOrWhiteSpace(model.certificationamount) || model.certificationamount == "undefined" ? (object)DBNull.Value : model.certificationamount;


                        cmd.Parameters.Add("certificatepath", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.certificatepath ?? (object)DBNull.Value;
                        cmd.Parameters.Add("certificateName", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.certificateName ?? (object)DBNull.Value;
                        cmd.Parameters.Add("certificateExtention", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.certificateExtention ?? (object)DBNull.Value;

                        cmd.Parameters.Add("receipt_file_path", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.receiptpath ?? (object)DBNull.Value;
                        cmd.Parameters.Add("receipt_file_name", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.receiptName ?? (object)DBNull.Value;
                        cmd.Parameters.Add("receipt_file_extention", NpgsqlTypes.NpgsqlDbType.Varchar).Value = model.receiptExtention ?? (object)DBNull.Value;

                        cmd.Parameters.Add("created_by", NpgsqlTypes.NpgsqlDbType.Varchar).Value = empcd;
                        cmd.Parameters.Add("created_date", NpgsqlTypes.NpgsqlDbType.Timestamp).Value = DateTime.UtcNow;
                        cmd.Parameters.Add("is_submitted", NpgsqlTypes.NpgsqlDbType.Boolean).Value = p_is_submitted;

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Certificate saved successfully.";
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Error: " + ex.Message;
            }

            return response;
        }


        public List<NismCertSaveModel> GetNISMCertSaveFormsList(int? id = null)
        {
            var result = new List<NismCertSaveModel>();
            string employeecode = UserManager.User.employeecode;

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_active_nism_cert_details(@p_Id, @p_employeecode);", conn))
                    {
                        cmd.Parameters.Add("p_Id", NpgsqlTypes.NpgsqlDbType.Integer).Value =
                            id.HasValue ? (object)id.Value : DBNull.Value;

                        cmd.Parameters.Add("p_employeecode", NpgsqlTypes.NpgsqlDbType.Varchar).Value =
                            !string.IsNullOrEmpty(employeecode) ? (object)employeecode : DBNull.Value;

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new NismCertSaveModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["date_of_appointment"]),
                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    issuedate = Convert.ToDateTime(reader["issuedate"]),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),
                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),

                                    nismreimbursementtype = reader["nismreimbursementtype_id"]?.ToString(),

                                    nismreimbursementtypeName = reader["nismreimbursementtype_name"]?.ToString(),

                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificateName"]?.ToString(),
                                    certificateExtention = reader["certificateExtention"]?.ToString(),
                                    is_active = reader["is_active"] == DBNull.Value ? false : Convert.ToBoolean(reader["is_active"]),
                                    IsApproved = reader["is_approved"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["is_approved"]),
                                    is_submitted = reader["is_submitted"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["is_submitted"]),

                                    receiptpath = reader["receipt_file_path"]?.ToString(),
                                    receiptName = reader["receipt_file_name"]?.ToString(),
                                    receiptExtention = reader["receipt_file_extention"]?.ToString(),
                                    role = reader["role"]?.ToString(),
                                    exitdate = reader["exitdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["exitdate"]),

                                    Status = reader["Status"]?.ToString(),
                                    reject_reason = reader["reject_reason"]?.ToString(),

                                };

                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public List<NismCertSaveModel> GetNISMCertSaveAllEMPList(int? id = null, string employeecode = null)
        {
            var result = new List<NismCertSaveModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_all_nism_cert_details(@p_id, @p_employeecode);", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id.HasValue ? (object)id.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("p_employeecode", employeecode != null ? (object)employeecode : DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new NismCertSaveModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["date_of_appointment"]),
                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    issuedate = Convert.ToDateTime(reader["issuedate"]),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),
                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),
                                    nismreimbursementtype = reader["nismreimbursementtype_id"]?.ToString(),
                                    nismreimbursementtypeName = reader["nismreimbursementtype_name"]?.ToString(),
                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificateName"]?.ToString(),
                                    certificateExtention = reader["certificateExtention"]?.ToString(),
                                    is_active = reader["is_active"] == DBNull.Value ? false : Convert.ToBoolean(reader["is_active"]),
                                    IsApproved = reader["is_approved"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["is_approved"]),
                                    receiptpath = reader["receipt_file_path"]?.ToString(),
                                    receiptName = reader["receipt_file_name"]?.ToString(),
                                    receiptExtention = reader["receipt_file_extention"]?.ToString(),
                                    role = reader["role"]?.ToString(),
                                    exitdate = reader["exitdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["exitdate"]),
                                };

                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public ResponseModel NISMCertFrmAppRejAction(int id, string empcd, bool isApproved, string remarks, string certificationNumber, string validfromdate, string tilldate, string reimbus_amt)
        {
            var response = new ResponseModel();
            DALUndertakingForm objForm = new DALUndertakingForm();
            string employeeCode = UserManager.User.employeecode;
            string adminName = UserManager.User.employeename;
            bool isTest = Convert.ToBoolean(ConfigurationManager.AppSettings["IsTest"]);
            string testEmail = ConfigurationManager.AppSettings["TestEmail"];
            string rejectedRemarks = null;
            string reimbusAmtReason = null;

            DateTime? validFromDt = null;
            DateTime? tillDt = null;

            if (!string.IsNullOrWhiteSpace(validfromdate))
            {
                validFromDt = DateTime.ParseExact(
                    validfromdate,
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture
                );
            }

            if (!string.IsNullOrWhiteSpace(tilldate))
            {
                tillDt = DateTime.ParseExact(
                    tilldate,
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture
                );
            }

            if (isApproved)
            {
                reimbusAmtReason = string.IsNullOrWhiteSpace(remarks) ? null : remarks;
            }
            else
            {
                rejectedRemarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks;
            }

            try
            {
                string resultMessage;

                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT edf_fn_update_nism_cert_frm_isapprove_status(@p_id, @p_is_approved, @p_employeecode, @p_date, @p_rejected_remarks,@p_reimbus_amt,@p_reimbus_amt_reason_remarks,@p_certification_number,@p_valid_from_date,@p_till_date)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_is_approved", isApproved);
                        cmd.Parameters.AddWithValue("p_employeecode", employeeCode);
                        cmd.Parameters.AddWithValue("p_date", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("p_rejected_remarks", rejectedRemarks ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_reimbus_amt", reimbus_amt ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_reimbus_amt_reason_remarks", reimbusAmtReason ?? (object)DBNull.Value);

                        cmd.Parameters.AddWithValue("p_certification_number", string.IsNullOrWhiteSpace(certificationNumber) ? (object)DBNull.Value : certificationNumber);

                        cmd.Parameters.Add(new NpgsqlParameter("p_valid_from_date", NpgsqlTypes.NpgsqlDbType.Date) { Value = validFromDt ?? (object)DBNull.Value });

                        cmd.Parameters.Add(new NpgsqlParameter("p_till_date", NpgsqlTypes.NpgsqlDbType.Date) { Value = tillDt ?? (object)DBNull.Value });

                        resultMessage = cmd.ExecuteScalar()?.ToString();
                    }
                }

                response.Status = true;
                response.Message = resultMessage;

                if (isApproved == false && resultMessage != null && resultMessage.Contains("successfully"))
                {
                    var empdetails = objForm.GetEmployeeDetailsAutofilled(empcd);
                    string employeeEmail = empdetails.First().employee_email;

                    if (isTest)
                    {
                        employeeEmail = testEmail;
                    }

                    if (!string.IsNullOrEmpty(employeeEmail))
                    {
                        //string subject = "NISM Certification Form – Rejected";
                        string subject = "Action Required: NISM Certification Form Rejected.";

                        string templateFile = "nismcert_form_reject_temp.html";
                        string templatePath = ConfigurationManager.AppSettings["email_template_path"];
                        //string mailBody = File.ReadAllText(Path.Combine(templatePath, templateFile));

                        var replacements = new Dictionary<string, string>
                                     {
                                         { "{{ADMIN}}", adminName },
                                         { "{{DATE}}", DateTime.Now.ToString("dd-MMM-yyyy HH:mm") },
                                         { "{{REMARKS}}", string.IsNullOrWhiteSpace(remarks)
                                                             ? "No remarks provided."
                                                             : remarks }
                                     };

                        Mailer.SendMail(employeeEmail, "", subject, templateFile, replacements);
                    }
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
            }

            return response;
        }


        public List<NismCertSaveModel> GetNISMCertAprdEMPList()
        {
            var result = new List<NismCertSaveModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_all_approved_nism_cert_details();", conn))
                    {

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new NismCertSaveModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["date_of_appointment"]),
                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    issuedate = Convert.ToDateTime(reader["issuedate"]),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),
                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),
                                    nismreimbursementtype = reader["nismreimbursementtype_id"]?.ToString(),
                                    nismreimbursementtypeName = reader["nismreimbursementtype_name"]?.ToString(),
                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificateName"]?.ToString(),
                                    certificateExtention = reader["certificateExtention"]?.ToString(),
                                    is_active = reader["is_active"] == DBNull.Value ? false : Convert.ToBoolean(reader["is_active"]),
                                    reimbursement_amt = reader["reimbus_amt"]?.ToString()

                                };

                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public ResponseModel NismCertGenerateLot(string ids)
        {
            ResponseModel res = new ResponseModel();
            string empcd = UserManager.User.employeecode;

            if (string.IsNullOrWhiteSpace(ids))
            {
                res.Status = false;
                res.Message = "No IDs provided!";
                return res;
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new Npgsql.NpgsqlCommand("SELECT edf_fn_nism_cert_generate_lot(@p_ids, @p_status, @p_lotprefix, @p_lotdate, @p_by)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_ids", ids);
                        cmd.Parameters.AddWithValue("p_status", true);
                        cmd.Parameters.AddWithValue("p_lotprefix", "Lot-");
                        cmd.Parameters.AddWithValue("p_lotdate", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("p_by", empcd);

                        var lotName = cmd.ExecuteScalar()?.ToString();

                        res.Status = true;
                        res.Message = $"Lot generated successfully! Lot Number is: {lotName}";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                res.Status = false;
                res.Message = "Error while generating lot: " + ex.Message;
            }

            return res;
        }


        public List<NismCertSaveModel> GetNISMCertLotGenList()
        {
            var result = new List<NismCertSaveModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_lot_gen_nism_cert_details();", conn))
                    {

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new NismCertSaveModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["date_of_appointment"]),
                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    issuedate = Convert.ToDateTime(reader["issuedate"]),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),
                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),
                                    nismreimbursementtype = reader["nismreimbursementtype_id"]?.ToString(),
                                    nismreimbursementtypeName = reader["nismreimbursementtype_name"]?.ToString(),
                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificateName"]?.ToString(),
                                    certificateExtention = reader["certificateExtention"]?.ToString(),
                                    lot_name = reader["lot_name"]?.ToString(),
                                    is_active = reader["is_active"] == DBNull.Value ? false : Convert.ToBoolean(reader["is_active"]),
                                    reimbursement_amt = reader["reimbus_amt"]?.ToString()

                                };

                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public ResponseModel NismCertBatchCreation(string ids)
        {
            ResponseModel res = new ResponseModel();
            string empcd = UserManager.User.employeecode;

            if (string.IsNullOrWhiteSpace(ids))
            {
                res.Status = false;
                res.Message = "No IDs provided!";
                return res;
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new Npgsql.NpgsqlCommand("SELECT edf_fn_nism_cert_batch_creation(@p_ids, @p_status, @p_batchprefix, @p_batchdate, @p_by)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_ids", ids);
                        cmd.Parameters.AddWithValue("p_status", true);
                        cmd.Parameters.AddWithValue("p_batchprefix", "Batch-");
                        cmd.Parameters.AddWithValue("p_batchdate", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("p_by", empcd);

                        var batchNumber = cmd.ExecuteScalar()?.ToString();

                        res.Status = true;
                        res.Message = $"Batch created successfully! Batch Number is: {batchNumber}";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                res.Status = false;
                res.Message = "Error while generating batch: " + ex.Message;
            }

            return res;
        }


        public List<NismCertSaveModel> GetNISMCertBatchGenList()
        {
            var result = new List<NismCertSaveModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_batch_gen_nism_cert_details();", conn))
                    {

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new NismCertSaveModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["date_of_appointment"]),
                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    issuedate = Convert.ToDateTime(reader["issuedate"]),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),
                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),
                                    nismreimbursementtype = reader["nismreimbursementtype_id"]?.ToString(),
                                    //nismreimbursementtypeName = reader["nismreimbursementtype"]?.ToString(),
                                    nismreimbursementtypeName = reader["nismreimbursementtype_name"]?.ToString(),
                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificateName"]?.ToString(),
                                    certificateExtention = reader["certificateExtention"]?.ToString(),
                                    lot_name = reader["lot_name"]?.ToString(),
                                    //lot_name = reader["lot_name"]?.ToString(),
                                    is_active = reader["is_active"] == DBNull.Value ? false : Convert.ToBoolean(reader["is_active"]),
                                    reimbursement_amt = reader["reimbus_amt"]?.ToString(),
                                    bacth_name = reader["batch_name"]?.ToString(),
                                    account_no = reader["account_no"]?.ToString(),
                                    ifsc_code = reader["ifsc_code"]?.ToString(),
                                    bank_name = reader["bank_name"]?.ToString(),
                                    branch_name = reader["branch_name"]?.ToString()
                                };

                                result.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public ResponseModel NismCertSaveSAPCreation(string ids)
        {
            ResponseModel res = new ResponseModel();
            string empcd = UserManager.User.employeecode;

            if (string.IsNullOrWhiteSpace(ids))
            {
                res.Status = false;
                res.Message = "No IDs provided!";
                return res;
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    var idArray = ids.Split(',').Select(int.Parse).ToArray();

                    foreach (var id in idArray)
                    {
                        using (var cmd = new Npgsql.NpgsqlCommand("SELECT edf_fn_insert_nism_sap_creation(@nism_id, @sap_created_by, @sap_created_date, @is_active);", conn))
                        {
                            cmd.Parameters.AddWithValue("nism_id", id);
                            cmd.Parameters.AddWithValue("sap_created_by", empcd);
                            cmd.Parameters.AddWithValue("sap_created_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("is_active", true);

                            cmd.ExecuteNonQuery();
                        }
                    }

                }

                res.Status = true;
                res.Message = "SAP records created successfully!";
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                res.Status = false;
                res.Message = "Error while generating batch: " + ex.Message;
            }
            return res;
        }


        public List<NismCertSaveModel> GetAllNismCertifications(string nismType = null, string reimType = null, DateTime? fromDate = null, DateTime? toDate = null, string paymentStatus = null, bool? isRejected = null)
        {
            var result = new List<NismCertSaveModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand(@"SELECT * FROM edf_fn_get_all_nism_cert_reports(@p_nism_type,@p_reim_type,@p_from_date,@p_to_date,@p_payment_status,@p_is_rejected);", conn))
                    {

                        cmd.Parameters.Add("@p_nism_type", NpgsqlDbType.Varchar)
                           .Value = string.IsNullOrWhiteSpace(nismType)
                                    ? (object)DBNull.Value
                                    : (object)nismType;

                        cmd.Parameters.Add("@p_reim_type", NpgsqlDbType.Varchar)
                           .Value = string.IsNullOrWhiteSpace(reimType)
                                    ? (object)DBNull.Value
                                    : (object)reimType;

                        cmd.Parameters.Add("@p_payment_status", NpgsqlDbType.Varchar)
                           .Value = string.IsNullOrWhiteSpace(paymentStatus)
                                    ? (object)DBNull.Value
                                    : (object)paymentStatus;


                        cmd.Parameters.Add("@p_from_date", NpgsqlDbType.Timestamp)
                           .Value = fromDate.HasValue
                                    ? (object)fromDate.Value
                                    : (object)DBNull.Value;

                        cmd.Parameters.Add("@p_to_date", NpgsqlDbType.Timestamp)
                           .Value = toDate.HasValue
                                    ? (object)toDate.Value
                                    : (object)DBNull.Value;


                        cmd.Parameters.Add("@p_is_rejected", NpgsqlDbType.Boolean)
                           .Value = isRejected.HasValue
                                    ? (object)isRejected.Value
                                    : (object)DBNull.Value;

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Add(new NismCertSaveModel
                                {
                                    Id = reader["id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id"]),
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    sub_department = reader["sub_department"]?.ToString(),

                                    date_of_appointment =
                                        reader["date_of_appointment"] == DBNull.Value
                                        ? (DateTime?)null
                                        : Convert.ToDateTime(reader["date_of_appointment"]),

                                    nismtype = reader["nismtype"]?.ToString(),
                                    certificationnumber = reader["certificationnumber"]?.ToString(),
                                    validfromdate = Convert.ToDateTime(reader["validfromdate"]),
                                    tilldate = Convert.ToDateTime(reader["tilldate"]),

                                    applyforreimbursement = reader["applyforreimbursement"]?.ToString(),
                                    nismreimbursementtypeName = reader["nismreimbursementtype"]?.ToString(),

                                    certificationamount = reader["certificationamount"]?.ToString(),
                                    certificatepath = reader["certificatepath"]?.ToString(),
                                    certificateName = reader["certificatename"]?.ToString(),
                                    certificateExtention = reader["certificateextention"]?.ToString(),

                                    lot_name = reader["lot_name"]?.ToString(),
                                    bacth_name = reader["bacth_name"]?.ToString(),

                                    is_active = reader["is_active"] != DBNull.Value &&
                                                Convert.ToBoolean(reader["is_active"]),

                                    reimbursement_amt = reader["reimbus_amt"]?.ToString(),
                                    Status = reader["status"]?.ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }



    }
}

