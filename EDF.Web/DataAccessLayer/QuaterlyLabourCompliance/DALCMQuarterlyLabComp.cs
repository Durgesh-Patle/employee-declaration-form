using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DocumentFormat.OpenXml.Office2010.Excel;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using EDF.Web.Models.QuaterlyLabourCompliance;
using Npgsql;

namespace EDF.Web.DataAccessLayer.QuaterlyLabourCompliance
{
    public class DALCMQuarterlyLabComp
    {
        public List<QtrLabCompFormCMModel> GetCMDetailsAutofilled(string empcode, string ufcCode)
        {
            List<QtrLabCompFormCMModel> employees = new List<QtrLabCompFormCMModel>();
            DataTable dt = new DataTable();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    //using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_qtr_lab_com_frm_emp_details(@p_employeecode)", con))
                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_qtr_lab_com_frm_emp_details_cheack(@p_employeecode,@p_ufc)", con))
                    {
                        cmd.Parameters.AddWithValue("p_employeecode", empcode);
                        cmd.Parameters.AddWithValue("p_ufc", ufcCode);

                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                foreach (DataRow drow in dt.Rows)
                {
                    QtrLabCompFormCMModel emp = new QtrLabCompFormCMModel
                    {
                        employeecode = drow["employeecode"] == DBNull.Value ? "" : drow["employeecode"].ToString(),
                        employeename = drow["employeename"] == DBNull.Value ? "" : drow["employeename"].ToString(),
                        employee_email = drow["email"] == DBNull.Value ? "" : drow["email"].ToString(),
                        department = drow["department"] == DBNull.Value ? "" : drow["department"].ToString(),
                        sub_department = drow["sub_department"] == DBNull.Value ? "" : drow["sub_department"].ToString(),
                        designation = drow["designation"] == DBNull.Value ? "" : drow["designation"].ToString(),
                        last_place_of_posting = drow["last_place_of_posting"] == DBNull.Value ? "" : drow["last_place_of_posting"].ToString(),
                        assignment_level = drow["assignment_level"] == DBNull.Value ? "" : drow["assignment_level"].ToString(),
                        level_code = drow["level_code"] == DBNull.Value ? "" : drow["level_code"].ToString(),
                        role_type = drow["role_type"] == DBNull.Value ? "" : drow["role_type"].ToString(),
                        ZonalHeadCode = drow["zonal_head_code"] == DBNull.Value ? "" : drow["zonal_head_code"].ToString(),
                        ZonalHeadName = drow["zonal_head_name"] == DBNull.Value ? "" : drow["zonal_head_name"].ToString(),
                        RegionHeadCode = drow["region_head_code"] == DBNull.Value ? "" : drow["region_head_code"].ToString(),
                        RegionHeadName = drow["region_head_name"] == DBNull.Value ? "" : drow["region_head_name"].ToString()
                    };

                    employees.Add(emp);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                employees = new List<QtrLabCompFormCMModel>();
            }

            return employees;
        }

        public List<string> GetUFCList()
        {
            string empcode = UserManager.User.employeecode;
            var result = new List<string>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT level_code FROM public.edf_fn_get_employee_assign_ufc_list(@p_employee_code);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode ?? string.Empty);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string levelCode = reader["level_code"] != DBNull.Value
                                    ? reader["level_code"].ToString()
                                    : string.Empty;

                                if (!string.IsNullOrWhiteSpace(levelCode))
                                {
                                    result.Add(levelCode);
                                }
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

        public List<CmQtrComFrmYearModel> GetCMQtrList(string ufcCode)
        {
            var result = new List<CmQtrComFrmYearModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qtr_com_frmp_ufc_cheack_quarters(@p_employee_code, @p_ufc);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode ?? string.Empty);
                        cmd.Parameters.AddWithValue("@p_ufc", ufcCode ?? string.Empty);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new CmQtrComFrmYearModel
                                {
                                    FinancialYear = reader["financial_year"] != DBNull.Value ? reader["financial_year"].ToString() : null,
                                    QuarterName = reader["quarter_name"] != DBNull.Value ? reader["quarter_name"].ToString() : null,
                                    StartDate = reader["start_date"] != DBNull.Value ? Convert.ToDateTime(reader["start_date"]) : DateTime.MinValue,
                                    EndDate = reader["end_date"] != DBNull.Value ? Convert.ToDateTime(reader["end_date"]) : DateTime.MinValue
                                };

                                result.Add(model);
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

        public ResponseModel SaveCMQuarterlyComplianceForm(QuaterlyLabourComplianceModel formData)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = new NpgsqlCommand(@"SELECT public.edf_fn_insert_quart_lab_com_form(@employee_code,@employee_name,@employee_email,@designation,@department,@location,@zone,@role,@regional_head_name,@zonal_head_name,@quarter,@fy_year,@created_by,@created_date,@is_active, @form_data);", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@employee_code", (object)formData.EmployeeCode ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@employee_name", (object)formData.EmployeeName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@employee_email", (object)formData.EmployeeEmail ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@designation", (object)formData.Designation ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@department", (object)formData.Department ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@location", (object)formData.Location ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@zone", (object)formData.Zone ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@role", (object)formData.Role ?? DBNull.Value);
                                //cmd.Parameters.AddWithValue("@regional_head_name", (object)formData.RegionalHeadName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@regional_head_name", (object)formData.RegionalHeadCode ?? DBNull.Value);
                                //cmd.Parameters.AddWithValue("@zonal_head_name", (object)formData.ZonalHeadName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@zonal_head_name", (object)formData.ZonalHeadCode ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@quarter", (object)formData.SelectedQuarter ?? DBNull.Value);
                                //cmd.Parameters.AddWithValue("@fy_year", (object)formData.FYYear ?? DateTime.Now.Year.ToString());
                                cmd.Parameters.AddWithValue("@fy_year", (object)formData.FYYear ?? DateTime.Now.Year.ToString());
                                cmd.Parameters.AddWithValue("@created_by", empcode);
                                cmd.Parameters.AddWithValue("@created_date", DateTime.UtcNow);
                                cmd.Parameters.AddWithValue("@is_active", true);

                                cmd.Parameters.AddWithValue("@form_data", NpgsqlTypes.NpgsqlDbType.Jsonb, formData.FormData ?? "{}");

                                var insertedId = cmd.ExecuteScalar();
                                tran.Commit();

                                response.Status = true;
                                response.Message = "Form saved successfully";
                            }
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            ExceptionLogging.LogException(ex);
                            response.Status = false;
                            response.Message = "Error saving form: " + ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Database connection error: " + ex.Message;
            }

            return response;
        }

        public List<QuaterlyLabourComplianceModel> GetCMQtrComFormList(int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_quart_lab_com_form_by_emp(@p_employee_code, @p_id);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode);
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    //rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_is_approve = reader["rh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["rh_is_approve"]),
                                    //rh_is_approve = reader["rh_is_approve"] as bool?;
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),
                                    hr_rejected_remarks = reader["hr_rejected_remarks"]?.ToString(),
                                    zh_is_approve = reader["zh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["zh_is_approve"]),
                                    zh_rejected_remarks = reader["zh_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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

        public List<QuaterlyLabourComplianceModel> GetCMQtrComFrmForAppRej(int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_for_apprej(@p_employee_code,@p_id);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode);
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    rh_is_approve = reader["rh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["rh_is_approve"]),
                                    //rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    zh_is_approve = reader["zh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["zh_is_approve"]),
                                    zh_rejected_remarks = reader["zh_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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

        public ResponseModel UpdateCMQuarterlyComplianceForm(QuaterlyLabourComplianceModel finalPayload)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = new NpgsqlCommand(@"SELECT public.edf_fn_update_cm_quarterly_labour_compliance_form(@id,@employee_code,@employee_name,@employee_email,@designation,@department,@location,@zone,@role,@regional_head_name,@zonal_head_name,@quarter,@fy_year,@updated_by,@updated_date,@is_active,@form_data);", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@id", finalPayload.Id);

                                cmd.Parameters.AddWithValue("@employee_code", (object)finalPayload.EmployeeCode ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@employee_name", (object)finalPayload.EmployeeName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@employee_email", (object)finalPayload.EmployeeEmail ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@designation", (object)finalPayload.Designation ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@department", (object)finalPayload.Department ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@location", (object)finalPayload.Location ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@zone", (object)finalPayload.Zone ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@role", (object)finalPayload.Role ?? DBNull.Value);
                                //cmd.Parameters.AddWithValue("@regional_head_name", (object)finalPayload.RegionalHeadName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@regional_head_name", (object)finalPayload.RegionalHeadCode ?? DBNull.Value);
                                //cmd.Parameters.AddWithValue("@zonal_head_name", (object)finalPayload.ZonalHeadName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@zonal_head_name", (object)finalPayload.ZonalHeadCode ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@quarter", (object)finalPayload.SelectedQuarter ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@fy_year", (object)finalPayload.FYYear ?? DateTime.Now.Year.ToString());
                                cmd.Parameters.AddWithValue("@updated_by", empcode);
                                cmd.Parameters.AddWithValue("@updated_date", DateTime.UtcNow);
                                cmd.Parameters.AddWithValue("@is_active", true);

                                cmd.Parameters.Add("@form_data", NpgsqlTypes.NpgsqlDbType.Jsonb).Value =
                                    string.IsNullOrWhiteSpace(finalPayload.FormData)
                                        ? "{}"
                                        : finalPayload.FormData;

                                var updatedId = cmd.ExecuteScalar();
                                tran.Commit();

                                response.Status = true;
                                response.Message = "Form updated successfully";
                            }
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            ExceptionLogging.LogException(ex);
                            response.Status = false;
                            response.Message = "Error updating form: " + ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Database connection error: " + ex.Message;
            }

            return response;
        }

        public ResponseModel RHAppRejCMQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        using (var cmd = new Npgsql.NpgsqlCommand(@"SELECT public.edf_fn_cm_qtr_lab_com_form_rh_status(@p_id,@p_rh_is_approve,@p_rh_is_approve_by,@p_rh_is_approve_date,@p_rh_rejected_remarks);", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@p_id", id);
                            cmd.Parameters.AddWithValue("@p_rh_is_approve", isApproved);
                            cmd.Parameters.AddWithValue("@p_rh_is_approve_by", empcode);
                            cmd.Parameters.AddWithValue("@p_rh_is_approve_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("@p_rh_rejected_remarks", (object)remarks ?? DBNull.Value);

                            var resultMessage = cmd.ExecuteScalar()?.ToString();

                            tran.Commit();

                            response.Status = true;
                            response.Message = resultMessage ?? "Form updated successfully";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Database connection error: " + ex.Message;
            }

            return response;
        }

        public ResponseModel ZHAppRejCMQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        using (var cmd = new Npgsql.NpgsqlCommand(@"SELECT public.edf_fn_cm_qtr_lab_com_form_zh_status(@p_id,@p_zh_is_approve,@p_zh_is_approve_by,@p_zh_is_approve_date,@p_zh_rejected_remarks);", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@p_id", id);
                            cmd.Parameters.AddWithValue("@p_zh_is_approve", isApproved);
                            cmd.Parameters.AddWithValue("@p_zh_is_approve_by", empcode);
                            cmd.Parameters.AddWithValue("@p_zh_is_approve_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("@p_zh_rejected_remarks", (object)remarks ?? DBNull.Value);

                            var resultMessage = cmd.ExecuteScalar()?.ToString();

                            tran.Commit();

                            response.Status = true;
                            response.Message = resultMessage ?? "Form updated successfully";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Database connection error: " + ex.Message;
            }

            return response;
        }

        public List<QuaterlyLabourComplianceModel> GetCMQtrComFrmHRAppRej(int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_hr_apprej(@p_id);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),
                                    hr_rejected_remarks = reader["hr_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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

        public ResponseModel HRAppRejCMQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        using (var cmd = new Npgsql.NpgsqlCommand(@"SELECT public.edf_fn_cm_qtr_lab_com_form_hr_status(@p_id,@p_hr_is_approve,@p_hr_is_approve_by,@p_hr_is_approve_date,@p_hr_rejected_remarks);", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@p_id", id);
                            cmd.Parameters.AddWithValue("@p_hr_is_approve", isApproved);
                            cmd.Parameters.AddWithValue("@p_hr_is_approve_by", empcode);
                            cmd.Parameters.AddWithValue("@p_hr_is_approve_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("@p_hr_rejected_remarks", (object)remarks ?? DBNull.Value);

                            var resultMessage = cmd.ExecuteScalar()?.ToString();

                            tran.Commit();

                            response.Status = true;
                            response.Message = resultMessage ?? "Form updated successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Database connection error: " + ex.Message;
            }

            return response;
        }

        public List<QuaterlyLabourComplianceModel> GetCMQtrComFrmForZHView(int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_for_zh_view(@p_employee_code,@p_id);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode);
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    rh_is_approve = reader["rh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["rh_is_approve"]),
                                    //rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),
                                    hr_rejected_remarks = reader["hr_rejected_remarks"]?.ToString(),
                                    zh_is_approve = reader["zh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["zh_is_approve"]),
                                    zh_rejected_remarks = reader["zh_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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

        public List<QuaterlyLabourComplianceModel> GetZHHisQtrLabComFormList(string source, int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_for_zh_history(@p_employee_code,@p_id,@p_source);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode);
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_source", (object)source ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    RecordSource = reader["record_source"]?.ToString(),
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    rh_is_approve = reader["rh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["rh_is_approve"]),
                                    //rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    zh_is_approve = reader["zh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["zh_is_approve"]),
                                    zh_rejected_remarks = reader["zh_rejected_remarks"]?.ToString(),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),
                                    hr_rejected_remarks = reader["hr_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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

        public List<QuaterlyLabourComplianceModel> GetRHHisQtrLabComFormList(string source,int? id = null)
        {
            var result = new List<QuaterlyLabourComplianceModel>();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_for_rh_history(@p_employee_code,@p_id,@p_source);", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_code", empcode);
                        cmd.Parameters.AddWithValue("@p_id", (object)id ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_source", (object)source ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    RecordSource = reader["record_source"]?.ToString(),
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    Zone = reader["zone"]?.ToString(),
                                    Role = reader["role"]?.ToString(),
                                    RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    ZonalHeadName = reader["zonal_head_name"]?.ToString(),
                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),
                                    FormData = reader["form_data"]?.ToString(),
                                    rh_is_approve = reader["rh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["rh_is_approve"]),
                                    //rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    rh_rejected_remarks = reader["rh_rejected_remarks"]?.ToString(),
                                    zh_is_approve = reader["zh_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["zh_is_approve"]),
                                    zh_rejected_remarks = reader["zh_rejected_remarks"]?.ToString(),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),
                                    hr_rejected_remarks = reader["hr_rejected_remarks"]?.ToString()
                                };

                                result.Add(model);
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