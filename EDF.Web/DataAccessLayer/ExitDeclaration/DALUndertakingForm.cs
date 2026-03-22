using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace EDF.Web.DataAccessLayer.ExitDeclaration
{
    public class DALUndertakingForm
    {
        public List<DropdownModel> GetSeprationType()
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<DropdownModel> seprationType = new List<DropdownModel>();
            DataTable dt = new DataTable();

            try
            {
                using (con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from edf_fn_get_separationtypelist()", con))
                    {
                        cmd.Connection = con;

                        using (NpgsqlDataAdapter SqDA = new NpgsqlDataAdapter(cmd))
                        {
                            SqDA.Fill(dt);
                        }
                    }

                    if (dt.Rows.Count == 0)
                    {
                        seprationType = new List<DropdownModel>();
                    }
                    else
                    {
                        foreach (DataRow drow in dt.Rows)
                        {
                            DropdownModel sepobj = new DropdownModel();
                            sepobj.dropdown_key = string.IsNullOrWhiteSpace(drow["id"].ToString()) ? 0 : Convert.ToInt32(drow["id"].ToString());
                            sepobj.dropdown_name = string.IsNullOrWhiteSpace(drow["name"].ToString()) ? "" : drow["name"].ToString();
                            seprationType.Add(sepobj);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                seprationType = new List<DropdownModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return seprationType;
        }

        public int? GetEmployeeId(string employeeCode)
        {
           
            if (string.IsNullOrWhiteSpace(employeeCode))
                return null;

            int? employeeId = null;

            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                try
                {
                    con.Open();

                    using (NpgsqlCommand cmd = new NpgsqlCommand(@"SELECT employeeid FROM uti_employee_details  WHERE employeecode = @empCode  LIMIT 1", con))
                    {
                       
                        cmd.Parameters.AddWithValue("@empCode", employeeCode);

                       
                        var result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            employeeId = Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
            }

            return employeeId;
        }

        public List<ModuleModel> GetModulesBySeparationId(int? separationId)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<ModuleModel> moduleType = new List<ModuleModel>();
            DataTable dt = new DataTable();

            try
            {
                using (con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from edf_fn_get_modulename_byseprationid(@p_id)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_id", separationId);
                        cmd.Connection = con;

                        using (NpgsqlDataAdapter SqDA = new NpgsqlDataAdapter(cmd))
                        {
                            SqDA.Fill(dt);
                        }
                    }

                    if (dt.Rows.Count == 0)
                    {
                        moduleType = new List<ModuleModel>();
                    }
                    else
                    {
                        foreach (DataRow drow in dt.Rows)
                        {
                            ModuleModel modobj = new ModuleModel();
                            modobj.module_id = string.IsNullOrWhiteSpace(drow["id"].ToString()) ? 0 : Convert.ToInt32(drow["id"].ToString());
                            modobj.module_name = string.IsNullOrWhiteSpace(drow["name"].ToString()) ? "" : drow["name"].ToString();
                            moduleType.Add(modobj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                moduleType = new List<ModuleModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return moduleType;
        }


        public List<FieldDetail> GetFormFieldsBySeparationId(int? separationId)
        {
            var fields = new List<FieldDetail>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                // 1️ Get main fields
                var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_formfield_byseprationid(@p_id)", con);
                cmd.Parameters.AddWithValue("@p_id", separationId);

                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow drow in dt.Rows)
                    {
                        var field = new FieldDetail
                        {
                            FieldTypeId = Convert.ToInt32(drow["field_type_id"]),
                            FieldId = Convert.ToInt32(drow["field_id"]),
                            FieldName = drow["field_name"].ToString(),
                            FieldTypeName = drow["field_type_name"].ToString(),
                            ModuleId = Convert.ToInt32(drow["module_id"]),
                            ModuleName = drow["module_name"].ToString(),
                            sort_order = Convert.ToInt32(drow["sort_order"]),
                            IsMandatory = Convert.ToBoolean(drow["is_mandatory"])
                        };

                        // 2️ If dropdown →
                        //
                        // fetch options
                        if (field.FieldTypeName == "Select (Dropdown)")
                        {
                            field.Options = GetFieldOptionsWithSubFields(field.FieldId);
                        }

                        fields.Add(field);
                    }
                }
            }
            return fields;
        }

        public List<FieldOption> GetFieldOptionsWithSubFields(int fieldId)
        {
            var options = new List<FieldOption>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    // fetch options
                    using (var cmd = new NpgsqlCommand("SELECT option_id, option_value FROM edf_tbl_exit_dec_fieldoptionsmaster WHERE field_id = @fid", con))
                    {
                        cmd.Parameters.AddWithValue("@fid", fieldId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                options.Add(new FieldOption
                                {
                                    OptionId = Convert.ToInt32(reader["option_id"]),
                                    OptionName = reader["option_value"]?.ToString() ?? string.Empty,
                                    SubFields = new List<SubField>()
                                });
                            }
                        }
                    }

                    // fetch subfields for each option
                    foreach (var opt in options)
                    {
                        var subFields = GetSubFieldsByOptionId(opt.OptionId, con);
                        opt.SubFields = subFields ?? new List<SubField>();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return options;
        }

        public List<SubField> GetSubFieldsByOptionId(int optionId, NpgsqlConnection con)
        {
            var subFields = new List<SubField>();
            try
            {
                using (var cmd = new NpgsqlCommand("SELECT * FROM edf_tbl_get_subfieldsby_optionId(@oid)", con))
                {
                    cmd.Parameters.AddWithValue("@oid", optionId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subFields.Add(new SubField
                            {
                                SubFieldId = Convert.ToInt32(reader["subfield_id"]),
                                SubFieldName = reader["subfield_name"].ToString(),
                                SubFieldType = reader["field_type_name"].ToString(),
                                SubFieldTypeId = Convert.ToInt32(reader["subfield_type"]),
                                IsMandatory = Convert.ToBoolean(reader["is_mandatory"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            // return subFields;
            return subFields ?? new List<SubField>();
        }


        public List<ExitDeclarationFormVM> GetEmployeeDetailsAutofilled(string empcode)
        {
            List<ExitDeclarationFormVM> employees = new List<ExitDeclarationFormVM>();
            DataTable dt = new DataTable();

            try
            {
                NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
                {
                    con.Open();
                    using (var cmd = new NpgsqlCommand("select * from edf_fn_get_employee_details_for_autofill(@p_employeecode)", con))
                    {
                        cmd.Parameters.AddWithValue("p_employeecode", empcode);

                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                foreach (DataRow drow in dt.Rows)
                {
                    ExitDeclarationFormVM emp = new ExitDeclarationFormVM
                    {
                        employeecode = drow["employeecode"] == DBNull.Value ? "" : drow["employeecode"].ToString(),
                        employeename = drow["employeename"] == DBNull.Value ? "" : drow["employeename"].ToString(),
                        employee_email = drow["email"] == DBNull.Value ? "" : drow["email"].ToString(),
                        department = drow["department"] == DBNull.Value ? "" : drow["department"].ToString(),
                        sub_department = drow["sub_department"] == DBNull.Value ? "" : drow["sub_department"].ToString(),
                        designation = drow["designation"] == DBNull.Value ? "" : drow["designation"].ToString(),
                        last_place_of_posting = drow["last_place_of_posting"] == DBNull.Value ? "" : drow["last_place_of_posting"].ToString(),
                        date_of_appointment = string.IsNullOrWhiteSpace(drow["dateofjoining"]?.ToString()) ? (DateTime?)null : DateTime.Parse(drow["dateofjoining"].ToString()),
                        date_of_relieving = string.IsNullOrWhiteSpace(drow["dateofleaving"]?.ToString()) ? (DateTime?)null : DateTime.Parse(drow["dateofleaving"].ToString()),
                        exitdate = string.IsNullOrWhiteSpace(drow["exitdate"]?.ToString()) ? (DateTime?)null : DateTime.Parse(drow["exitdate"].ToString()),
                        role = drow["role"] == DBNull.Value ? "" : drow["role"].ToString()
                    };

                    employees.Add(emp);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                employees = new List<ExitDeclarationFormVM>();
            }

            return employees;
        }


        public List<NominationDetail> GetNominationDependentsByEmpID(int? empid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionStringENF);
            List<NominationDetail> nomDetails = new List<NominationDetail>();
            DataTable dt = new DataTable();

            try
            {
                using (con = new NpgsqlConnection(CommonHelper.GetConnectionStringENF))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from edf_fn_get_nominationdependent_for_exit_declaration(@p_empid)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_empid", empid);
                        cmd.Connection = con;

                        using (NpgsqlDataAdapter SqDA = new NpgsqlDataAdapter(cmd))
                        {
                            SqDA.Fill(dt);
                        }
                    }

                    if (dt.Rows.Count == 0)
                    {
                        nomDetails = new List<NominationDetail>();
                    }
                    else
                    {
                        foreach (DataRow drow in dt.Rows)
                        {
                            NominationDetail modobj = new NominationDetail();
                            modobj.DependentName = string.IsNullOrWhiteSpace(drow["dependentname"].ToString()) ? "" : drow["dependentname"].ToString();
                            modobj.Date_of_birth = drow["date_of_birth"] == DBNull.Value ? "" : Convert.ToDateTime(drow["date_of_birth"]).ToString("dd-MM-yyyy");
                            modobj.Gender = string.IsNullOrWhiteSpace(drow["gender"].ToString()) ? "" : drow["gender"].ToString();
                            modobj.Relation = string.IsNullOrWhiteSpace(drow["relationship_name"].ToString()) ? "" : drow["relationship_name"].ToString();
                            modobj.Age = string.IsNullOrWhiteSpace(drow["age_years"].ToString()) ? 0 : Convert.ToInt32(drow["age_years"].ToString());
                            nomDetails.Add(modobj);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                nomDetails = new List<NominationDetail>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return nomDetails;
        }

        #region Check eligibility Form2 A
        public bool GetEmployeeElg2ADOE(string employeeid)
        {
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                try
                {
                    con.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("employee_id", employeeid);

                    bool isEligible = con.ExecuteScalar<bool>(
                        "select mdcl_fn_is_form2a_doe_eligible(@employee_id)",
                        parameters
                    );

                    return isEligible;
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    return false;
                }
            }
        }

        #endregion

        public ResponseModel SaveExitForm(ExitDeclarationFormVM request, string actionType)
        {
            var response = new ResponseModel();

            bool is_active = true;
            using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int undertakingformId;

                        // --- Save employee-level data first ---
                        using (var cmd = new NpgsqlCommand("edf_fn_save_undertaking_form_employee", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            //cmd.Parameters.AddWithValue("p_employeecode", request.employeecode);
                            //cmd.Parameters.AddWithValue("p_employeename", request.employeename);
                            //cmd.Parameters.AddWithValue("p_designation", request.designation);
                            //cmd.Parameters.AddWithValue("p_department", request.department);
                            //cmd.Parameters.AddWithValue("p_last_place_of_posting", request.last_place_of_posting);

                            cmd.Parameters.Add("p_employeecode", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.employeecode;
                            cmd.Parameters.Add("p_employeename", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.employeename;
                            cmd.Parameters.Add("p_designation", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.designation;
                            cmd.Parameters.Add("p_department", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.department;
                            cmd.Parameters.Add("p_last_place_of_posting", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.last_place_of_posting;


                            cmd.Parameters.AddWithValue("p_date_of_appointment", request.date_of_appointment);
                            //cmd.Parameters.AddWithValue("p_date_of_appointment",DateTime.UtcNow);

                            //cmd.Parameters.AddWithValue("p_mobile_no", request.mobile_no);
                            //cmd.Parameters.AddWithValue("p_alternate_contact_number", request.alternate_contact_no);
                            //cmd.Parameters.AddWithValue("p_personalemailaddress", request.personal_email_id);

                            cmd.Parameters.Add("p_mobile_no", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.mobile_no;
                            cmd.Parameters.Add("p_alternate_contact_number", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.alternate_contact_no;
                            cmd.Parameters.Add("p_personalemailaddress", NpgsqlTypes.NpgsqlDbType.Varchar).Value = request.personal_email_id;

                            cmd.Parameters.AddWithValue("p_permanent_address", request.permanent_address);
                            cmd.Parameters.AddWithValue("p_current_address", request.current_address);
                            //cmd.Parameters.AddWithValue("p_date_of_relieving", request.date_of_relieving);
                            cmd.Parameters.AddWithValue("p_date_of_relieving", request.date_of_relieving?.ToString("dd-MM-yyyy"));

                            cmd.Parameters.AddWithValue("p_total_period_of_service", request.total_period_of_service);
                            //cmd.Parameters.AddWithValue("p_total_period_of_service", "27 Years 3 Months 25 Days");
                            cmd.Parameters.AddWithValue("p_sepration_type", request.separation_id);
                            cmd.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);
                            cmd.Parameters.AddWithValue("p_created_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("p_action_type", actionType ?? "draft");
                            cmd.Parameters.AddWithValue("p_is_active", is_active);

                            //cmd.Parameters.AddWithValue("p_employee_email", (object)request.employee_email);

                            cmd.Parameters.Add("p_employee_email", NpgsqlTypes.NpgsqlDbType.Varchar).Value = (object)request.employee_email ?? DBNull.Value;
                            cmd.Parameters.AddWithValue("p_is_demise_case", request.is_demise);


                            undertakingformId = (int)cmd.ExecuteScalar();
                        }

                        // --- Save Module/Field data ---

                        foreach (var module in request.Modules ?? Enumerable.Empty<ModuleModel>())
                        {
                            var moduleFields = module.Fields?
                                .Select(f => new
                                {
                                    f.FieldId,
                                    f.FieldName,
                                    f.FieldTypeName,
                                    f.IsMandatory,
                                    f.SortOrder,
                                    f.FieldValue,
                                    Options = f.Options?.Select(o => new
                                    {
                                        o.OptionId,
                                        o.OptionName,
                                        o.OptionValue,
                                        SubFields = o.SubFields?.Select(sf => new
                                        {
                                            sf.SubFieldId,
                                            sf.SubFieldName,
                                            sf.SubFieldType,
                                            sf.SubFieldTypeId,
                                            sf.IsMandatory,
                                            SubFieldValue = sf.SubFieldValue
                                        }).ToList()
                                    }).ToList()
                                })
                                .ToList();

                            string formDataJson = JsonConvert.SerializeObject(moduleFields ?? new object());

                            using (var cmd = new NpgsqlCommand("edf_fn_save_undertaking_form_modulewise", conn, tran))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.AddWithValue("p_id", DBNull.Value);
                                cmd.Parameters.AddWithValue("p_undertakingform_id", undertakingformId);
                                cmd.Parameters.AddWithValue("p_sepration_type", request.separation_id);
                                cmd.Parameters.AddWithValue("p_module_id", module.module_id);
                                cmd.Parameters.AddWithValue("p_form_data", NpgsqlTypes.NpgsqlDbType.Jsonb, formDataJson);
                                cmd.Parameters.AddWithValue("p_is_active", true);
                                //  cmd.Parameters.AddWithValue("p_action_type", actionType ?? "draft");
                                cmd.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);
                                cmd.Parameters.AddWithValue("p_created_date", DateTime.UtcNow);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();

                        response.Status = true;
                        response.Message = actionType == "draft" ? "Form saved as Draft" : "Form submitted successfully";
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogging.LogException(ex);
                        tran.Rollback();
                        response.Status = false;
                        response.Message = ex.Message;
                    }
                }
            }

            return response;
        }

        public List<ExitDeclarationFormVM> GetUndertakingFormList()
        {
            List<ExitDeclarationFormVM> employees = new List<ExitDeclarationFormVM>();
            string employeeCode = UserManager.User.employeecode;
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    string query = "SELECT * FROM public.edf_fn_get_exit_dec_undertaking_form_list(@empcode)";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("empcode", employeeCode);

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

                                    date_of_appointment = reader["date_of_appointment"] != DBNull.Value
                                 ? (DateTime?)reader["date_of_appointment"]
                                 : null,

                                    mobile_no = reader["contact_number"]?.ToString(),
                                    alternate_contact_no = reader["alternate_contact_number"]?.ToString(),
                                    personal_email_id = reader["personalemailaddress"]?.ToString(),
                                    permanent_address = reader["permanent_address"]?.ToString(),
                                    current_address = reader["current_address"]?.ToString(),

                                    date_of_relieving = reader["date_of_relieving"] != DBNull.Value
                               ? (DateTime?)reader["date_of_relieving"]
                               : null,

                                    total_period_of_service = reader["total_period_of_service"]?.ToString(),
                                    separation_id = reader["sepration_type_id"] != DBNull.Value
                           ? Convert.ToInt32(reader["sepration_type_id"])
                           : 0,
                                    separation_type = reader["separation_type_name"]?.ToString(),
                                    created_by = reader["created_by"]?.ToString(),
                                    created_date = reader["created_date"] != DBNull.Value
                          ? (DateTime)reader["created_date"]
                          : DateTime.Now,

                                    is_save_for_later = reader["is_save_for_later"] != DBNull.Value
                                ? Convert.ToBoolean(reader["is_save_for_later"])
                                : false,
                                    IsApproved = reader["is_approved"] != DBNull.Value
    ? Convert.ToBoolean(reader["is_approved"])
    : (bool?)null

                                };

                                employees.Add(emp);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                Console.WriteLine("Error occurred while fetching Undertaking Form List: " + ex.Message);
            }

            return employees;
        }


        public List<ExitDeclarationFormVM> GetUndertakingDemiseFormList()
        {
            List<ExitDeclarationFormVM> employees = new List<ExitDeclarationFormVM>();
            string employeeCode = UserManager.User.employeecode;
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    string query = "SELECT * FROM public.edf_fn_get_exit_dec_undertaking_frm_demise_list()";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        //cmd.Parameters.AddWithValue("empcode", employeeCode);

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

                                    date_of_appointment = reader["date_of_appointment"] != DBNull.Value
                                 ? (DateTime?)reader["date_of_appointment"]
                                 : null,

                                    mobile_no = reader["contact_number"]?.ToString(),
                                    alternate_contact_no = reader["alternate_contact_number"]?.ToString(),
                                    personal_email_id = reader["personalemailaddress"]?.ToString(),
                                    permanent_address = reader["permanent_address"]?.ToString(),
                                    current_address = reader["current_address"]?.ToString(),

                                    date_of_relieving = reader["date_of_relieving"] != DBNull.Value
                               ? (DateTime?)reader["date_of_relieving"]
                               : null,

                                    total_period_of_service = reader["total_period_of_service"]?.ToString(),
                                    separation_id = reader["sepration_type_id"] != DBNull.Value
                           ? Convert.ToInt32(reader["sepration_type_id"])
                           : 0,
                                    separation_type = reader["separation_type_name"]?.ToString(),
                                    created_by = reader["created_by"]?.ToString(),
                                    created_date = reader["created_date"] != DBNull.Value
                          ? (DateTime)reader["created_date"]
                          : DateTime.Now,

                                    is_save_for_later = reader["is_save_for_later"] != DBNull.Value
                                ? Convert.ToBoolean(reader["is_save_for_later"])
                                : false,
                                    IsApproved = reader["is_approved"] != DBNull.Value
    ? Convert.ToBoolean(reader["is_approved"])
    : (bool?)null

                                };

                                employees.Add(emp);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                Console.WriteLine("Error occurred while fetching Undertaking Form List: " + ex.Message);
            }

            return employees;
        }

        //public string GetUndertakingForms(int id, string empcd)
        //{
        //    try
        //    {
        //        CommonHelper.write_log($"[GetUndertakingForms] Method started with id={id}, empcd={empcd}");

        //        using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
        //        {
        //            CommonHelper.write_log("[GetUndertakingForms] Opening DB connection...");
        //            conn.Open();
        //            CommonHelper.write_log("[GetUndertakingForms] DB connection opened.");

        //            using (var cmd = new NpgsqlCommand("SELECT public.edf_fn_get_undertaking_form_data_for_pdf(@p_id, @p_employee_code)", conn))
        //            {
        //                CommonHelper.write_log("[GetUndertakingForms] Preparing SQL command and parameters...");

        //                cmd.Parameters.AddWithValue("p_id", id);
        //                CommonHelper.write_log($"[GetUndertakingForms] Added parameter: p_id = {id}");

        //                if (string.IsNullOrEmpty(empcd))
        //                {
        //                    cmd.Parameters.AddWithValue("p_employee_code", DBNull.Value);
        //                    CommonHelper.write_log("[GetUndertakingForms] Added parameter: p_employee_code = NULL");
        //                }
        //                else
        //                {
        //                    cmd.Parameters.AddWithValue("p_employee_code", empcd);
        //                    CommonHelper.write_log($"[GetUndertakingForms] Added parameter: p_employee_code = {empcd}");
        //                }
        //                CommonHelper.write_log("[GetUndertakingForms] Executing SQL command...");
        //                var jsonResult = cmd.ExecuteScalar()?.ToString();
        //                CommonHelper.write_log($"[GetUndertakingForms] SQL command executed. Result: {(jsonResult ?? "NULL")}");

        //                return jsonResult ?? "{}";
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonHelper.write_log($"[GetUndertakingForms] Exception: {ex.Message}");
        //        CommonHelper.write_log($"[GetUndertakingForms] StackTrace: {ex.StackTrace}");
        //        ExceptionLogging.LogException(ex);
        //        return "{}";
        //    }
        //}

        public string GetUndertakingFormsforPDF(int id)
        {

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT public.edf_fn_get_undertaking_form_data_for_pdf(@p_id)", conn))
                    {

                        cmd.Parameters.AddWithValue("p_id", id);

                        var jsonResult = cmd.ExecuteScalar()?.ToString();

                        return jsonResult ?? "{}";
                    }
                }
            }
            catch (Exception ex)
            {
                CommonHelper.write_log($"Message: {ex.Message}");
                ExceptionLogging.LogException(ex);
                return "{}";
            }
        }

        public string GetUndertakingFormsforAppRej(int id, string empcd)
        {
            try
            {

                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT public.edf_fn_get_undertaking_form_data_for_apprej(@p_id, @p_employee_code)", conn))
                    {

                        cmd.Parameters.AddWithValue("p_id", id);

                        cmd.Parameters.AddWithValue("p_employee_code", empcd);

                        var jsonResult = cmd.ExecuteScalar()?.ToString();

                        return jsonResult ?? "{}";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return "{}";
            }
        }


        public ExitDeclarationFormVM GetUndertakingFormsByEmpCode(int id, string empcd)
        {
            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_employee_submission_details(@p_id, @p_employee_code)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);

                        if (string.IsNullOrEmpty(empcd))
                            cmd.Parameters.AddWithValue("p_employee_code", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("p_employee_code", empcd);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var model = new ExitDeclarationFormVM
                                {
                                    id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    employeecode = reader["employeecode"]?.ToString(),
                                    employeename = reader["employeename"]?.ToString(),
                                    employee_email = reader["employee_email"]?.ToString(),
                                    designation = reader["designation"]?.ToString(),
                                    department = reader["department"]?.ToString(),
                                    last_place_of_posting = reader["last_place_of_posting"]?.ToString(),
                                    date_of_appointment = reader["date_of_appointment"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["date_of_appointment"]) : null,
                                    mobile_no = reader["contact_number"]?.ToString(),
                                    alternate_contact_no = reader["alternate_contact_number"]?.ToString(),
                                    personal_email_id = reader["personalemailaddress"]?.ToString(),
                                    permanent_address = reader["permanent_address"]?.ToString(),
                                    current_address = reader["current_address"]?.ToString(),
                                    date_of_relieving = reader["date_of_relieving"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["date_of_relieving"]) : null,
                                    total_period_of_service = reader["total_period_of_service"]?.ToString(),
                                    separation_id = reader["separation_id"] != DBNull.Value
                        ? Convert.ToInt32(reader["separation_id"])
                        : 0,

                                    separation_type = reader["separation_type"] != DBNull.Value
                        ? reader["separation_type"].ToString()
                        : string.Empty,
                                    created_by = reader["created_by"]?.ToString(),
                                    is_save_for_later = reader["is_save_for_later"] != DBNull.Value && Convert.ToBoolean(reader["is_save_for_later"]),
                                    IsApproved = reader["is_approved"] != DBNull.Value ? (bool?)Convert.ToBoolean(reader["is_approved"]) : null,
                                    created_date = reader["created_date"] != DBNull.Value ? Convert.ToDateTime(reader["created_date"]) : DateTime.MinValue
                                };

                                return model;
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                throw;
            }
        }

        public ExitDeclarationFormVM GetEditUndertakingFormbyId(int id, string empcd)
        {
            ExitDeclarationFormVM form = null;
            var modules = new List<ModuleModel>();
            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("public.edf_fn_get_undertaking_form_by_id", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_employeecode", empcd);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (form == null)
                                {
                                    form = new ExitDeclarationFormVM
                                    {
                                        id = reader["submission_id"] as int? ?? 0,
                                        employeecode = reader["employeecode"]?.ToString(),
                                        employeename = reader["employeename"]?.ToString(),
                                        employee_email = reader["employee_email"]?.ToString(),
                                        designation = reader["designation"]?.ToString(),
                                        department = reader["department"]?.ToString(),
                                        last_place_of_posting = reader["last_place_of_posting"]?.ToString(),

                                        // date_of_appointment = reader["date_of_appointment"] as DateTime?,
                                        date_of_appointment = reader["date_of_appointment"] as DateTime?,

                                        mobile_no = reader["contact_number"]?.ToString(),
                                        alternate_contact_no = reader["alternate_contact_number"]?.ToString(),
                                        personal_email_id = reader["personalemailaddress"]?.ToString(),
                                        permanent_address = reader["permanent_address"]?.ToString(),
                                        current_address = reader["current_address"]?.ToString(),

                                        //date_of_relieving = reader["date_of_relieving"] as DateTime?,

                                        DateOfRelieving = reader["date_of_relieving"]?.ToString(),

                                        total_period_of_service = reader["total_period_of_service"]?.ToString(),
                                        separation_id = reader["sepration_type"] as int? ?? 0,
                                        created_by = reader["created_by"]?.ToString(),
                                        created_date = reader["created_date"] as DateTime? ?? DateTime.Now,
                                        is_save_for_later = reader["is_save_for_later"] as bool? ?? false,
                                        IsApproved = reader["is_approved"] as bool?,
                                        is_demise = reader["is_demise_case"] as bool? ?? false,
                                        rejected_by = reader["rejected_by"]?.ToString(),
                                        rejected_date = reader["rejected_date"] as DateTime? ?? DateTime.MinValue,
                                        //is_demise = reader["is_demise"] as bool?,
                                        Modules = new List<ModuleModel>()
                                    };

                                }

                                // Module mapping
                                if (reader["module_id"] != DBNull.Value)
                                {
                                    var module = new ModuleModel
                                    {
                                        module_id = reader["module_id"] as int? ?? 0,
                                        module_name = reader["module_name"]?.ToString(),
                                        Fields = new List<FieldDetail>()
                                    };

                                    // Parse form_data (JSONB -> C# object)
                                    if (reader["form_data"] != DBNull.Value)
                                    {
                                        var json = reader["form_data"].ToString();

                                        if (json.TrimStart().StartsWith("["))
                                        {
                                            module.Fields = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FieldDetail>>(json);
                                        }

                                        else
                                        {
                                            var field = Newtonsoft.Json.JsonConvert.DeserializeObject<FieldDetail>(json);
                                            module.Fields = new List<FieldDetail> { field };
                                        }


                                        foreach (var field in module.Fields)
                                        {
                                            if (field.FieldTypeName == "date" && !string.IsNullOrEmpty(field.FieldValue))
                                            {
                                                DateTime dt;
                                                // Try DD-MM-YYYY
                                                if (DateTime.TryParseExact(field.FieldValue, "dd-MM-yyyy",
                                                                            CultureInfo.InvariantCulture,
                                                                            DateTimeStyles.None, out dt))
                                                {
                                                    field.FieldValue = dt.ToString("yyyy-MM-dd");
                                                }
                                                // Try general parse (e.g., yyyy/MM/dd)
                                                else if (DateTime.TryParse(field.FieldValue, out dt))
                                                {
                                                    field.FieldValue = dt.ToString("yyyy-MM-dd");
                                                }
                                                else
                                                {
                                                    // Invalid date string, set empty
                                                    field.FieldValue = "";
                                                }
                                            }
                                        }

                                    }

                                    // Add module to the list regardless of form_data
                                    modules.Add(module);
                                }
                            }

                        }
                    }
                }

                if (form != null)
                    form.Modules = modules;
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                CommonHelper.write_log($"Error in GetEditUndertakingFormbyId: {ex.Message}");
            }
            return form;
        }

        public List<ModuleModel> GetModuleNames()
        {
            var res = new List<ModuleModel>();
            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    string query = "select * from edf_fn_get_module_names()";
                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        con.Open();
                        using (NpgsqlDataReader read = cmd.ExecuteReader())
                        {
                            while (read.Read())
                            {
                                ModuleModel module = new ModuleModel
                                {
                                    module_id = read["module_id"] != DBNull.Value ? Convert.ToInt32(read["module_id"]) : 0,
                                    module_name = read["module_name"]?.ToString()
                                };
                                res.Add(module);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return new List<ModuleModel>();
            }
            return res;
        }

        public List<FieldOption> GetDropdownOptionsList(int fieldId)
        {
            var options = new List<FieldOption>();
            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_field_options(@fieldId)", conn))
                    {
                        cmd.Parameters.AddWithValue("fieldId", fieldId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                options.Add(new FieldOption
                                {
                                    OptionId = reader.GetInt32(reader.GetOrdinal("option_id")),
                                    OptionName = reader.GetString(reader.GetOrdinal("option_value")),
                                    OptionValue = reader.GetString(reader.GetOrdinal("option_value")),
                                    IsMandatory = reader.GetBoolean(reader.GetOrdinal("is_mandatory"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching subfields: " + ex.Message);
            }

            return options;
        }

        public List<SubField> GetSubFieldsList(int optionId)
        {
            var subfields = new List<SubField>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_fields_by_option(@p_option_id)", conn))
                    {

                        cmd.Parameters.AddWithValue("p_option_id", optionId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                subfields.Add(new SubField
                                {
                                    SubFieldId = reader.GetInt32(reader.GetOrdinal("subfield_id")),
                                    SubFieldName = reader.GetString(reader.GetOrdinal("subfield_name")),
                                    SubFieldType = reader.GetString(reader.GetOrdinal("subfield_type_name")),
                                    //SubFieldTypeId = reader.GetInt32(reader.GetOrdinal("subfield_type")),
                                    IsMandatory = reader.GetBoolean(reader.GetOrdinal("is_mandatory"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching subfields: " + ex.Message);
            }

            return subfields;
        }


        public ResponseModel UpdateExitForm(ExitDeclarationFormVM request, string actionType)
        {
            var response = new ResponseModel();
            bool isActive = true;
            // var actionType = "submit";
            string empcode = UserManager.User.employeecode;

            using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int undertakingFormId;

                        // --- Save employee-level data ---
                        using (var cmd = new NpgsqlCommand("edf_fn_update_undertaking_form_employee", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            //cmd.Parameters.AddWithValue("p_formid", request.id);
                            cmd.Parameters.AddWithValue("p_id", request.id);
                            cmd.Parameters.AddWithValue("p_employeecode", request.employeecode ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_employeename", request.employeename ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_employee_email", request.employee_email ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_designation", request.designation ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_department", request.department ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_last_place_of_posting", request.last_place_of_posting ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_date_of_appointment", request.date_of_appointment ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_mobile_no", request.mobile_no ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_alternate_contact_number", request.alternate_contact_no ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_personalemailaddress", request.personal_email_id ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_permanent_address", request.permanent_address ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_current_address", request.current_address ?? (object)DBNull.Value);

                            //cmd.Parameters.AddWithValue("p_date_of_relieving", request.date_of_relieving ?? (object)DBNull.Value);
                            //cmd.Parameters.AddWithValue("p_date_of_relieving", request.date_of_relieving?.ToString("dd-MM-yyyy"));
                            cmd.Parameters.AddWithValue("p_date_of_relieving",
    request.date_of_relieving.HasValue
        ? request.date_of_relieving.Value.ToString("dd-MM-yyyy")
        : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_total_period_of_service", request.total_period_of_service ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("p_sepration_type", request.separation_id);
                            cmd.Parameters.AddWithValue("p_created_by", empcode);
                            cmd.Parameters.AddWithValue("p_created_date", DateTime.UtcNow);
                            cmd.Parameters.AddWithValue("p_action_type", actionType);
                            cmd.Parameters.AddWithValue("p_is_active", isActive);
                            cmd.Parameters.AddWithValue("p_rejected_by", DBNull.Value);
                            cmd.Parameters.AddWithValue("p_rejected_date", DBNull.Value);

                            undertakingFormId = (int)cmd.ExecuteScalar();
                        }

                        // --- Save module/field data ---
                        bool isFirst = true;
                        foreach (var module in request.Modules ?? Enumerable.Empty<ModuleModel>())
                        {
                            var moduleFields = module.Fields?
                                .Select(f => new
                                {
                                    f.FieldId,
                                    f.FieldName,
                                    f.FieldTypeName,
                                    f.IsMandatory,
                                    f.SortOrder,
                                    f.FieldValue,
                                    Options = f.Options?.Select(o => new
                                    {
                                        o.OptionId,
                                        o.OptionName,
                                        o.OptionValue,
                                        SubFields = o.SubFields?.Select(sf => new
                                        {
                                            sf.SubFieldId,
                                            sf.SubFieldName,
                                            sf.SubFieldType,
                                            sf.SubFieldTypeId,
                                            sf.IsMandatory,
                                            sf.SubFieldValue
                                        }).ToList()
                                    }).ToList()
                                })
                                .ToList();

                            string formDataJson = JsonConvert.SerializeObject(moduleFields ?? new object());

                            using (var cmd = new NpgsqlCommand("edf_fn_update_undertaking_form_modulewise", conn, tran))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                //cmd.Parameters.AddWithValue("p_id", DBNull.Value);
                                cmd.Parameters.AddWithValue("p_undertakingform_id", undertakingFormId);
                                cmd.Parameters.AddWithValue("p_sepration_type", request.separation_id);
                                cmd.Parameters.AddWithValue("p_module_id", module.module_id);
                                cmd.Parameters.AddWithValue("p_form_data", NpgsqlTypes.NpgsqlDbType.Jsonb, formDataJson);
                                cmd.Parameters.AddWithValue("p_is_active", true);
                                cmd.Parameters.AddWithValue("p_created_by", UserManager.User?.employeecode ?? "system");
                                cmd.Parameters.AddWithValue("p_created_date", DateTime.UtcNow);
                                cmd.Parameters.AddWithValue("p_is_first_call", isFirst);

                                cmd.ExecuteNonQuery();
                            }
                            isFirst = false;
                        }

                        tran.Commit();

                        response.Status = true;
                        response.Message = "Update Undertaking Form successfully";
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        response.Status = false;
                        response.Message = $"Error while update exit form: {ex.Message}";
                    }
                }
            }

            return response;
        }


    }
}



