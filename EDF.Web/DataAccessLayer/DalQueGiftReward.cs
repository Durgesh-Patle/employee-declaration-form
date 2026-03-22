using Dapper;
using EDF.Web.Models;
using Microsoft.Ajax.Utilities;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    public class DalQueGiftReward
    {
        #region  Save Quarterly Declaration Gift/Rewd Form
        public ResponseModel AddQtrlyGiftForm(QueGiftRewardModel objModel)
        {
            ResponseModel objResponse = new ResponseModel();
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            NpgsqlTransaction transaction = null;

            try
            {
                int insertedId = 0;
                con.Open();
                transaction = con.BeginTransaction();

                using (var cmd = new NpgsqlCommand("fn_save_employee_qtrly_decl_gift_form_details", con, transaction))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(objModel.Employeecode) ? "" : objModel.Employeecode);
                    cmd.Parameters.AddWithValue("p_slcted_option", objModel.SlctedOption);
                    cmd.Parameters.AddWithValue("p_action_date", objModel.ActionDate);
                    insertedId = (int)cmd.ExecuteScalar();
                }
                if (objModel.SlctedOption == "Option2")
                {
                    using (var cmd2 = new NpgsqlCommand("edf_fn_save_employee_gift_form_details", con, transaction))
                    {

                        cmd2.CommandType = CommandType.StoredProcedure;


                        foreach (var Item in objModel.giftDetails)
                        {
                            cmd2.Parameters.Clear();
                            cmd2.Parameters.AddWithValue("p_parent_id", insertedId);
                            cmd2.Parameters.AddWithValue("p_employeecode", string.IsNullOrWhiteSpace(objModel.Employeecode) ? "" : objModel.Employeecode);
                            cmd2.Parameters.AddWithValue("p_arn_no", string.IsNullOrWhiteSpace(Item.ArnNumber) ? "" : Item.ArnNumber);
                            cmd2.Parameters.AddWithValue("p_distributor_mfd_name", string.IsNullOrWhiteSpace(Item.NameOfDistributor) ? "" : Item.NameOfDistributor);
                            cmd2.Parameters.AddWithValue("p_gift_rewd_description", string.IsNullOrWhiteSpace(Item.GiftDesc) ? "" : Item.GiftDesc);
                            cmd2.Parameters.AddWithValue("p_gift_rewd_amount", Item.GiftAmount);
                            cmd2.Parameters.AddWithValue("p_occasion", string.IsNullOrWhiteSpace(Item.Occasion) ? "" : Item.Occasion);
                            cmd2.Parameters.AddWithValue("p_created_by", UserManager.User.employeecode);
                            cmd2.Parameters.AddWithValue("p_seqno", Item.SeqNo);

                            var resultIdParameter = new NpgsqlParameter("p_rows_affected", NpgsqlDbType.Integer);
                            resultIdParameter.Direction = ParameterDirection.Output;
                            cmd2.Parameters.Add(resultIdParameter);

                            cmd2.ExecuteNonQuery();
                            int rowsAffected = Convert.ToInt32(resultIdParameter.Value);

                            if (rowsAffected > 0)
                            {
                                objResponse.Status = true;
                                objResponse.Message = "Gift form details Added successfully.";
                            }
                            else
                            {
                                objResponse.Status = false;
                                objResponse.Message = "Failed to  add Gift form.";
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


        #region Check eligibility Querterly Gift Form
        public List<EmployeeEligibility> GetEmployeeElgPrdQtrlyGiftForm(string employeeid)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            List<EmployeeEligibility> employeeDetails = new List<EmployeeEligibility>();
            try
            {
                con.Open();
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("p_employee_code", employeeid);

                employeeDetails = con.Query<EmployeeEligibility>("select * from edf_fn_check_qtrly_gift_form_eligibility(:p_employee_code)", parameters).ToList();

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


        #endregion


        public List<QuarterlyDeclGiftDataList> GetEmpQtrlyGiftFormDetails(string employee_code)
        {
            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            ResponseModel res = new ResponseModel();
            List<QuarterlyDeclGiftDataList> result = new List<QuarterlyDeclGiftDataList>();

            {
                try
                {
                    con.Open();
                    var cmd = new NpgsqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("p_employeecode", employee_code);
                    result = con.Query<QuarterlyDeclGiftDataList>("select * from edf_fn_get_quarterly_decl_gift_details(:p_employeecode)", parameters).ToList();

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