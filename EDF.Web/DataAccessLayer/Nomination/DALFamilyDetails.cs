using DocumentFormat.OpenXml.Office2010.Excel;
using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using EDF.Web.Models.Nomination;
using ENF_NEW.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using static ENF.Models.EmpDetails;
using static ENF_NEW.Models.FamilyDetails;

namespace ENF_NEW.Data_Access_Layer.DAL
{
    public class DALFamilyDetails
    {
        // static string con = ConfigurationManager.ConnectionStrings["mycon"].ToString();
        //static string conString = ConfigurationManager.ConnectionStrings["myconn"].ToString();     
        //static string conString = CommonHelper.GetConnectionStringENF;
        static string conString = ConfigurationManager.ConnectionStrings["myconn"].ToString();


        ResponseModelENF res = new ResponseModelENF();

        public List<ReasonList> GetDeactiveReason()
        {
            List<ReasonList> reasonlst = new List<ReasonList>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select reason_id, reason_name from tbl_family_deactive_reason_master", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    ReasonList u = new ReasonList();
                                    u.reason_id = string.IsNullOrEmpty(reader["reason_id"].ToString()) ? 0 : Convert.ToInt32(reader["reason_id"]);
                                    u.reason_name = string.IsNullOrWhiteSpace(reader["reason_name"].ToString()) ? "" : reader["reason_name"].ToString();
                                    reasonlst.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting Deactive Reason type List is:" + ex);
                }
            }
            return reasonlst;
        }

        public EmpMaritalStatus GetEmployeeMaritalStatus(int employeeID)
        {
            EmpMaritalStatus status = null;

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    string query = "SELECT employeeid, maritalstatus FROM uti_employee_details WHERE employeeid = @employeeID";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@employeeID", employeeID);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                status = new EmpMaritalStatus
                                {
                                    employeeid = !reader.IsDBNull(reader.GetOrdinal("employeeid")) ? reader.GetInt32(reader.GetOrdinal("employeeid")) : 0,
                                    maritalstatus = !reader.IsDBNull(reader.GetOrdinal("maritalstatus")) ? reader.GetString(reader.GetOrdinal("maritalstatus")) : string.Empty
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the error here
                    CommonHelper.write_log("The error while getting Employee Marital Status is: " + ex.Message);
                }
            }

            return status;
        }

        public List<Relationtype> GetRelationtype()
        {
            List<Relationtype> relation = new List<Relationtype>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select relationship_code, relationship_name, gender from tbl_family_relationship_master where is_active ='Y' ", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    Relationtype u = new Relationtype();
                                    u.relationship_code = string.IsNullOrWhiteSpace(reader["relationship_code"].ToString()) ? "" : reader["relationship_code"].ToString();
                                    u.relationship_name = string.IsNullOrWhiteSpace(reader["relationship_name"].ToString()) ? "" : reader["relationship_name"].ToString();
                                    u.gender = string.IsNullOrWhiteSpace(reader["gender"].ToString()) ? "" : reader["gender"].ToString();
                                    //u.relationship_name = string.IsNullOrEmpty(reader["country_id"].ToString()) ? 0 : Convert.ToInt32(reader["country_id"]);
                                    relation.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting Relationship type List is:" + ex);
                }
            }
            return relation;
        }

        public List<BankList> GetBankList()
        {
            List<BankList> bank = new List<BankList>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select bank_id, bank_name from tbl_family_bank_master", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    BankList u = new BankList();
                                    u.bank_id = string.IsNullOrEmpty(reader["bank_id"].ToString()) ? 0 : Convert.ToInt32(reader["bank_id"]);
                                    u.bank_name = string.IsNullOrWhiteSpace(reader["bank_name"].ToString()) ? "" : reader["bank_name"].ToString();
                                    bank.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting Bank name List is:" + ex);
                }
            }
            return bank;
        }

        public List<CountryList> GetCountryList()
        {
            List<CountryList> country = new List<CountryList>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand("select cm_id, cm_name from tbl_countries_master", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    CountryList u = new CountryList();
                                    u.cm_id = string.IsNullOrEmpty(reader["cm_id"].ToString()) ? 0 : Convert.ToInt32(reader["cm_id"]);
                                    u.cm_name = string.IsNullOrWhiteSpace(reader["cm_name"].ToString()) ? "" : reader["cm_name"].ToString();
                                    //u.relationship_name = string.IsNullOrEmpty(reader["country_id"].ToString()) ? 0 : Convert.ToInt32(reader["country_id"]);
                                    country.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting Country List is:" + ex);
                }
            }
            return country;
        }

        public List<StateList> GetStateList(int? id)
        {
            List<StateList> states = new List<StateList>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    string query = "SELECT state_id, state_name FROM tbl_state_master WHERE country_id = @p_country_id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        // cmd.Parameters.AddWithValue("@p_contry_id", id);
                        cmd.Parameters.AddWithValue("@p_country_id", id.HasValue ? (object)id.Value : DBNull.Value);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    StateList u = new StateList();
                                    u.state_id = string.IsNullOrEmpty(reader["state_id"].ToString()) ? 0 : Convert.ToInt32(reader["state_id"]);
                                    u.state_name = string.IsNullOrWhiteSpace(reader["state_name"].ToString()) ? "" : reader["state_name"].ToString();
                                    //u.relationship_name = string.IsNullOrEmpty(reader["country_id"].ToString()) ? 0 : Convert.ToInt32(reader["country_id"]);
                                    states.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting State List is:" + ex);
                }
            }
            return states;
        }

        public List<CityList> GetCityList(int? id)
        {
            List<CityList> city = new List<CityList>();
            //ResponseModel res = new ResponseModel();

            using (NpgsqlConnection con = new NpgsqlConnection(conString))
            {
                con.Open();
                try
                {
                    string query = "SELECT city_id, city_name FROM tbl_cities_master WHERE state_id = @p_state_id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        // cmd.Parameters.AddWithValue("@p_contry_id", id);
                        cmd.Parameters.AddWithValue("@p_state_id", id.HasValue ? (object)id.Value : DBNull.Value);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    CityList u = new CityList();
                                    u.city_id = string.IsNullOrEmpty(reader["city_id"].ToString()) ? 0 : Convert.ToInt32(reader["city_id"]);
                                    u.city_name = string.IsNullOrWhiteSpace(reader["city_name"].ToString()) ? "" : reader["city_name"].ToString();
                                    //u.relationship_name = string.IsNullOrEmpty(reader["country_id"].ToString()) ? 0 : Convert.ToInt32(reader["country_id"]);
                                    city.Add(u);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    res.status = false;
                    res.message = "Error!!!";
                    CommonHelper.write_log("The error while getting City List is:" + ex);
                }
            }
            return city;
        }

        public ResponseModelENF AddfamilyDetails(FamilyDetails famInfo)
        {
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conString))
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Check if a father, mother, husband, or wife already exists for the employee
                            using (var checkCmd = new NpgsqlCommand(@"
                                SELECT relationship_code
                                FROM tbl_family_member_personal_details
                                WHERE employee_id = @employee_id
                                AND relationship_code IN ('FAT', 'MOT', 'HUS', 'WIF')", con))
                            {
                                checkCmd.Parameters.AddWithValue("@employee_id", famInfo.employee_id == null ? (object)DBNull.Value : famInfo.employee_id);
                                using (var reader = checkCmd.ExecuteReader())
                                {
                                    var existingRelationships = new HashSet<string>();
                                    while (reader.Read())
                                    {
                                        existingRelationships.Add(reader.GetString(0)); // Get the relationship_code
                                    }

                                    // Check if the relationship already exists for this employee
                                    if (existingRelationships.Contains(famInfo.relationship_code))
                                    {
                                        res.message = $"A family member with relationship type '{famInfo.relationship_code}' already exists for this employee.";
                                        res.status = false;
                                        return res;
                                    }
                                }
                            }

                            //using (var cmd = new NpgsqlCommand("INSERT INTO tbl_family_member_personal_details (relationship_code, first_name, last_name, gender, date_of_birth, contact_no, email_id, qualification, annual_income, is_active, created_by) VALUES (@relationship_code, @first_name, @last_name, @gender, @date_of_birth, @contact_no, @email_id, @qualification, @annual_income, @is_active, @created_by)", con))
                            using (var cmd = new NpgsqlCommand("INSERT INTO tbl_family_member_personal_details (employee_id, relationship_code, first_name, last_name, gender, date_of_birth, age, contact_no, email_id, qualification, annual_income, is_active, created_by, action, is_dependent, is_employeed, is_studying,pan_card) VALUES (@employee_id, @relationship_code, @first_name, @last_name, @gender, @date_of_birth, @age, @contact_no, @email_id, @qualification, @annual_income, @is_active, @created_by, @action, @is_dependent, @is_employeed, @is_studying,@pan_card) RETURNING family_id", con))

                            {
                                cmd.Parameters.AddWithValue("@employee_id", famInfo.employee_id == null ? (object)DBNull.Value : famInfo.employee_id);
                                cmd.Parameters.AddWithValue("@relationship_code", famInfo.relationship_code == null ? (object)DBNull.Value : famInfo.relationship_code);
                                cmd.Parameters.AddWithValue("@first_name", string.IsNullOrEmpty(famInfo.first_name) ? (object)DBNull.Value : famInfo.first_name);
                                cmd.Parameters.AddWithValue("@last_name", string.IsNullOrEmpty(famInfo.last_name) ? (object)DBNull.Value : famInfo.last_name);
                                cmd.Parameters.AddWithValue("@gender", famInfo.gender == null ? (object)DBNull.Value : famInfo.gender);
                                cmd.Parameters.AddWithValue("@date_of_birth", famInfo.date_of_birth == null ? (object)DBNull.Value : famInfo.date_of_birth);
                                cmd.Parameters.AddWithValue("@age", famInfo.age == null ? (object)DBNull.Value : famInfo.age);
                                cmd.Parameters.AddWithValue("@contact_no", string.IsNullOrEmpty(famInfo.contact_no) ? (object)DBNull.Value : famInfo.contact_no);
                                cmd.Parameters.AddWithValue("@email_id", string.IsNullOrEmpty(famInfo.email_id) ? (object)DBNull.Value : famInfo.email_id);
                                cmd.Parameters.AddWithValue("@qualification", string.IsNullOrEmpty(famInfo.qualification) ? (object)DBNull.Value : famInfo.qualification);
                                cmd.Parameters.AddWithValue("@annual_income", famInfo.annual_income == null ? (object)DBNull.Value : famInfo.annual_income);
                                cmd.Parameters.AddWithValue("@is_active", "Y");
                                cmd.Parameters.AddWithValue("@created_by", string.IsNullOrEmpty(famInfo.employeecode) ? (object)DBNull.Value : int.Parse(famInfo.employeecode));
                                cmd.Parameters.AddWithValue("@action", "I");
                                cmd.Parameters.AddWithValue("@is_dependent", famInfo.is_dependent == null ? (object)DBNull.Value : famInfo.is_dependent);
                                cmd.Parameters.AddWithValue("@is_employeed", famInfo.is_employeed == null ? (object)DBNull.Value : famInfo.is_employeed);
                                cmd.Parameters.AddWithValue("@is_studying", famInfo.is_studying == null ? (object)DBNull.Value : famInfo.is_studying);
                                cmd.Parameters.AddWithValue("@pan_card", famInfo.pan_card == null ? (object)DBNull.Value : famInfo.pan_card);
                                var result = cmd.ExecuteScalar();

                                int family_id;
                                if (result != null && int.TryParse(result.ToString(), out family_id))
                                //if (result != null && int.TryParse(result.ToString(), out int family_id))
                                {
                                    //using (var secondCmd = new NpgsqlCommand("INSERT INTO tbl_family_bank_details (family_id, bank_ifsc, bank_account_name, bank_account_number, is_active, created_by, action) VALUES (@family_id, @bank_ifsc, @bank_account_name, @bank_account_number, @is_active, @created_by, @action)", con))
                                    //{
                                    //    secondCmd.Parameters.AddWithValue("@family_id", family_id);
                                    //    secondCmd.Parameters.AddWithValue("@bank_ifsc", famInfo.bank_ifsc);
                                    //    secondCmd.Parameters.AddWithValue("@bank_account_name", famInfo.bank_account_name);
                                    //    secondCmd.Parameters.AddWithValue("@bank_account_number", famInfo.bank_account_number);
                                    //    secondCmd.Parameters.AddWithValue("@is_active", "Y");
                                    //    // secondCmd.Parameters.AddWithValue("@created_by", famInfo.employeecode);
                                    //    secondCmd.Parameters.AddWithValue("@created_by", int.Parse(famInfo.employeecode));
                                    //    secondCmd.Parameters.AddWithValue("@action", "I");
                                    //    secondCmd.ExecuteNonQuery();
                                    //}

                                    using (var thirdCmd = new NpgsqlCommand("INSERT INTO tbl_family_member_address_details_v2 (family_id, country, state, city, pin_code, address, is_active, created_by, action) VALUES (@family_id, @country, @state, @city, @pin_code, @address, @is_active, @created_by, @action)", con))
                                    {
                                        thirdCmd.Parameters.AddWithValue("@family_id", family_id);
                                        //thirdCmd.Parameters.AddWithValue("@country_id", famInfo.country_id == null ? (object)DBNull.Value : famInfo.country_id);
                                        //thirdCmd.Parameters.AddWithValue("@state_id", famInfo.state_id == null ? (object)DBNull.Value : famInfo.state_id);
                                        //thirdCmd.Parameters.AddWithValue("@city_id", famInfo.city_id == null ? (object)DBNull.Value : famInfo.city_id);
                                        thirdCmd.Parameters.AddWithValue("@country", string.IsNullOrEmpty(famInfo.cm_name) ? (object)DBNull.Value : famInfo.cm_name);
                                        thirdCmd.Parameters.AddWithValue("@state", string.IsNullOrEmpty(famInfo.state_name) ? (object)DBNull.Value : famInfo.state_name);
                                        thirdCmd.Parameters.AddWithValue("@city", string.IsNullOrEmpty(famInfo.city_name) ? (object)DBNull.Value : famInfo.city_name);
                                        thirdCmd.Parameters.AddWithValue("@pin_code", string.IsNullOrEmpty(famInfo.pin_code) ? (object)DBNull.Value : famInfo.pin_code);
                                        thirdCmd.Parameters.AddWithValue("@address", string.IsNullOrEmpty(famInfo.address) ? (object)DBNull.Value : famInfo.address);
                                        thirdCmd.Parameters.AddWithValue("@is_active", "Y");
                                        thirdCmd.Parameters.AddWithValue("@created_by", string.IsNullOrEmpty(famInfo.employeecode) ? (object)DBNull.Value : int.Parse(famInfo.employeecode));
                                        thirdCmd.Parameters.AddWithValue("@action", "I");

                                        thirdCmd.ExecuteNonQuery();
                                    }

                                    SendAddFamilyEmail(famInfo);
                                    transaction.Commit();
                                    res.message = "Family Details inserted successfully.";
                                    res.status = true;
                                }
                                else
                                {
                                    res.message = "Insertion failed or no ID returned.";
                                    res.status = false;
                                    return res;
                                }
                            }

                            //transaction.Commit();
                            //res.message = "Family Details inserted successfully.";
                            //res.status = true;
                        }
                        catch (PostgresException ex)
                        {
                            transaction.Rollback();
                            if (ex.SqlState == "23505") // Unique constraint violation
                            {
                                CommonHelper.write_log($"Duplicate key error during insert family details: {ex.Message}");
                                res.message = "Duplicate entry. The family member already exists.";
                            }
                            else
                            {
                                CommonHelper.write_log($"Error during insert family details: {ex.Message}");
                                //res.message = "Error during insert family details.";
                                res.message = $"Error during insert family details: {ex.Message}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonHelper.write_log($"Database connection failed: {ex.Message}");
                res.message = "Database connection failed.";
                res.status = false;
            }

            return res;
        }

        public List<FamilyDetails> GetFamilyDetailsList(int employeeID)
        {
            List<FamilyDetails> result = new List<FamilyDetails>();
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conString))
                {
                    con.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM enf_fn_get_family_member_details(@p_employee_id)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employee_id", employeeID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                FamilyDetails u = new FamilyDetails
                                {
                                    family_id = reader.IsDBNull(reader.GetOrdinal("family_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("family_id")),
                                    relationship_name = reader.IsDBNull(reader.GetOrdinal("relationship_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("relationship_name")),
                                    first_name = reader.IsDBNull(reader.GetOrdinal("first_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("first_name")),
                                    last_name = reader.IsDBNull(reader.GetOrdinal("last_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("last_name")),
                                    gender = reader.IsDBNull(reader.GetOrdinal("gender")) ? string.Empty : reader.GetString(reader.GetOrdinal("gender")),
                                    date_of_birth = reader.IsDBNull(reader.GetOrdinal("date_of_birth")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("date_of_birth")),
                                    age = reader.IsDBNull(reader.GetOrdinal("age")) ? 0 : reader.GetInt32(reader.GetOrdinal("age")),
                                    contact_no = reader.IsDBNull(reader.GetOrdinal("contact_no")) ? string.Empty : reader.GetString(reader.GetOrdinal("contact_no")),
                                    email_id = reader.IsDBNull(reader.GetOrdinal("email_id")) ? string.Empty : reader.GetString(reader.GetOrdinal("email_id")),
                                    qualification = reader.IsDBNull(reader.GetOrdinal("qualification")) ? string.Empty : reader.GetString(reader.GetOrdinal("qualification")),
                                    annual_income = reader.IsDBNull(reader.GetOrdinal("annual_income")) ? 0.0m : reader.GetDecimal(reader.GetOrdinal("annual_income")),
                                    //bank_ifsc = reader.IsDBNull(reader.GetOrdinal("bank_ifsc")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_ifsc")),
                                    //bank_account_name = reader.IsDBNull(reader.GetOrdinal("bank_account_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_account_name")),
                                    //bank_account_number = reader.IsDBNull(reader.GetOrdinal("bank_account_number")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_account_number")),
                                    cm_name = reader.IsDBNull(reader.GetOrdinal("country")) ? string.Empty : reader.GetString(reader.GetOrdinal("country")),
                                    state_name = reader.IsDBNull(reader.GetOrdinal("state")) ? string.Empty : reader.GetString(reader.GetOrdinal("state")),
                                    city_name = reader.IsDBNull(reader.GetOrdinal("city")) ? string.Empty : reader.GetString(reader.GetOrdinal("city")),
                                    pin_code = reader.IsDBNull(reader.GetOrdinal("pin_code")) ? string.Empty : reader.GetString(reader.GetOrdinal("pin_code")),
                                    address = reader.IsDBNull(reader.GetOrdinal("address")) ? string.Empty : reader.GetString(reader.GetOrdinal("address")),
                                    is_dependent = reader.IsDBNull(reader.GetOrdinal("is_dependent")) ? false : reader.GetBoolean(reader.GetOrdinal("is_dependent")),
                                    is_employeed = reader.IsDBNull(reader.GetOrdinal("is_employeed")) ? false : reader.GetBoolean(reader.GetOrdinal("is_employeed")),
                                    is_active = reader.IsDBNull(reader.GetOrdinal("is_active")) ? string.Empty : reader.GetString(reader.GetOrdinal("is_active")),
                                    pan_card = reader.IsDBNull(reader.GetOrdinal("pan_card")) ? string.Empty : reader.GetString(reader.GetOrdinal("pan_card")),

                                };

                                result.Add(u);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.message = "Errorr!!!";
                CommonHelper.write_log("The error getting while fetching Family detail List:" + ex);
            }

            return result;
        }

        public EmployeeSelfAddress GetSelfDetails(int employeeID)
        {
            EmployeeSelfAddress result = null;
            try
            {
                using (var con = new NpgsqlConnection(conString))
                {
                    con.Open();


                    //using (var cmd = new NpgsqlCommand("SELECT * FROM  uti_emp_tbl_addresses() where employeeid=employeeID", con))
                    using (var cmd = new NpgsqlCommand("SELECT * FROM  enf_fn_get_employee_self_details1(@p_employeeid)", con))
                     


                    {
                        cmd.Parameters.AddWithValue("p_employeeid", employeeID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result = new EmployeeSelfAddress
                                {
                                    country = reader.IsDBNull(reader.GetOrdinal("country")) ? string.Empty : reader.GetString(reader.GetOrdinal("country")),
                                    state = reader.IsDBNull(reader.GetOrdinal("state")) ? string.Empty : reader.GetString(reader.GetOrdinal("state")),

                                    city = reader.IsDBNull(reader.GetOrdinal("city")) ? string.Empty : reader.GetString(reader.GetOrdinal("city")),
                                    pincode = reader.IsDBNull(reader.GetOrdinal("pincode")) ? string.Empty : reader.GetString(reader.GetOrdinal("pincode")),
                                    full_address = reader.IsDBNull(reader.GetOrdinal("full_address")) ? string.Empty : reader.GetString(reader.GetOrdinal("full_address"))
                                };
                            }
                            else
                            {

                                CommonHelper.write_log($"No records found for employee ID for GetSelfDetails: {employeeID}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.message = "Errorr!!!";
                CommonHelper.write_log($"Error retrieving self details: {ex.Message}");
            }


            return result;
        }

        public List<FamilyDetails> GetFamilyDetailsById(int? id)
        {
            List<FamilyDetails> result = new List<FamilyDetails>();
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conString))
                {
                    con.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM enf_fn_get_family_member_details_by_family_id(@p_family_id)", con))
                    {
                        // Add the parameter for family_id
                        cmd.Parameters.AddWithValue("p_family_id", id);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                FamilyDetails u = new FamilyDetails
                                {
                                    family_id = reader.IsDBNull(reader.GetOrdinal("family_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("family_id")),
                                    relationship_code = reader.IsDBNull(reader.GetOrdinal("relationship_code")) ? string.Empty : reader.GetString(reader.GetOrdinal("relationship_code")),
                                    relationship_name = reader.IsDBNull(reader.GetOrdinal("relationship_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("relationship_name")),
                                    first_name = reader.IsDBNull(reader.GetOrdinal("first_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("first_name")),
                                    last_name = reader.IsDBNull(reader.GetOrdinal("last_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("last_name")),
                                    gender = reader.IsDBNull(reader.GetOrdinal("gender")) ? string.Empty : reader.GetString(reader.GetOrdinal("gender")),
                                    date_of_birth = reader.IsDBNull(reader.GetOrdinal("date_of_birth")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("date_of_birth")),
                                    age = reader.IsDBNull(reader.GetOrdinal("age")) ? 0 : reader.GetInt32(reader.GetOrdinal("age")),
                                    contact_no = reader.IsDBNull(reader.GetOrdinal("contact_no")) ? string.Empty : reader.GetString(reader.GetOrdinal("contact_no")),
                                    email_id = reader.IsDBNull(reader.GetOrdinal("email_id")) ? string.Empty : reader.GetString(reader.GetOrdinal("email_id")),
                                    qualification = reader.IsDBNull(reader.GetOrdinal("qualification")) ? string.Empty : reader.GetString(reader.GetOrdinal("qualification")),
                                    annual_income = reader.IsDBNull(reader.GetOrdinal("annual_income")) ? 0.0m : reader.GetDecimal(reader.GetOrdinal("annual_income")),
                                    //bank_ifsc = reader.IsDBNull(reader.GetOrdinal("bank_ifsc")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_ifsc")),
                                    //bank_account_name = reader.IsDBNull(reader.GetOrdinal("bank_account_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_account_name")),
                                    //bank_account_number = reader.IsDBNull(reader.GetOrdinal("bank_account_number")) ? string.Empty : reader.GetString(reader.GetOrdinal("bank_account_number")),
                                    // country_id = reader.IsDBNull(reader.GetOrdinal("country_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("country_id")),
                                    cm_name = reader.IsDBNull(reader.GetOrdinal("country")) ? string.Empty : reader.GetString(reader.GetOrdinal("country")),
                                    // state_id = reader.IsDBNull(reader.GetOrdinal("state_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("state_id")),
                                    state_name = reader.IsDBNull(reader.GetOrdinal("state")) ? string.Empty : reader.GetString(reader.GetOrdinal("state")),
                                    // city_id = reader.IsDBNull(reader.GetOrdinal("city_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("city_id")),
                                    city_name = reader.IsDBNull(reader.GetOrdinal("city")) ? string.Empty : reader.GetString(reader.GetOrdinal("city")),
                                    pin_code = reader.IsDBNull(reader.GetOrdinal("pin_code")) ? string.Empty : reader.GetString(reader.GetOrdinal("pin_code")),
                                    address = reader.IsDBNull(reader.GetOrdinal("address")) ? string.Empty : reader.GetString(reader.GetOrdinal("address")),
                                    is_dependent = reader.IsDBNull(reader.GetOrdinal("is_dependent")) ? false : reader.GetBoolean(reader.GetOrdinal("is_dependent")),
                                    is_employeed = reader.IsDBNull(reader.GetOrdinal("is_employeed")) ? false : reader.GetBoolean(reader.GetOrdinal("is_employeed")),
                                    is_studying = reader.IsDBNull(reader.GetOrdinal("is_studying")) ? false : reader.GetBoolean(reader.GetOrdinal("is_studying")),
                                    pan_card = reader.IsDBNull(reader.GetOrdinal("pan_card")) ? string.Empty : reader.GetString(reader.GetOrdinal("pan_card"))

                                };

                                result.Add(u);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.message = "Errorr!!!";
                CommonHelper.write_log("Error while fetching Family detail List by Family ID: " + ex);
            }

            return result;
        }

        public ResponseModelENF UpdatefamilyDetails(FamilyDetails famInfo)
        {
            ResponseModelENF res = new ResponseModelENF();

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conString))
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Check if a father, mother, husband, or wife already exists for the employee
                            using (var checkCmd = new NpgsqlCommand(@"
                                SELECT relationship_code
                                FROM tbl_family_member_personal_details
                                WHERE employee_id = @employee_id
                                AND family_id != @family_id
                                AND relationship_code IN ('FAT', 'MOT', 'HUS', 'WIF')", con))
                            {
                                checkCmd.Parameters.AddWithValue("@employee_id", famInfo.employee_id == null ? (object)DBNull.Value : famInfo.employee_id);
                                checkCmd.Parameters.AddWithValue("@family_id", famInfo.family_id == 0 ? (object)DBNull.Value : famInfo.family_id);
                                using (var reader = checkCmd.ExecuteReader())
                                {
                                    var existingRelationships = new HashSet<string>();
                                    while (reader.Read())
                                    {
                                        existingRelationships.Add(reader.GetString(0)); // Get the relationship_code
                                    }

                                    // Check if the relationship already exists for this employee
                                    if (existingRelationships.Contains(famInfo.relationship_code))
                                    {
                                        res.message = $"A family member with relationship type '{famInfo.relationship_code}' already exists for this employee.";
                                        res.status = false;
                                        return res;
                                    }
                                }
                            }


                            using (var cmd = new NpgsqlCommand("SELECT enf_fn_update_familydetails(@p_family_id, @p_employee_id, @p_first_name, @p_last_name, @p_date_of_birth, @p_age, @p_gender, @p_qualification, @p_annual_income, @p_contact_no, @p_email_id, @p_relationship_code, @p_country_name, @p_state_name, @p_city_name, @p_pin_code, @p_address, @p_created_by, @p_is_dependent, @p_is_employeed, @p_is_studying,@p_is_pan_card)", con))
                            {
                                cmd.Parameters.AddWithValue("@p_family_id", NpgsqlTypes.NpgsqlDbType.Integer, famInfo.family_id);
                                cmd.Parameters.AddWithValue("@p_employee_id", NpgsqlTypes.NpgsqlDbType.Bigint, famInfo.employee_id);
                                cmd.Parameters.AddWithValue("@p_first_name", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.first_name) ? (object)DBNull.Value : famInfo.first_name);
                                cmd.Parameters.AddWithValue("@p_last_name", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.last_name) ? (object)DBNull.Value : famInfo.last_name);
                                //cmd.Parameters.AddWithValue("@p_date_of_birth", NpgsqlTypes.NpgsqlDbType.Date, famInfo.date_of_birth.HasValue ? (object)famInfo.date_of_birth.Value : DBNull.Value);
                                cmd.Parameters.AddWithValue("@p_date_of_birth", NpgsqlTypes.NpgsqlDbType.Date, famInfo.date_of_birth);
                                cmd.Parameters.AddWithValue("@p_age", NpgsqlTypes.NpgsqlDbType.Integer, famInfo.age == 0 ? (object)DBNull.Value : famInfo.age);
                                cmd.Parameters.AddWithValue("@p_gender", NpgsqlTypes.NpgsqlDbType.Char, string.IsNullOrEmpty(famInfo.gender) ? (object)DBNull.Value : famInfo.gender);
                                cmd.Parameters.AddWithValue("@p_qualification", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.qualification) ? (object)DBNull.Value : famInfo.qualification);
                                cmd.Parameters.AddWithValue("@p_annual_income", NpgsqlTypes.NpgsqlDbType.Numeric, famInfo.annual_income == 0 ? (object)DBNull.Value : famInfo.annual_income);
                                cmd.Parameters.AddWithValue("@p_contact_no", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.contact_no) ? (object)DBNull.Value : famInfo.contact_no);
                                cmd.Parameters.AddWithValue("@p_email_id", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.email_id) ? (object)DBNull.Value : famInfo.email_id);
                                cmd.Parameters.AddWithValue("@p_relationship_code", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.relationship_code) ? (object)DBNull.Value : famInfo.relationship_code);

                                cmd.Parameters.AddWithValue("@p_country_name", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.cm_name) ? (object)DBNull.Value : famInfo.cm_name);
                                cmd.Parameters.AddWithValue("@p_state_name", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.state_name) ? (object)DBNull.Value : famInfo.state_name);
                                cmd.Parameters.AddWithValue("@p_city_name", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.city_name) ? (object)DBNull.Value : famInfo.city_name);
                                //cmd.Parameters.AddWithValue("@p_country_id", NpgsqlTypes.NpgsqlDbType.Integer, famInfo.country_id == 0 ? (object)DBNull.Value : famInfo.country_id);
                                //cmd.Parameters.AddWithValue("@p_city_id", NpgsqlTypes.NpgsqlDbType.Integer, famInfo.city_id == 0 ? (object)DBNull.Value : famInfo.city_id);
                                //cmd.Parameters.AddWithValue("@p_state_id", NpgsqlTypes.NpgsqlDbType.Integer, famInfo.state_id == 0 ? (object)DBNull.Value : famInfo.state_id);
                                cmd.Parameters.AddWithValue("@p_pin_code", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.pin_code) ? (object)DBNull.Value : famInfo.pin_code);
                                cmd.Parameters.AddWithValue("@p_address", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.address) ? (object)DBNull.Value : famInfo.address);
                                cmd.Parameters.AddWithValue("@p_created_by", NpgsqlTypes.NpgsqlDbType.Integer, Convert.ToInt32(famInfo.employeecode));
                                cmd.Parameters.AddWithValue("@p_is_dependent", NpgsqlTypes.NpgsqlDbType.Boolean, famInfo.is_dependent);
                                cmd.Parameters.AddWithValue("@p_is_employeed", NpgsqlTypes.NpgsqlDbType.Boolean, famInfo.is_employeed);
                                cmd.Parameters.AddWithValue("@p_is_studying", NpgsqlTypes.NpgsqlDbType.Boolean, famInfo.is_studying);
                                cmd.Parameters.AddWithValue("@p_is_pan_card", NpgsqlTypes.NpgsqlDbType.Varchar, string.IsNullOrEmpty(famInfo.pan_card) ? (object)DBNull.Value : famInfo.pan_card);

                                cmd.ExecuteNonQuery();
                                transaction.Commit();
                                SendUpdateFamilyMemberEmail(famInfo);
                                res.message = "Family details updated successfully.";
                                res.status = true;
                            }
                        }
                        //catch (Exception ex)
                        //{
                        //    transaction.Rollback();
                        //    res.message = "Error during Update Family Details.";
                        //    res.status = false;
                        //    CommonHelper.write_log($"Error during update family details with new Family ID: {ex.Message}");

                        //}
                        catch (PostgresException ex)
                        {
                            transaction.Rollback();
                            if (ex.SqlState == "23505") // Unique constraint violation
                            {
                                CommonHelper.write_log($"Duplicate key error during update family details: {ex.Message}");
                                res.message = "Duplicate entry. The family member already exists.";
                            }
                            else
                            {
                                CommonHelper.write_log($"Error during update family details with new Family ID: {ex.Message}");
                                //res.message = "Error during Update Family Details.";
                                res.message = $"Error during update family details: {ex.Message}";

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonHelper.write_log($"Database connection failed: {ex.Message}");
                res.message = "Database connection failed.";
                res.status = false;
            }

            return res;
        }


        public List<AssignedPercentage> GetAssignedPercentages(int familyId)
        {
            List<AssignedPercentage> result = new List<AssignedPercentage>();
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conString))
                {
                    con.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM fn_get_check_assigned_percentage_for_family(@p_family_id)", con))
                    {
                        // Add the parameter for family_id
                        cmd.Parameters.AddWithValue("p_family_id", familyId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                AssignedPercentage u = new AssignedPercentage
                                {
                                    family_id = reader.IsDBNull(reader.GetOrdinal("family_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("family_id")),
                                    nomination_category_code = reader.IsDBNull(reader.GetOrdinal("nomination_category_code")) ? string.Empty : reader.GetString(reader.GetOrdinal("nomination_category_code")),
                                    nomination_category_name = reader.IsDBNull(reader.GetOrdinal("nomination_category_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("nomination_category_name")),
                                    share_of_percentage = reader.IsDBNull(reader.GetOrdinal("share_of_percentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("share_of_percentage"))
                                };

                                result.Add(u);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.message = "Errorr!!!";
                CommonHelper.write_log("Error while processing GetAssignedPercentages(): " + ex);
            }

            return result;
        }



        public ResponseModelENF DeactivatefamilyMember(int familyId, string employeecode, int reason_id, string remark)
        {
            using (var connection = new NpgsqlConnection(conString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = @"
                    INSERT INTO tbl_deactive_family_member (family_id, reason_id, remark, isactive, de_active_date, created_by, action)
                    VALUES (@family_id, @reason_id, @remark, @isactive, @de_active_date, @created_by, @action)";

                        using (var cmd = new NpgsqlCommand(insertQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.Parameters.AddWithValue("@reason_id", reason_id);
                            cmd.Parameters.AddWithValue("@remark", remark);
                            cmd.Parameters.AddWithValue("@isactive", "Y");
                            cmd.Parameters.AddWithValue("@de_active_date", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@created_by", "2020");
                            cmd.Parameters.AddWithValue("@created_by", int.Parse(employeecode));
                            cmd.Parameters.AddWithValue("@action", "I");
                            cmd.ExecuteNonQuery();
                        }

                        string updatePersonalDetailsQuery = @"
                    UPDATE tbl_family_member_personal_details
                    SET de_active_date = @de_active_date, is_active = @is_active, action = @action
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updatePersonalDetailsQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@de_active_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@is_active", "N");
                            cmd.Parameters.AddWithValue("@action", "D");
                            cmd.Parameters.AddWithValue("@family_id", familyId);

                            cmd.ExecuteNonQuery();
                        }


                        string updateAddressDetailsQuery = @"
                    UPDATE tbl_family_member_address_details_v2
                    SET de_active_date = @de_active_date, is_active = @is_active, action = @action
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updateAddressDetailsQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@de_active_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@is_active", "N");
                            cmd.Parameters.AddWithValue("@action", "D");
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.ExecuteNonQuery();
                        }


                        string updateFamilyPercentageSharingQuery = @"
                    UPDATE tbl_family_percentage_sharing
                    SET de_active_date = @de_active_date, is_active = @is_active, share_of_percentage = @share_of_percentage
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updateFamilyPercentageSharingQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@de_active_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@is_active", "N");
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.Parameters.AddWithValue("@share_of_percentage", 0);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        res.message = "Family details Deactivated successfully.";
                        res.status = true;
                        SendConfirmationEmail(employeecode, familyId);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        CommonHelper.write_log($"Error in deactivating family member: {ex.Message}");
                        res.message = "Error in deactivating family member.";
                        res.status = false;
                        //throw new Exception("Error in deactivating family member", ex);
                    }
                }

            }
            return res;
        }

        public ResponseModelENF ActivateFamilyMember(int familyId, string employeecode)
        {
            using (var connection = new NpgsqlConnection(conString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = @"
                    INSERT INTO tbl_deactive_family_member (family_id, isactive, updated_date, created_by, action)
                    VALUES (@family_id, @isactive, @updated_date, @created_by, @action)";

                        using (var cmd = new NpgsqlCommand(insertQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.Parameters.AddWithValue("@isactive", "Y");
                            cmd.Parameters.AddWithValue("@updated_date", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@created_by", "2020");
                            cmd.Parameters.AddWithValue("@created_by", int.Parse(employeecode));
                            cmd.Parameters.AddWithValue("@action", "U");
                            cmd.ExecuteNonQuery();
                        }

                        string updatePersonalDetailsQuery = @"
                    UPDATE tbl_family_member_personal_details
                    SET updated_date = @updated_date, de_active_date = @de_active_date, is_active = @is_active, action = @action
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updatePersonalDetailsQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@updated_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@de_active_date", DBNull.Value);
                            cmd.Parameters.AddWithValue("@is_active", "Y");
                            cmd.Parameters.AddWithValue("@action", "U");
                            cmd.Parameters.AddWithValue("@family_id", familyId);

                            cmd.ExecuteNonQuery();
                        }

                        string updateAddressDetailsQuery = @"
                    UPDATE tbl_family_member_address_details_v2
                    SET updated_date = @updated_date, de_active_date =  @de_active_date, is_active = @is_active, action = @action
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updateAddressDetailsQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@updated_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@de_active_date", DBNull.Value);
                            cmd.Parameters.AddWithValue("@is_active", "Y");
                            cmd.Parameters.AddWithValue("@action", "U");
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.ExecuteNonQuery();
                        }


                        string updateFamilyPercentageSharingQuery = @"
                    UPDATE tbl_family_percentage_sharing
                    SET updated_date = @updated_date, de_active_date = @de_active_date, is_active = @is_active
                    WHERE family_id = @family_id";

                        using (var cmd = new NpgsqlCommand(updateFamilyPercentageSharingQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@updated_date", DateTime.Now);
                            cmd.Parameters.AddWithValue("@de_active_date", DBNull.Value);
                            cmd.Parameters.AddWithValue("@is_active", "Y");
                            cmd.Parameters.AddWithValue("@family_id", familyId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        res.message = "Family details Reactivated successfully.";
                        res.status = true;

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        CommonHelper.write_log($"Error in reactivating family member: {ex.Message}");
                        res.message = "Error in reactivating family member.";
                        res.status = false;
                        //throw new Exception("Error in deactivating family member", ex);
                    }
                }

            }
            return res;
        }


        public void SendAddFamilyEmail(FamilyDetails famInfo)
        {
            // string familyMemberName = GetFamilyMemberName(familyId); 
            // string familyMemberName = famInfo.first_name + famInfo.last_name; 
            string employeeEmail = ConfigurationManager.AppSettings["ToEmail"];
            FamilyDetails employeeDetails = GetEmployeeDetails(famInfo.employeecode);

            if (employeeDetails == null)
            {
                throw new Exception("Employee not found.");
            }

            string employeeName = employeeDetails.employeename;

            EmailModel emailModel = new EmailModel
            {
                to_mail_id = employeeEmail,
                email_subject = "Family Member Added Successfully",
                email_body = EmailHelperMail.GetEmailBody("add_family_detail.html")
            };

            emailModel.email_body = emailModel.email_body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{FamilyMemberName}}", $"{famInfo.first_name} {famInfo.last_name}")
                .Replace("{{FamilyId}}", famInfo.family_id.ToString());

            // Send the email
            EmailHelperMail.SendEmail(emailModel, "CONFIRM");
        }

        private void SendUpdateFamilyMemberEmail(FamilyDetails famInfo)
        {
            string employeeEmail = ConfigurationManager.AppSettings["ToEmail"];
            //string employeeName = GetEmployeeName(famInfo.employee_id); 

            FamilyDetails employeeDetails = GetEmployeeDetails(famInfo.employeecode);

            if (employeeDetails == null)
            {
                throw new Exception("Employee not found.");
            }

            string employeeName = employeeDetails.employeename;

            EmailModel emailModel = new EmailModel
            {
                to_mail_id = employeeEmail,
                email_subject = "Family Details Updated Successfully",
                email_body = EmailHelperMail.GetEmailBody("update_fmaily_detail.html")
            };


            emailModel.email_body = emailModel.email_body
                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{FamilyMemberName}}", $"{famInfo.first_name} {famInfo.last_name}")
                .Replace("{{FamilyId}}", famInfo.family_id.ToString());

            // Send the email
            EmailHelperMail.SendEmail(emailModel, "CONFIRM");
        }

        public void SendConfirmationEmail(string employeecode, int familyId)
        {
            //NominationCategory nominationCategories = new NominationCategory();

            string familyMemberName = GetEmployeeName(familyId);
            string employeeEmail = ConfigurationManager.AppSettings["ToEmail"];
            FamilyDetails employeeDetails = GetEmployeeDetails(employeecode);
            // string employeeEmail = employeeDetails.email_id;
            string employeeName = employeeDetails.employeename;
            if (employeeDetails == null)
            {
                // Handle the case where no employee is found
                throw new Exception("Employee not found.");
            }


            EmailModel emailModel = new EmailModel
            {
                to_mail_id = employeeEmail,
                email_subject = "Deactive Family Member",
                email_body = EmailHelperMail.GetEmailBody("deactive_family_member.html")
            };

            emailModel.email_body = emailModel.email_body
              .Replace("{{EmployeeName}}", employeeName)  //emp name
                .Replace("{{familymemberName}}", familyMemberName);

            // Send the email
            EmailHelperMail.SendEmail(emailModel, "CONFIRM");
        }


        private FamilyDetails GetEmployeeDetails(string employeecode)
        {
            using (var connection = new NpgsqlConnection(conString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT employeename, email FROM uti_employee_details WHERE employeecode = @employeecode", connection))
                {
                    command.Parameters.AddWithValue("@employeecode", employeecode);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new FamilyDetails
                            {
                                employeename = reader["employeename"] as string,
                                email_id = reader["email"] as string
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        private string GetEmployeeName(int familyId)
        {
            using (var connection = new NpgsqlConnection(conString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand("SELECT CONCAT(first_name, ' ', last_name) FROM tbl_family_member_personal_details WHERE family_id = @family_id", connection))
                {
                    command.Parameters.AddWithValue("@family_id", familyId);
                    return command.ExecuteScalar() as string;
                }
            }
        }

        public class EmailHelperMail
        {
            static string email_template_path = ConfigurationManager.AppSettings["email_template_path"];
            static string PrimaryMailServer = ConfigurationManager.AppSettings["SmtpPrimaryMailServer"];
            static string SENDER_EMAIL = ConfigurationManager.AppSettings["SenderEmail"];
            static string SENDER_PASS = ConfigurationManager.AppSettings["SenderPass"];
            static int PORT = Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
            static bool IsSSL = Convert.ToBoolean(ConfigurationManager.AppSettings["IsSsl"]);


            public static string GetEmailBody(string template_name)
            {
                string emailBody = string.Empty;
                if (File.Exists(email_template_path + "\\" + template_name))
                {
                    using (StreamReader reader = new StreamReader(email_template_path + "\\" + template_name))
                    {
                        emailBody = reader.ReadToEnd();
                        //CommonHelper.write_log("email body :" + emailBody);
                    }
                }
                return emailBody;
            }


            public static bool SendEmail(EmailModel email_model, string AlertCategory)
            {
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (SmtpClient smtpClient = new SmtpClient(PrimaryMailServer, PORT))
                    {
                        smtpClient.EnableSsl = true;
                        smtpClient.Credentials = new NetworkCredential(SENDER_EMAIL, SENDER_PASS);

                        using (MailMessage message = new MailMessage())
                        {
                            message.IsBodyHtml = true;
                            message.From = new MailAddress(SENDER_EMAIL);
                            switch (AlertCategory)
                            {
                                case "CONFIRM":
                                    message.Body = email_model.email_body;
                                    message.Subject = email_model.email_subject;
                                    if (!string.IsNullOrEmpty(email_model.to_mail_id))
                                    {
                                        message.To.Add(email_model.to_mail_id);
                                    }
                                    break;
                            }

                            //smtpClient.Send(message);
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    CommonHelper.write_log("An error occurred while sending emails: " + ex.Message);
                    return false;

                }
            }

        }


    }
}