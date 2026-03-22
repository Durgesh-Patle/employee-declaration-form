using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.Nomination;
using ENF_NEW.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EDF.Web.DataAccessLayer
{
    public class DALNominationReport
    {
        static string conString = CommonHelper.GetConnectionStringENF;

        ResponseModelENF res = new ResponseModelENF();

        public List<NominationReportModel> GetEmpNameDropdown()
        {
            List<NominationReportModel> res = new List<NominationReportModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("enf_fn_get_employee_name", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                NominationReportModel u = new NominationReportModel();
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
                    CommonHelper.write_log("The error getting in GetEmpNameDropdown():" + ex);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }

        public List<NominationReportModel> GetNominationCategoryDropdown()
        {
            List<NominationReportModel> res = new List<NominationReportModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("enf_fn_get_nomination_category", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                NominationReportModel u = new NominationReportModel();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                u.nomination_category_code = reader["nomination_category_code"] is DBNull ? string.Empty : reader["nomination_category_code"].ToString();
                                u.nomination_category_name = reader["nomination_category_name"] is DBNull ? string.Empty : reader["nomination_category_name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("The error getting in GetNominationCategoryDropdown():" + ex);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }

        public List<NominationReportModel> GetNominationReport(string from_date, string to_date, string employeeCodeSearch, string nominationTypeSearch, string familyMemberType, string relationshipCodeSearch)
        {
            List<NominationReportModel> nominationReports = new List<NominationReportModel>();

            using (var con = new NpgsqlConnection(conString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@p_from_date", from_date);
                    parameters.Add("@p_to_date", to_date);                   
                    parameters.Add("@p_employeecode", employeeCodeSearch);
                    parameters.Add("@p_nomination_category_code", nominationTypeSearch);
                    parameters.Add("@p_familyMemberType", familyMemberType);
                    parameters.Add("@p_relationship_code", relationshipCodeSearch);

                  
                    nominationReports = con.Query<NominationReportModel>("SELECT * FROM enf_fn_get_nomination_report(@p_from_date, @p_to_date, @p_employeecode, @p_nomination_category_code, @p_familyMemberType, @p_relationship_code)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Errorr!!!";
                    CommonHelper.write_log($"Error retrieving Nomination Report : {ex.Message}");
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return nominationReports;

        }

        public List<NominationReportModel> GetAuditReport(string employeeCodeSearch, string from_date, string to_date, string nominationTypeSearch, string relationshipCodeSearch)
        {
            List<NominationReportModel> nominationauditReports = new List<NominationReportModel>();

            using (var con = new NpgsqlConnection(conString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@p_from_date", from_date);
                    parameters.Add("@p_to_date", to_date);
                    parameters.Add("@p_employeecode", employeeCodeSearch);
                    parameters.Add("@p_nomination_category_code", nominationTypeSearch);
                    parameters.Add("@p_relationship_code", relationshipCodeSearch);


                    nominationauditReports = con.Query<NominationReportModel>("SELECT * FROM enf_fn_get_audit_report(@p_from_date, @p_to_date, @p_employeecode, @p_nomination_category_code, @p_relationship_code)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Errorr!!!";
                    CommonHelper.write_log($"Error retrieving Nomination Audit Report : {ex.Message}");
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return nominationauditReports;

        }


        public List<NominationReportModel> GetRelationshipCodeDropdown()
        {
            List<NominationReportModel> res = new List<NominationReportModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("enf_fn_get_relationship_code", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                NominationReportModel u = new NominationReportModel();
                                //  u.dropdown_key = reader["dropdown_key"] is DBNull ? 0 : Convert.ToInt32(reader["dropdown_key"]);
                                u.relationship_code = reader["relationship_code"] is DBNull ? string.Empty : reader["relationship_code"].ToString();
                                u.relationship_name = reader["relationship_name"] is DBNull ? string.Empty : reader["relationship_name"].ToString();
                                res.Add(u);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("The error getting in GetRelationshipCodeDropdown():" + ex);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }

        public List<NominationReportModel> GetEmpNameDropdownForFamily()
        {
            List<NominationReportModel> res = new List<NominationReportModel>();
            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();

                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("enf_fn_get_employee_name_for_family", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@p_attribute_type", parent_key);
                        NpgsqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                NominationReportModel u = new NominationReportModel();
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
                    CommonHelper.write_log("The error getting in GetEmpNameDropdownForFamily():" + ex);
                }
                finally
                {
                    con.Close();
                }
            }
            return res;
        }

        public List<NominationReportModel> GetFamilyReport(string employeeCodeSearch, string from_date, string to_date, string relationshipCodeSearch)
        {
            List<NominationReportModel> nominationauditReports = new List<NominationReportModel>();

            using (var con = new NpgsqlConnection(conString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@from_date", from_date);
                    parameters.Add("@to_date", to_date);
                    parameters.Add("@employeecode", employeeCodeSearch);
                    parameters.Add("@p_relationship_code", relationshipCodeSearch);
                    //parameters.Add("@p_familyMemberType", familyMemberType);


                    nominationauditReports = con.Query<NominationReportModel>("SELECT * FROM enf_fn_get_family_report(@from_date, @to_date, @employeecode, @p_relationship_code)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Errorr!!!";
                    CommonHelper.write_log($"Error retrieving Nomination Family Report : {ex.Message}");
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return nominationauditReports;

        }


        public List<NominationReportModel> GetFamilyAuditReport(string employeeCodeSearch, string from_date, string to_date, string relationshipCodeSearch)
        {
            List<NominationReportModel> nominationauditReports = new List<NominationReportModel>();

            using (var con = new NpgsqlConnection(conString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@p_from_date", from_date);
                    parameters.Add("@p_to_date", to_date);
                    parameters.Add("@employeecodesearch", employeeCodeSearch);
                    parameters.Add("@relationshipcodesearch", relationshipCodeSearch);
                    //parameters.Add("@p_familyMemberType", familyMemberType);


                    nominationauditReports = con.Query<NominationReportModel>("SELECT * FROM enf_fn_get_family_audit_report(@p_from_date, @p_to_date, @employeecodesearch, @relationshipcodesearch)", parameters).ToList();
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Errorr!!!";
                    CommonHelper.write_log($"Error retrieving Nomination Family Audit Report : {ex.Message}");
                    // throw ex;
                }
                finally
                {
                    con.Close();
                    con.Dispose();
                }
            return nominationauditReports;

        }




    }
}