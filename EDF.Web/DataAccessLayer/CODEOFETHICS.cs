using Dapper;
using EDF.Web.Models.Form;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class CODEOFETHICS
    {
        NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
        #region  Save CODEOFETHICS A
        public ResponseModel AddCODEOFETHICS(AntiBriberyDecModel objModel)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                int insertedId = 0;
                con.Open();
                transaction = con.BeginTransaction();

                using (var cmd = new NpgsqlCommand("fn_save_code_of_ethics_details", con, transaction))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(objModel.employeecode) ? "" : objModel.employeecode);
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

        #region CODEOFETHICS  Details
        public List<AntiBriberyDecModel> GetCODEOFETHICS(string employee_code)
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
                    result = con.Query<AntiBriberyDecModel>("select * from fn_get_code_of_ethics_details(:p_employee_code)", parameters).ToList();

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


        #region Code Of Ethics
        public List<EmployeeDetails> GetEmployeeElgPrdCODEOFETHICS(string employeeid)
        {

            List<EmployeeDetails> employeeDetails = new List<EmployeeDetails>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("employee_id", employeeid);

                employeeDetails = con.Query<EmployeeDetails>("select * from code_of_ethicsdetails_eligibility(:employee_id)", parameters).ToList();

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