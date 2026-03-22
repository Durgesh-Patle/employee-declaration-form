using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Dapper;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using Npgsql;

namespace EDF.Web.DataAccessLayer
{
    public class DalAntiFroudDecl_HOD
    {

        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
        #region  Save HOD ANtiFrouddec A
        public ResponseModel AddFormtwoData(bool checkedStatus, DateTime action_date_1)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                int insertedId = 0;
                con.Open();
                transaction = con.BeginTransaction();

                using (var cmd = new NpgsqlCommand("fn_save_hod_antifroud_decl_details", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_employeecode", UserManager.User.employeecode);
                    cmd.Parameters.AddWithValue("p_action_date", action_date_1);
                    insertedId = (int)cmd.ExecuteScalar();
                }
                if (insertedId > 0)
                {

                    transaction.Commit();
                    objResponse.Status = true;
                    objResponse.Message = "Data added successfully.";
                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                objResponse.Status = false;
                objResponse.Message = ex.Message;
            }
            finally
            {
                con.Close();
            }

            return objResponse;
        }
        #endregion

        #region HOD ANtibriberydec Details
        public List<AntiBriberyDecModel> GetAntiFroudDec(string employee_code)
        {
            ResponseModel res = new ResponseModel();
            List<AntiBriberyDecModel> result = new List<AntiBriberyDecModel>();

            {
                try
                {
                    con.Open();
                    var cmd = new NpgsqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("p_employee_code", employee_code);
                    result = con.Query<AntiBriberyDecModel>("select * from fn_get_antifroud_decl_hod_details(:p_employee_code)", parameters).ToList();

                }
                catch (Exception ex)
                {
                    res.Status = false;
                    res.Message = "Error!!!";
                    ExceptionLogging.LogException(ex);
                }
                finally
                {
                    con.Close();
                }
            }

            return result;
        }

        #endregion


        #region Check HOD eligibility ANtiFrouddec A
        public List<EmployeeDetails> GetHodElgPrdAntiFroudDecl(string employeeid)
        {

            List<EmployeeDetails> employeeDetails = new List<EmployeeDetails>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("employee_id", employeeid);

                employeeDetails = con.Query<EmployeeDetails>("select * from hod_anti_froud_decl_hod_details_eligibility(:employee_id)", parameters).ToList();

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }
            finally
            {
                con.Close();
            }
            return employeeDetails;
        }
        #endregion
    }
}