using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Npgsql;
using EDF.Web.Models;
using EDF.Web.Models.Form;

namespace EDF.Web.DataAccessLayer
{
    public class DalAnnDeclDealWithConfOfIntrst

    {
        private readonly string _connectionString = CommonHelper.GetConnectionString;

        // Check Elligibality
        public List<EmployeeEligibility> GetEmployeeElgAnnDeclForm(string employeeid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<EmployeeEligibility> employeeDetails = new List<EmployeeEligibility>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_employee_code", employeeid);

                employeeDetails = con.Query<EmployeeEligibility>("select * from mdcl_fn_check_ann_decl_confl_of_intrst_eligibility(:p_employee_code)", parameters).ToList();

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException("Error in GetEmployeeElgPrdQtrlyGiftForm(): ", ex);
            }
            finally
            {
                con.Close();
            }
            return employeeDetails;
        }



        // Add Data to the database
        public ResponseModel AddAnnDeclConfOfIntrstForm(bool checkedStatus, DateTime action_date_1)
        {
            ResponseModel response = new ResponseModel();

            if (!checkedStatus)
            {
                response.Status = false;
                response.Message = "No action required.";
                return response;
            }

            using (var con = new NpgsqlConnection(_connectionString))
            {
                con.Open();
                using (var transaction = con.BeginTransaction())
                {
                    try
                    {
                        string query = "SELECT fn_save_employee_ann_decl_confl_of_intrst_details(@p_employeecode, @p_as_on_date, @p_status)";

                        var parameters = new
                        {
                            p_employeecode = UserManager.User.employeecode,
                            p_as_on_date = action_date_1,
                            p_status = checkedStatus
                        };

                        con.Execute(query, parameters, transaction);
                        transaction.Commit();

                        response.Status = true;
                        response.Message = "Form Submitted successfully.";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        response.Status = false;
                        response.Message = "An error occurred while submitting the form.";
                        ExceptionLogging.LogException(ex);
                    }
                }
            }
            return response;
        }

        // Retrieve Data from Database
        public List<AntiBriberyDecModel> GetAnnDeclDealWithConflOfIntrst(string employeeCode)
        {
            List<AntiBriberyDecModel> lstpropertyDetails = new List<AntiBriberyDecModel>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@p_employee_code", employeeCode);


                    lstpropertyDetails = con.Query<AntiBriberyDecModel>(
                        "SELECT * FROM public.fn_get_employee_ann_decl_confl_of_intrst_details(@p_employee_code)",
                        parameters
                    ).ToList();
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


    }
}
