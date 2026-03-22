using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using Npgsql;

namespace EDF.Web.DataAccessLayer
{
    public class DALFromAffirmationCompliance
    {
        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);

        //Add Data
        public ResponseModel AddAffirmationComplianceForm(bool checkedStatus, DateTime? actionDate1)
        {
            ResponseModel objResponse = new ResponseModel();

            try
            {
                if (checkedStatus)
                {
                    using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                    {
                        con.Open();
                        using (var transaction = con.BeginTransaction())
                        {
                            try
                            {
                                using (var cmd1 = new NpgsqlCommand("fn_save_aml_cft_compliance_details", con, transaction))
                                {
                                    cmd1.CommandType = CommandType.StoredProcedure;

                                    cmd1.Parameters.AddWithValue("@p_employeecode", UserManager.User.employeecode);
                                    cmd1.Parameters.AddWithValue("@p_status", checkedStatus);
                                    cmd1.Parameters.AddWithValue("@p_as_on_date", actionDate1);

                                    //cmd1.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);

                                    cmd1.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                objResponse.Status = true;
                                objResponse.Message = "Form Submitted successfully.";
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                objResponse.Status = false;
                                objResponse.Message = "Something went wrong..";
                                ExceptionLogging.LogException(ex);
                            }
                        }
                    }
                }
                else
                {
                    objResponse.Status = false;
                    objResponse.Message = "Form submission not allowed without acceptance.";
                }
            }
            catch (Exception ex)
            {
                objResponse.Status = false;
                objResponse.Message = "An unexpected error occurred.";
                ExceptionLogging.LogException(ex);
            }

            return objResponse;
        }

        // Get Data
        public List<AntiBriberyDecModel> GetAffirmationGridDataByEmpCode(string employeeCode)
        {
            List<AntiBriberyDecModel> lstpropertyDetails = new List<AntiBriberyDecModel>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {
                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@emp_code", employeeCode);

                    lstpropertyDetails = con.Query<AntiBriberyDecModel>("SELECT * FROM fn_get_employee_aml_cft_compliance_details(@emp_code)", parameters).ToList();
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

        public List<EmployeeEligibility> GetEmployeeElgPrdAffirCompliance(string employeeid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<EmployeeEligibility> employeeDetails = new List<EmployeeEligibility>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@p_employee_code", employeeid);

                employeeDetails = con.Query<EmployeeEligibility>("select * from mdcl_fn_check_aml_cft_compliance_eligibility(:p_employee_code)", parameters).ToList();

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException("Error in GetEmployeeElgPrdAffirComplianceOblig(): ", ex);
            }
            finally
            {
                con.Close();
            }
            return employeeDetails;
        }

    }
}