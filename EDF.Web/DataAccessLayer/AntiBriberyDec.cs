using Dapper;
using EDF.Web.Models.Form;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class AntiBriberyDec
    {
        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
        #region  Save ANtibriberydec A
        public ResponseModel AddFormtwoData(AntiBriberyDecModel objModel)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                int insertedId = 0;
                con.Open();
                transaction = con.BeginTransaction();

                using (var cmd = new NpgsqlCommand("fn_save_employee_antibribery_decl_details", con, transaction))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(objModel.employeecode) ? "" : objModel.employeecode);
                    //cmd.Parameters.AddWithValue("p_not_applicable", objModel.not_applicable);
                    //cmd.Parameters.AddWithValue("p_action_date", objModel.action_date);
                    //cmd.Parameters.AddWithValue("p_action_date", objModel.action_date ?? DBNull.Value);
                    //cmd.Parameters.Add("p_action_date", NpgsqlDbType.Timestamp).Value = objModel.action_date;
                    cmd.Parameters.AddWithValue("p_action_date", objModel.action_date ?? (object)DBNull.Value);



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

        #region ANtibriberydec Details
        public List<AntiBriberyDecModel> GetAntiBriberyDec(string employee_code)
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
                    result = con.Query<AntiBriberyDecModel>("select * from fn_get_antibribery_decl_employee_details(:p_employee_code)", parameters).ToList();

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


        #region Check eligibility ANtibriberydec A
        public List<EmployeeDetails> GetEmployeeElgPrdAntiBribery(string employeeid)
        {

            List<EmployeeDetails> employeeDetails = new List<EmployeeDetails>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("employee_id", employeeid);

                employeeDetails = con.Query<EmployeeDetails>("select * from mdcl_fn_check_anti_bribery_decl_details_eligibility(:employee_id)", parameters).ToList();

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