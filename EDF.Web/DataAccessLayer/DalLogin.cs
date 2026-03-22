using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Dapper;
using EDF.Web.Models;
using Npgsql;

namespace EDF.Web.DataAccessLayer
{
    public class DalLogin
    {
        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);

        public LoginModelDetails GetLoginEmpDetails(string employeeCode)
        {

            LoginModelDetails employeeDetails = new LoginModelDetails();
            try
            {

                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("employee_code", employeeCode);

                employeeDetails = con.QuerySingle<LoginModelDetails>("select * from fn_get_login_employee_details(:employee_code)", parameters);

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
            return employeeDetails;
        }

        public bool cheackHodStatus(string employeeCode)
        {
            bool is_hod = false;
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("empcode_param", employeeCode);

                is_hod = con.QuerySingleOrDefault<bool>("select * from fun_check_hod(:empcode_param)", parameters);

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
            return is_hod;
        }

        // Cheack Employee FnF Initiated
        public bool CheckIsFNFInitiated(string employeeCode)
        {
            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    string query = @"
                                    select count(1)
                                    from uti_employee_details
                                    where employeecode = @empcode
                                    and employeestatus = 'FnF Initiated';
                                ";

                    int count = con.ExecuteScalar<int>(query, new
                    {
                        empcode = employeeCode
                    });

                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                return false;
            }
        }


        //NISM avail 
        public bool CheckNISMEligibility(string employeecode, string department)
        {
            bool showNISM = false;

            using (NpgsqlConnection conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                conn.Open();

                using (var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT public.fn_check_nism_eligibility(@empCode, @dept)", conn))
                {
                    cmd.Parameters.AddWithValue("@empCode", employeecode);
                    cmd.Parameters.AddWithValue("@dept", department);

                    showNISM = Convert.ToBoolean(cmd.ExecuteScalar());
                }
            }

            return showNISM;
        }

        //Quaterly lbr Avail

        public string GetActiveQuaterlyLbrRoleType(string employeecode)
        {
            string roleType = string.Empty;

            using (NpgsqlConnection conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand("SELECT public.fn_check_quarterly_labour_form_eligibility(@p_employeecode)", conn))
                {
                    cmd.Parameters.AddWithValue("@p_employeecode", employeecode);
                    var result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                        roleType = result.ToString();
                }
            }

            return roleType;
        }


    }
}