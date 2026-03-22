using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using Newtonsoft.Json;
using Npgsql;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer.ExitDeclaration
{
    public class DALExitDeclaration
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
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from  edf_fn_get_separationtypelist()", con))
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

        public List<DropdownModel> GetModuleType(int? id)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<DropdownModel> moduleType = new List<DropdownModel>();
            DataTable dt = new DataTable();

            try
            {
                using (con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from edf_fn_get_modulename_byseprationid(@p_id)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_id", id);
                        cmd.Connection = con;

                        using (NpgsqlDataAdapter SqDA = new NpgsqlDataAdapter(cmd))
                        {
                            SqDA.Fill(dt);
                        }
                    }

                    if (dt.Rows.Count == 0)
                    {
                        moduleType = new List<DropdownModel>();
                    }
                    else
                    {
                        foreach (DataRow drow in dt.Rows)
                        {
                            DropdownModel modobj = new DropdownModel();
                            modobj.dropdown_key = string.IsNullOrWhiteSpace(drow["id"].ToString()) ? 0 : Convert.ToInt32(drow["id"].ToString());
                            modobj.dropdown_name = string.IsNullOrWhiteSpace(drow["name"].ToString()) ? "" : drow["name"].ToString();
                            moduleType.Add(modobj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                moduleType = new List<DropdownModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return moduleType;
        }

        public List<DropdownModel> GetFieldType()
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<DropdownModel> fieldType = new List<DropdownModel>();
            DataTable dt = new DataTable();

            try
            {
                using (con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select * from edf_fn_get_fieldtypelist()", con))
                    {
                        cmd.Connection = con;

                        using (NpgsqlDataAdapter SqDA = new NpgsqlDataAdapter(cmd))
                        {
                            SqDA.Fill(dt);
                        }
                    }

                    if (dt.Rows.Count == 0)
                    {
                        fieldType = new List<DropdownModel>();
                    }
                    else
                    {
                        foreach (DataRow drow in dt.Rows)
                        {
                            DropdownModel fieldobj = new DropdownModel();
                            fieldobj.dropdown_key = string.IsNullOrWhiteSpace(drow["id"].ToString()) ? 0 : Convert.ToInt32(drow["id"].ToString());
                            fieldobj.dropdown_name = string.IsNullOrWhiteSpace(drow["name"].ToString()) ? "" : drow["name"].ToString();
                            fieldType.Add(fieldobj);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                fieldType = new List<DropdownModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return fieldType;
        }

        public ResponseModel SaveFormCreation(ExitDeclarationModel model)
        {
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                ResponseModel Response = new ResponseModel();
                NpgsqlTransaction trans = null;

                //CommonHelper.write_log("SaveFormCreation started.");

                try
                {
                    con.Open();
                    //CommonHelper.write_log("Database connection opened.");

                    trans = con.BeginTransaction();
                    //CommonHelper.write_log("Transaction started.");

                    int sortOrder = 1;

                    foreach (var field in model.Fields)
                    {
                        CommonHelper.write_log($"Processing field | FieldName={field.FieldName}, FieldTypeId={field.FieldTypeId}");

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("p_separation_id", model.SeparationId);
                        parameters.Add("p_module_id", model.ModuleId);
                        parameters.Add("p_field_name", field.FieldName);
                        parameters.Add("p_field_type_id", field.FieldTypeId);
                        parameters.Add("p_sort_order", sortOrder++);
                        parameters.Add("p_is_mandatory", field.IsMandatory);
                        parameters.Add("p_is_active", true);
                        parameters.Add("p_created_by", UserManager.User.employeecode);
                        parameters.Add("p_created_date", DateTime.UtcNow);

                        if (field.Options != null && field.Options.Any())
                        {
                            var optionsJson = JsonConvert.SerializeObject(field.Options);
                            parameters.Add("p_options", optionsJson, DbType.String);
                            //CommonHelper.write_log($"Processing field | FieldName={field.FieldName}");
                        }
                        else
                        {
                            parameters.Add("p_options", null, DbType.String);
                            //CommonHelper.write_log("$No options | FieldName={field.FieldName}");

                        }

                        con.Execute(
                            "SELECT public.edf_fn_save_separationwiseformcontent(" +
                            ":p_separation_id, :p_module_id, :p_field_name, :p_field_type_id, :p_sort_order, " +
                            ":p_is_mandatory, :p_is_active, :p_created_by, :p_created_date, CAST(:p_options AS jsonb))",
                            parameters,
                            trans
                        );
                        //CommonHelper.write_log($"No options | FieldName={field.FieldName}");

                    }

                    trans.Commit();
                    //CommonHelper.write_log("Transaction committed successfully.");
                    Response.Status = true;
                    Response.Message = "Form data saved successfully";
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    Response.Status = false;
                    Response.Message = "Failed to save form data";
                    trans?.Rollback();
                }
                finally
                {
                    con.Close();
                }

                return Response;
            }
        }

        public List<ExitDeclarationModel> GetDistinctSeparationModuleList()
        {
            var list = new List<ExitDeclarationModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("select * from edf_fn_get_distinct_separation_module()", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new ExitDeclarationModel
                                {
                                    SeparationId = reader.IsDBNull(reader.GetOrdinal("separation_id"))
                                        ? 0
                                        : reader.GetInt32(reader.GetOrdinal("separation_id")),

                                    SeparationType = reader.IsDBNull(reader.GetOrdinal("separation_type"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("separation_type")),

                                    ModuleId = reader.IsDBNull(reader.GetOrdinal("module_id"))
                                        ? 0
                                        : reader.GetInt32(reader.GetOrdinal("module_id")),

                                    ModuleName = reader.IsDBNull(reader.GetOrdinal("module_name"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("module_name")),

                                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                };

                                list.Add(model);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }

        public List<ExitDeclarationModel> ExitDeclarationFormList(int? separationId = null, int? moduleId = null)
        {
            var formList = new List<ExitDeclarationModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("select * from get_formcontent_details_new(@p_separation_id, @p_module_id, @p_field_id)", con))
                    {
                        cmd.Parameters.AddWithValue("p_separation_id", (object)separationId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("p_module_id", (object)moduleId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("p_field_id", (object)null ?? DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int fieldIdVal = reader.IsDBNull(reader.GetOrdinal("field_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("field_id"));
                                int sepId = reader.IsDBNull(reader.GetOrdinal("separation_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("separation_id"));
                                int modId = reader.IsDBNull(reader.GetOrdinal("module_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("module_id"));

                                var model = formList.FirstOrDefault(x => x.SeparationId == sepId && x.ModuleId == modId);
                                if (model == null)
                                {
                                    model = new ExitDeclarationModel
                                    {
                                        Id = fieldIdVal,
                                        SeparationId = sepId,
                                        SeparationType = reader.IsDBNull(reader.GetOrdinal("separation_name")) ? null : reader.GetString(reader.GetOrdinal("separation_name")),
                                        ModuleId = modId,
                                        ModuleName = reader.IsDBNull(reader.GetOrdinal("module_name")) ? null : reader.GetString(reader.GetOrdinal("module_name")),
                                        CreatedBy = reader.IsDBNull(reader.GetOrdinal("created_by")) ? null : reader.GetString(reader.GetOrdinal("created_by")),
                                        CreatedDate = reader.IsDBNull(reader.GetOrdinal("created_date")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("created_date")),
                                        IsActive = !reader.IsDBNull(reader.GetOrdinal("is_active")) && reader.GetBoolean(reader.GetOrdinal("is_active")),
                                        Fields = new List<FieldDetail>()
                                    };
                                    formList.Add(model);
                                }

                                string fieldName = reader.IsDBNull(reader.GetOrdinal("field_name")) ? null : reader.GetString(reader.GetOrdinal("field_name"));
                                var field = model.Fields.FirstOrDefault(f => f.FieldId == fieldIdVal);
                                if (field == null)
                                {
                                    field = new FieldDetail
                                    {
                                        FieldId = fieldIdVal,
                                        FieldName = fieldName,
                                        FieldTypeId = reader.IsDBNull(reader.GetOrdinal("field_type_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("field_type_id")),
                                        FieldType = reader.IsDBNull(reader.GetOrdinal("field_type_name")) ? null : reader.GetString(reader.GetOrdinal("field_type_name")),
                                        SortOrder = reader.IsDBNull(reader.GetOrdinal("sort_order")) ? 0 : reader.GetInt32(reader.GetOrdinal("sort_order")),
                                        IsMandatory = !reader.IsDBNull(reader.GetOrdinal("is_mandatory")) && reader.GetBoolean(reader.GetOrdinal("is_mandatory")),
                                        IsActive = !reader.IsDBNull(reader.GetOrdinal("is_active")) && reader.GetBoolean(reader.GetOrdinal("is_active")),
                                        Options = new List<FieldOption>()
                                    };
                                    model.Fields.Add(field);
                                }

                                if (!reader.IsDBNull(reader.GetOrdinal("option_id")))
                                {
                                    int optionId = reader.IsDBNull(reader.GetOrdinal("option_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("option_id"));
                                    string optionValue = reader.IsDBNull(reader.GetOrdinal("option_value")) ? null : reader.GetString(reader.GetOrdinal("option_value"));

                                    var option = field.Options.FirstOrDefault(o => o.OptionId == optionId);

                                    if (option == null)
                                    {
                                        option = new FieldOption
                                        {
                                            OptionId = optionId,
                                            OptionValue = optionValue,
                                            IsMandatory = !reader.IsDBNull(reader.GetOrdinal("option_is_mandatory")) && reader.GetBoolean(reader.GetOrdinal("option_is_mandatory")),
                                            SubFields = new List<SubField>()
                                        };

                                        field.Options.Add(option);
                                    }

                                    if (!reader.IsDBNull(reader.GetOrdinal("subfield_name")))
                                    {
                                        option.SubFields.Add(new SubField
                                        {
                                            SubFieldId = reader.IsDBNull(reader.GetOrdinal("subfield_id"))
                                                         ? 0
                                                         : reader.GetInt32(reader.GetOrdinal("subfield_id")),
                                            SubFieldName = reader.GetString(reader.GetOrdinal("subfield_name")),
                                            SubFieldType = reader.IsDBNull(reader.GetOrdinal("subfield_type"))
                                                           ? null
                                                           : reader.GetString(reader.GetOrdinal("subfield_type")),
                                            IsMandatory = !reader.IsDBNull(reader.GetOrdinal("subfield_is_mandatory"))
                                                          && reader.GetBoolean(reader.GetOrdinal("subfield_is_mandatory"))
                                        });
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return formList;
        }

        public ResponseModel UpdateExitDeclarationForm(ExitDeclarationModel model)
        {
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                ResponseModel Response = new ResponseModel();
                NpgsqlTransaction trans = null;

                try
                {
                    con.Open();
                    trans = con.BeginTransaction();

                    // Prepare fields JSON array
                    var fieldsJsonList = model.Fields.Select((field, index) => new
                    {
                        FieldName = field.FieldName,
                        FieldTypeId = field.FieldTypeId,
                        SortOrder = index + 1,
                        IsMandatory = field.IsMandatory,
                        IsActive = true,
                        CreatedBy = UserManager.User.employeecode,
                        CreatedDate = DateTime.UtcNow,
                        Options = field.Options
                    }).ToList();

                    var fieldsJson = JsonConvert.SerializeObject(fieldsJsonList);

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("p_separation_id", model.SeparationId);
                    parameters.Add("p_module_id", model.ModuleId);
                    parameters.Add("p_fields", fieldsJson, DbType.String);
                    parameters.Add("p_modified_by", UserManager.User.employeecode);
                    parameters.Add("p_modified_date", DateTime.UtcNow);

                    con.Execute(
                        "SELECT public.edf_fn_update_separationwiseformcontent_new(:p_separation_id, :p_module_id, CAST(:p_fields AS jsonb), :p_modified_by, :p_modified_date)",
                        parameters,
                        trans
                    );

                    Response.Status = true;
                    Response.Message = "Form data updated successfully";
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    Response.Status = false;
                    Response.Message = "Failed to update form data";
                    trans?.Rollback();
                }
                finally
                {
                    con.Close();
                }

                return Response;
            }
        }

        public ResponseModel UpdateStatus(int separationId, int moduleId, bool IsActive)
        {
            ResponseModel response = new ResponseModel();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                var parameters = new DynamicParameters();
                parameters.Add("p_separation_id", separationId);
                parameters.Add("p_module_id", moduleId);
                parameters.Add("p_is_active", IsActive);
                parameters.Add("p_modified_by", UserManager.User.employeecode);
                parameters.Add("p_modified_date", DateTime.UtcNow);

                var result = con.QueryFirstOrDefault<dynamic>(
                    @"SELECT * 
              FROM edf_fn_toggle_formcontent_status(
                   :p_separation_id,
                   :p_module_id,
                   :p_is_active,
                   :p_modified_by,
                   :p_modified_date
              )",
                    parameters
                );

                if (result != null && result.status)
                {
                    response.Status = true;
                    response.Message = result.message;
                }
                else
                {
                    response.Status = false;
                    response.Message = result?.message ?? "No record updated!";
                }
            }

            return response;
        }



    }
}