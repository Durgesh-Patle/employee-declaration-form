using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class DALReport
    {
        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);


        #region Attribute Dropdown
        public List<DropdownModel> GetFormDropdownList(string parent_key)
        {
            List<DropdownModel> res = new List<DropdownModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_attribute_units", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                DropdownModel u = new DropdownModel();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                u.attribute_type_unit_desc = reader["attribute_type_unit_desc"] is DBNull ? string.Empty : reader["attribute_type_unit_desc"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetFormDropdownList(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Employee Name for Form5 Dropdown
        public List<RelationDetails> GetEmpNameDropdown()
        {
            List<RelationDetails> res = new List<RelationDetails>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_employee_name", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                RelationDetails u = new RelationDetails();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                u.employeecode = reader["employee_code"] is DBNull ? string.Empty : reader["employee_code"].ToString();
                                u.employeename = reader["employeename"] is DBNull ? string.Empty : reader["employeename"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetEmpNameDropdown(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Applicable Dropdown
        public List<EmployeeDetails> GetApplicableDropdown()
        {
            List<EmployeeDetails> res = new List<EmployeeDetails>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_ApplicableDropdown", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //   cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                EmployeeDetails u = new EmployeeDetails();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                //  u.not_applicable = reader["employee_code"] is DBNull ? string.Empty : reader["employee_code"].ToString();
                                //  u.employeename = reader["employeename"] is DBNull ? string.Empty : reader["employeename"].ToString();
                                //  u.not_applicable = reader["employee_code"] == DBNull.Value ? string.Empty : reader["employee_code"].ToString();
                                //  u.not_applicable = reader["not_applicable"] is DBNull ? false : true;
                                u.not_applicable = reader["not_applicable"] != DBNull.Value && (bool)reader["not_applicable"];

                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetApplicableDropdown(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Period Flag for form 5 Dropdown
        public List<EmployeeDetails> GetPeriodFlagDropdownfor5()
        {
            List<EmployeeDetails> emp = new List<EmployeeDetails>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_periodflagdropdownfor5", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //   cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                EmployeeDetails u = new EmployeeDetails();
                                u.period_flag = reader["period_flag"] is DBNull ? string.Empty : reader["period_flag"].ToString();
                                u.elg_period = reader["elg_period"] is DBNull ? string.Empty : reader["elg_period"].ToString();

                                //u.period_flag = reader["period_flag"] is DBNull ? string.Empty : reader["period_flag"].ToString();
                                //u.period_flag = reader["not_applicable"] != DBNull.Value && (bool)reader["not_applicable"];
                                emp.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetPeriodFlagDropdownfor5(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return emp;
        }
        #endregion

        #region Form 5 Report

        public List<RelationDetails> GetFormFiveReport(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<RelationDetails> lstRelativeDetails = new List<RelationDetails>();

            int search_not_applicable;

            if (is_search_not_applicable == null)
            {
                search_not_applicable = -1;
            }
            else if (Convert.ToBoolean(is_search_not_applicable))
            {
                search_not_applicable = 1;
            }
            else
            {
                search_not_applicable = 0;
            }

            // SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    // parameters.Add("@employeeNameSearch", employeeNameSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@search_not_applicable", search_not_applicable);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@departmentSearch", departmentSearch);
                    parameters.Add("@designationSearch", designationSearch);

                    lstRelativeDetails = con.Query<RelationDetails>("SELECT * FROM get_form5_report_details(@employeeCodeSearch,@from_date, @to_date, @search_not_applicable, @search_period_flag, @search_band, @departmentSearch, @designationSearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstRelativeDetails;
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion

        #region Form 5 Report New

        public List<RelationDetails> GetFormFiveReport_new(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, int is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<RelationDetails> lstRelativeDetails = new List<RelationDetails>();

            int search_not_applicable = is_search_not_applicable;

            //if (is_search_not_applicable == null)
            //{
            //    search_not_applicable = -1;
            //}
            //else if (Convert.ToBoolean(is_search_not_applicable))
            //{
            //    search_not_applicable = 1;
            //}
            //else
            //{
            //    search_not_applicable = 0;
            //}

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    // parameters.Add("@employeeNameSearch", employeeNameSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@search_not_applicable", search_not_applicable);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@departmentSearch", departmentSearch);
                    parameters.Add("@designationSearch", designationSearch);

                    lstRelativeDetails = con.Query<RelationDetails>("SELECT * FROM get_form5_report_details_test(@employeeCodeSearch,@from_date, @to_date, @search_not_applicable, @search_period_flag, @search_band, @departmentSearch, @designationSearch)", parameters, commandTimeout: 5454).ToList();
                    //lstRelativeDetails = con.Query<RelationDetails>("SELECT * FROM get_form5_report_details(@employeeCodeSearch,@from_date, @to_date, @search_not_applicable, @search_period_flag, @search_band, @departmentSearch, @designationSearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstRelativeDetails;
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion



        #region Employee Name for Form2A Dropdown
        public List<Form2AModel> GetEmpNamefor2ADropdown()
        {
            List<Form2AModel> res = new List<Form2AModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_employee_name_for2a", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                Form2AModel u = new Form2AModel();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                u.employeecode = reader["employeecode"] is DBNull ? string.Empty : reader["employeecode"].ToString();
                                u.employeename = reader["employeename"] is DBNull ? string.Empty : reader["employeename"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetEmpNamefor2ADropdown(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Applicable Dropdown
        public List<Form2AModel> GetApplicableDropdownfor2A()
        {
            List<Form2AModel> res = new List<Form2AModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_applicabledropdownfor2a", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //   cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                Form2AModel u = new Form2AModel();
                                u.not_applicable = reader["not_applicable"] != DBNull.Value && (bool)reader["not_applicable"];
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetApplicableDropdownfor2A(): " + ex.Message);

                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Period Flag Dropdown
        public List<Form2AModel> GetPeriodFlagDropdownfor2A()
        {
            List<Form2AModel> res = new List<Form2AModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_periodflagdropdownfor2a", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //   cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                Form2AModel u = new Form2AModel();
                                u.period_flag = reader["period_flag"] is DBNull ? string.Empty : reader["period_flag"].ToString();
                                u.elg_period = reader["elg_period"] is DBNull ? string.Empty : reader["elg_period"].ToString();

                                //u.period_flag = reader["period_flag"] is DBNull ? string.Empty : reader["period_flag"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetPeriodFlagDropdownfor2A(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Form 2A Report

        public List<PropertyDetails> GetFormTwoReport(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<PropertyDetails> lstpropertyDetails = new List<PropertyDetails>();
            int search_not_applicable;

            if (is_search_not_applicable == null)
            {
                search_not_applicable = -1;
            }
            else if (Convert.ToBoolean(is_search_not_applicable))
            {
                search_not_applicable = 1;
            }
            else
            {
                search_not_applicable = 0;
            }
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@search_not_applicable", search_not_applicable);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<PropertyDetails>("SELECT * FROM get_form2A_report_details(@employeeCodeSearch,@from_date,@to_date,@search_not_applicable,@search_period_flag,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion 
        
        #region Form 2A Report New

        public List<PropertyDetails> GetFormTwoReport_new(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, int is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<PropertyDetails> lstpropertyDetails = new List<PropertyDetails>();
            int search_not_applicable = is_search_not_applicable;

            //if (is_search_not_applicable == null)
            //{
            //    search_not_applicable = -1;
            //}
            //else if (Convert.ToBoolean(is_search_not_applicable))
            //{
            //    search_not_applicable = 1;
            //}
            //else
            //{
            //    search_not_applicable = 0;
            //}

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@search_not_applicable", search_not_applicable);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<PropertyDetails>("SELECT * FROM get_form2A_report_details_test(@employeeCodeSearch,@from_date,@to_date,@search_not_applicable,@search_period_flag,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion

        #region NonDisclosureForm Report

        public List<NonDisclosureFormModelRpt> GetNonDisclosureFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();
            //int search_not_applicable;

            //if (is_search_not_applicable == null)
            //{
            //    search_not_applicable = -1;
            //}
            //else if (Convert.ToBoolean(is_search_not_applicable))
            //{
            //    search_not_applicable = 1;
            //}
            //else
            //{
            //    search_not_applicable = 0;
            //}
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    // parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_non_disclosure_formRpt(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion


        #region Employee Name for NonDisclosure Form Dropdown
        public List<Form2AModel> GetEmpNameforNonDisclosureForm()
        {
            List<Form2AModel> res = new List<Form2AModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_employee_name_non_disclosureForm", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                Form2AModel u = new Form2AModel();
                                u.employeecode = reader["employee_code"] is DBNull ? string.Empty : reader["employee_code"].ToString();
                                u.employeename = reader["employeename"] is DBNull ? string.Empty : reader["employeename"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetEmpNameforNonDisclosureForm(): " + ex.Message);

                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Form Type Dropdown
        public List<FormTypeModel> GetFormTypeDropdown()
        {
            List<FormTypeModel> res = new List<FormTypeModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_form_type", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                FormTypeModel u = new FormTypeModel();
                                u.form_code = reader["formcode"] != DBNull.Value ? (string)reader["formcode"] : "";
                                u.form_name = reader["formname"] != DBNull.Value ? (string)reader["formname"] : "";

                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetFormTypeDropdown(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion


        #region Employee Name Form Dropdown by formcode
        public List<Form2AModel> GetSubmittedFormEmpNameByFormcode(string formcode)
        {
            List<Form2AModel> res = new List<Form2AModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_submitted_form_employee_name_by_formcode", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_form_code", formcode);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                Form2AModel u = new Form2AModel();
                                u.employeecode = reader["employee_code"] is DBNull ? string.Empty : reader["employee_code"].ToString();
                                u.employeename = reader["employeename"] is DBNull ? string.Empty : reader["employeename"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetSubmittedFormEmpNameByFormcode(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }
        #endregion

        #region Period Flag DropdownBy formcode
        public List<EmployeeDetails> GetElgPerionByFormCode(string formcode)
        {
            List<EmployeeDetails> emp = new List<EmployeeDetails>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_period_flag_by_formcode", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_form_code", formcode);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                EmployeeDetails u = new EmployeeDetails();
                                u.period_flag = reader["period_flag"] is DBNull ? string.Empty : reader["period_flag"].ToString();
                                u.elg_period = reader["elg_period"] is DBNull ? string.Empty : reader["elg_period"].ToString();

                                emp.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetElgPerionByFormCode(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return emp;
        }
        #endregion

        #region Get Status by formcode
        public List<StatusDropdown> GetStatusByFormCode(string formcode)
        {
            List<StatusDropdown> emp = new List<StatusDropdown>();
            using (NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("fn_get_status_by_formcode", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_form_code", formcode);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                StatusDropdown u = new StatusDropdown();
                                u.id = reader["id"] == DBNull.Value ? 0 : (int)reader["id"];
                                u.status = reader["status"] is DBNull ? string.Empty : reader["status"].ToString();

                                emp.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("Error in GetStatusByFormCode(): " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return emp;
        }
        #endregion

        #region Annual Declaration under Anti-Fraud Policy Form Report
        public List<NonDisclosureFormModelRpt> GetAntiFrdDecFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_anti_frd_dec_formrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Affirmation of Compliance to the AML & CFT Rules/Guidelines
        public List<NonDisclosureFormModelRpt> GetAffConCftFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_aff_con_aml_cft_formrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Annual Declaration under Conflicts of Interest
        public List<NonDisclosureFormModelRpt> GetAnnDecConFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_conf_of_interest_formrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Anti-Bribery Declaration Employee
        public List<NonDisclosureFormModelRpt> GetAntiBriberyDecFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_anti_bribery_dec_formrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Code Of Ethics From Report
        public List<NonDisclosureFormModelRpt> GetCodeOfEthicsFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_code_of_ethics_formrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        // HOD From 
        #region Conflict Of Interest Form Hod
        public List<NonDisclosureFormModelRpt> GetConOfIntHODFFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_con_of_int_hod_frmrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Anti-Bribery Declaration – HOD
        public List<NonDisclosureFormModelRpt> GetAntiBriberyDecHODFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_anti_bribery_dec_hod_frmrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion

        #region Anti-Fraud Declaration HOD
        public List<NonDisclosureFormModelRpt> GetAntiFrdDecHODFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_is_submitted", is_submitted);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_anti_frd_dec_hod_frmrpt_test(@employeeCodeSearch,@from_date,@to_date,@p_is_submitted,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion


        #region Affirmation Compliance Obligation Report
        public List<AffirComplianceOblAggrList> GetAffirComplianceOblRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date,string search_period_flag, string search_band, string departmentSearch, string designationSearch, int p_status = 0)
        {
            List<AffirComplianceOblAggrList> lstpropertyDetails = new List<AffirComplianceOblAggrList>();
            
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_status", p_status);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<AffirComplianceOblAggrList>("SELECT * FROM get_employee_affir_compliance_obl_report(@employeeCodeSearch,@from_date,@to_date,@p_status,@search_period_flag,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion 
        
        
        #region Quarterly Declaration gift form Report
        public List<QuarterlyDeclGiftDataList> GetQtrlyDecGiftRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date,string search_period_flag, string search_band, string departmentSearch, string designationSearch, int p_status = 0)
        {
            List<QuarterlyDeclGiftDataList> lstpropertyDetails = new List<QuarterlyDeclGiftDataList>();
            
            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@employeeCodeSearch", employeeCodeSearch);
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@p_status", p_status);
                    parameters.Add("@search_period_flag", search_period_flag);
                    parameters.Add("@search_band", search_band);
                    parameters.Add("@designationsearch", designationSearch);
                    parameters.Add("@departmentsearch", departmentSearch);

                    lstpropertyDetails = con.Query<QuarterlyDeclGiftDataList>("SELECT * FROM edf_fn_get_employee_qtrly_decl_gift_report(@employeeCodeSearch,@from_date,@to_date,@p_status,@search_period_flag,@search_band,@designationsearch,@departmentsearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return lstpropertyDetails;
        }
        #endregion
    }
}