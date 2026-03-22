using Dapper;
using EDF.Web.Models;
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
    public class DalAffirComplianceObl
    {
        #region  Save Affirmation Compliance Obligation
        public ResponseModel AddAffrEmpCompObligationData(AffirEmpComplianceOblModel objModel)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                int insertedId = 0;
                con.Open();
                transaction = con.BeginTransaction();

                using (var cmd = new NpgsqlCommand("fn_save_employee_aff_compliance_obl_details", con, transaction))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(objModel.Employeecode) ? "" : objModel.Employeecode);
                    cmd.Parameters.AddWithValue("p_slcted_option", objModel.SlctedOption);
                    cmd.Parameters.AddWithValue("p_action_date", objModel.ActionDate);
                    insertedId = (int)cmd.ExecuteScalar();
                }
                if (objModel.SlctedOption == "Option2")
                {
                    using (var cmd2 = new NpgsqlCommand("edf_fn_save_employee_aggrement_details", con, transaction))
                    {

                        cmd2.CommandType = CommandType.StoredProcedure;


                        foreach (var agreementItem in objModel.AggrementDetails)
                        {
                            cmd2.Parameters.Clear();
                            cmd2.Parameters.AddWithValue("p_parent_id", insertedId);
                            cmd2.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(agreementItem.Employeecode) ? "" : objModel.Employeecode);
                            cmd2.Parameters.AddWithValue("p_srno_seq", agreementItem.SrNoSeq != 0 ? agreementItem.SrNoSeq : 0);
                            cmd2.Parameters.AddWithValue("p_person_name_benf_who_ent_aggrement", string.IsNullOrWhiteSpace(agreementItem.PersonNameBenfWhoEntAggrement) ? "" : agreementItem.PersonNameBenfWhoEntAggrement);
                            cmd2.Parameters.AddWithValue("p_inst_name_person_with_whom_agg_entered", string.IsNullOrWhiteSpace(agreementItem.InstNamePersonWithWhomAggEntered) ? "" : agreementItem.InstNamePersonWithWhomAggEntered);
                            cmd2.Parameters.AddWithValue("p_file_url", string.IsNullOrWhiteSpace(agreementItem.FileUrl) ? "" : agreementItem.FileUrl);
                            cmd2.Parameters.AddWithValue("p_file_name", string.IsNullOrWhiteSpace(agreementItem.FileName) ? "" : agreementItem.FileName);
                            cmd2.Parameters.AddWithValue("p_aggrement_details", string.IsNullOrWhiteSpace(agreementItem.AggrementDetail) ? "" : agreementItem.AggrementDetail);
                            cmd2.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);

                            var resultIdParameter = new NpgsqlParameter("p_rows_affected", NpgsqlDbType.Integer);
                            resultIdParameter.Direction = ParameterDirection.Output;
                            cmd2.Parameters.Add(resultIdParameter);

                            cmd2.ExecuteNonQuery();
                            int rowsAffected = Convert.ToInt32(resultIdParameter.Value);

                            if (rowsAffected > 0)
                            {
                                objResponse.Status = true;
                                objResponse.Message = "Employee aggrement details Added successfully.";
                            }
                            else
                            {
                                objResponse.Status = false;
                                objResponse.Message = "Failed to insert employee Property details.";
                                break;
                            }
                        }

                    }

                }

                transaction.Commit();
                objResponse.Status = true;
                objResponse.Message = "Data added successfully.";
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

        #region Check eligibility Affirmation for compliance of Obligations
        public List<EmployeeEligibility> GetEmployeeElgPrdAffirComplianceOblig(string employeeid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<EmployeeEligibility> employeeDetails = new List<EmployeeEligibility>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_employee_code", employeeid);

                employeeDetails = con.Query<EmployeeEligibility>("select * from edf_fn_check_affir_compliance_obl_eligibility(:p_employee_code)", parameters).ToList();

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


        #endregion


        public List<AffirComplianceOblAggrList> GetEmpComlianceAggrementDetails(string employee_code)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            ResponseModel res = new ResponseModel();
            List<AffirComplianceOblAggrList> result = new List<AffirComplianceOblAggrList>();

            {
                try
                {
                    con.Open();
                    var cmd = new NpgsqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("p_employeecode", employee_code);
                    result = con.Query<AffirComplianceOblAggrList>("select * from get_employee_compliance_aggrement_details(:p_employeecode)", parameters).ToList();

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
    }



}