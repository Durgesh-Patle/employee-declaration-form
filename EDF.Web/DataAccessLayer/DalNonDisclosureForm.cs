using Dapper;
using EDF.Web.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class DalNonDisclosureForm
    {
        public ResponseModel AddNonDisclosureForm(bool checkedStatus, string as_onDate)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                if (checkedStatus)
                {

                    con.Open();
                    transaction = con.BeginTransaction();
                    using (var cmd1 = new NpgsqlCommand("fn_edf_add_non_disclosure_form", con, transaction))
                    {

                        cmd1.CommandType = CommandType.StoredProcedure;

                        cmd1.Parameters.AddWithValue("p_employeecode", UserManager.User.employeecode);
                        cmd1.Parameters.AddWithValue("p_status", checkedStatus);
                        cmd1.Parameters.AddWithValue("p_as_on_date", DateTime.Now.ToString("dd-MM-yyyy"));
                        cmd1.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);

                        cmd1.ExecuteNonQuery();

                        transaction.Commit();
                        objResponse.Status = true;
                        objResponse.Message = "Form Submitted successfully.";

                    }
                }

            }
            catch (Exception ex)
            {
                objResponse.Status = false;
                objResponse.Message = "Something went wrong..";

                if (transaction != null)
                    transaction.Rollback();
                ExceptionLogging.LogException(ex);
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
                con.Close();
            }

            return objResponse;
        }


        public List<NonDisclosureFormModel> GetNonDisFormElgPrd(string employeeid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<NonDisclosureFormModel> employeeDetails = new List<NonDisclosureFormModel>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_employee_code", employeeid);

                employeeDetails = con.Query<NonDisclosureFormModel>("select * from fn_edf_check_eligibility_non_disclosure_form(:p_employee_code)", parameters).ToList();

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

        #region NonDisclosureForm GridData

        public List<NonDisclosureFormModelRpt> GetNonDisclosureGridDataByEmpCode(string employeeCode)
        {
            List<NonDisclosureFormModelRpt> lstpropertyDetails = new List<NonDisclosureFormModelRpt>();

            using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                try
                {

                    con.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@emp_code", employeeCode);


                    lstpropertyDetails = con.Query<NonDisclosureFormModelRpt>("SELECT * FROM get_non_disclosure_form_grid_data(@emp_code)", parameters).ToList();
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
            // return LoginData/*.OrderByDescending(x => x.ID).ToList()*/;
        }
        #endregion


    }
}