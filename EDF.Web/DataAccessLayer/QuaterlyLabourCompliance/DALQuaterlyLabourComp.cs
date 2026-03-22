using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using EDF.Web.Models;
using EDF.Web.Models.NISMCertification;
using EDF.Web.Models.Nomination;
using EDF.Web.Models.QuaterlyLabourCompliance;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer.QuaterlyLabourCompliance
{
    public class DALQuaterlyLabourComp
    {
        public List<ZoneMasterModel> GetZoneList()
        {
            var zoneData = new List<ZoneMasterModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_all_zones()", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                zoneData.Add(new ZoneMasterModel
                                {
                                    zone_id = reader.GetInt32(reader.GetOrdinal("zone_id")),
                                    zone_code = reader.GetString(reader.GetOrdinal("zone_code")),
                                    zone_name = reader.GetString(reader.GetOrdinal("zone_name")),
                                    is_active = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return zoneData;
        }
        public ResponseModel SaveZoneData(string zone_name)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_insert_zone_master(@p_zone_name, @p_created_by,@p_created_date, @p_is_active)", con))
                    {
                        //cmd.Parameters.AddWithValue("@p_zone_name", zone_name);
                        cmd.Parameters.AddWithValue("@p_zone_name", zone_name);
                        cmd.Parameters.AddWithValue("@p_created_by", empcode);
                        cmd.Parameters.AddWithValue("@p_created_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "Zone saved successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public ResponseModel ToggleZoneIsActive(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_toggle_zone_status(@p_id, @p_updated_by,@p_updated_date,@p_is_active)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_updated_by", modifyBy);
                        cmd.Parameters.AddWithValue("p_updated_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }


        public List<ZoneMasterModel> GetActiveZoneList()
        {
            var zoneData = new List<ZoneMasterModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_active_all_zones()", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                zoneData.Add(new ZoneMasterModel
                                {
                                    zone_id = reader.GetInt32(reader.GetOrdinal("zone_id")),
                                    zone_code = reader.GetString(reader.GetOrdinal("zone_code")),
                                    zone_name = reader.GetString(reader.GetOrdinal("zone_name"))
                                    //is_active = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return zoneData;
        }


        public ResponseModel SaveRegionData(RegionMasterModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_insert_region_master(@p_region_code,@p_zone_code,@p_created_by,@p_created_date,@p_is_active)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_region_code", model.Region_Name);
                        cmd.Parameters.AddWithValue("@p_zone_code", model.Zone_Code);
                        cmd.Parameters.AddWithValue("@p_created_by", empcode);
                        cmd.Parameters.AddWithValue("@p_created_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "Region saved successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public List<RegionMasterModel> GetRegionList(int? id = null)
        {
            var regionData = new List<RegionMasterModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    string query = id.HasValue
                        ? "SELECT * FROM edf_fn_get_all_regions(@p_id)"
                        : "SELECT * FROM edf_fn_get_all_regions()";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        if (id.HasValue)
                            cmd.Parameters.AddWithValue("p_id", id.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                regionData.Add(new RegionMasterModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Region_Code = reader.GetString(reader.GetOrdinal("region_code")),
                                    Region_Name = reader.GetString(reader.GetOrdinal("region_name")),
                                    Zone_Code = reader.GetString(reader.GetOrdinal("zone_code")),
                                    is_active = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return regionData;
        }

        public ResponseModel ToggleRegionIsActive(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_toggle_region_status(@p_id, @p_updated_by,@p_updated_date,@p_is_active)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_updated_by", modifyBy);
                        cmd.Parameters.AddWithValue("p_updated_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }

        public ResponseModel UpdateRegionData(RegionMasterModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_update_region_master(@p_region_id,@p_region_code,@p_zone_code,@p_updated_by,@p_updated_date)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_region_id", model.Id);
                        cmd.Parameters.AddWithValue("@p_region_code", model.Region_Name);
                        cmd.Parameters.AddWithValue("@p_zone_code", model.Zone_Code);
                        cmd.Parameters.AddWithValue("@p_updated_by", empcode);
                        cmd.Parameters.AddWithValue("@p_updated_date", DateTime.Now);
                        //cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "Region Update successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }
        public List<RegionMasterModel> GetActiveRegionList(string zoneCode)
        {
            var regions = new List<RegionMasterModel>();

            try
            {
                using (var conn = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_regions_by_zone(p_zone_code => @zoneCode)", conn))
                    {
                        cmd.Parameters.AddWithValue("@zoneCode", zoneCode ?? (object)DBNull.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                regions.Add(new RegionMasterModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Region_Code = reader["region_code"].ToString(),
                                    Region_Name = reader["region_name"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return regions;
        }
        public ResponseModel SaveUFCData(UFCMasterModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_insert_ufc_master(@p_ufc_code,@p_region_code,@p_zone_code,@p_created_by,@p_created_date,@p_is_active)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_ufc_code", model.ufc_name);
                        cmd.Parameters.AddWithValue("@p_region_code", model.region_code);
                        cmd.Parameters.AddWithValue("@p_zone_code", model.zone_code);
                        cmd.Parameters.AddWithValue("@p_created_by", empcode);
                        cmd.Parameters.AddWithValue("@p_created_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "UFC saved successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }
        public List<UFCMasterModel> GetUFCList(int? id = null)
        {
            var UFCData = new List<UFCMasterModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    string query = id.HasValue
                        ? "SELECT * FROM edf_fn_get_all_ufcs(@p_id)"
                        : "SELECT * FROM edf_fn_get_all_ufcs()";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        if (id.HasValue)
                            cmd.Parameters.AddWithValue("p_id", id.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                UFCData.Add(new UFCMasterModel
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    ufc_name = reader.GetString(reader.GetOrdinal("ufc_name")),
                                    ufc_code = reader.GetString(reader.GetOrdinal("ufc_code")),
                                    region_code = reader.GetString(reader.GetOrdinal("region_code")),
                                    zone_code = reader.GetString(reader.GetOrdinal("zone_code")),
                                    is_active = reader.GetBoolean(reader.GetOrdinal("is_active"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return UFCData;
        }


        public ResponseModel UpdateUFCData(UFCMasterModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_update_ufc_master(@p_ufc_id,@p_ufc_code,@p_zone_code,@p_region_code,@p_updated_by,@p_updated_date)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_ufc_id", model.Id);
                        cmd.Parameters.AddWithValue("@p_ufc_code", model.ufc_code);
                        //cmd.Parameters.AddWithValue("@p_ufc_code", model.ufc_name);
                        cmd.Parameters.AddWithValue("@p_region_code", model.region_code);
                        cmd.Parameters.AddWithValue("@p_zone_code", model.zone_code);
                        cmd.Parameters.AddWithValue("@p_updated_by", empcode);
                        cmd.Parameters.AddWithValue("@p_updated_date", DateTime.Now);
                        //cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "UFC Update successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public ResponseModel ToggleUFCIsActive(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_toggle_ufc_status(@p_id, @p_updated_by,@p_updated_date,@p_is_active)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_updated_by", modifyBy);
                        cmd.Parameters.AddWithValue("p_updated_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }


        public List<EmployeeMaster> GetAllEmployeeList()
        {
            var emplst = new List<EmployeeMaster>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM edf_fn_get_all_employeelist()", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                emplst.Add(new EmployeeMaster
                                {
                                    employeecode = reader.GetString(reader.GetOrdinal("employeecode")),
                                    employeename = reader.GetString(reader.GetOrdinal("employeename")),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return emplst;
        }


        public List<RegionMasterModel> GetActiveRegionList()
        {
            ResponseModel res = new ResponseModel();
            List<RegionMasterModel> result = new List<RegionMasterModel>();


            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                result = con.Query<RegionMasterModel>("select * from edf_fn_get_active_all_region()", parameters).ToList();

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


            return result;
        }


        public List<UFCMasterModel> GetActiveUFCList()
        {
            ResponseModel res = new ResponseModel();
            List<UFCMasterModel> result = new List<UFCMasterModel>();


            NpgsqlConnection con = new NpgsqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var cmd = new NpgsqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                result = con.Query<UFCMasterModel>("select * from edf_fn_get_active_all_ufc()", parameters).ToList();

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

            return result;
        }


        public ResponseModel SaveLocationAssignment(LocationAssignmentModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand(
                        "SELECT public.edf_fn_insert_location_assignment(@p_employeecode,@p_assignment_level,@p_level_code,@p_role_type,@p_effective_from,@p_effective_to,@p_assigned_by,@p_assigned_date,@p_is_active)", con))
                    {
                        cmd.Parameters.AddWithValue("@p_employeecode", model.employeecode);
                        cmd.Parameters.AddWithValue("@p_assignment_level", model.assignment_level ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_level_code", model.level_code ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_role_type", model.role_type ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_effective_from", model.effective_from ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_effective_to", model.effective_to ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@p_assigned_by", empcode);
                        cmd.Parameters.AddWithValue("@p_assigned_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@p_is_active", true);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "Location assignment saved successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public List<LocationAssignmentModel> GetLocationAssignmentList(int? id = null)
        {
            var locList = new List<LocationAssignmentModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    string query = id.HasValue
                        ? "SELECT * FROM public.edf_fn_get_location_assignment(@p_id)"
                        : "SELECT * FROM public.edf_fn_get_location_assignment()";

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        if (id.HasValue)
                            cmd.Parameters.AddWithValue("p_id", id.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new LocationAssignmentModel
                                {
                                    id = reader["assignment_id"] != DBNull.Value ? Convert.ToInt32(reader["assignment_id"]) : 0,
                                    employeecode = reader["employeecode"]?.ToString(),
                                    assignment_level = reader["assignment_level"]?.ToString(),
                                    level_code = reader["level_code"]?.ToString(),
                                    role_type = reader["role_type"]?.ToString(),
                                    effective_from = reader["effective_from"] != DBNull.Value ? Convert.ToDateTime(reader["effective_from"]) : (DateTime?)null,
                                    effective_to = reader["effective_to"] != DBNull.Value ? Convert.ToDateTime(reader["effective_to"]) : (DateTime?)null,
                                    assigned_by = reader["assigned_by"]?.ToString(),
                                    assigned_date = reader["assigned_date"] != DBNull.Value ? Convert.ToDateTime(reader["assigned_date"]) : (DateTime?)null,
                                    updated_by = reader["updated_by"]?.ToString(),
                                    updated_date = reader["updated_date"] != DBNull.Value ? Convert.ToDateTime(reader["updated_date"]) : (DateTime?)null,
                                    is_active = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"])
                                };

                                locList.Add(model);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return locList;
        }


        public ResponseModel UpdateLocationAssignment(LocationAssignmentModel model)
        {
            var response = new ResponseModel();
            string empcode = UserManager.User.employeecode;

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT public.edf_fn_update_location_assignment(@p_id, @p_employeecode, @p_assignment_level, @p_level_code, @p_role_type, @p_effective_from, @p_effective_to, @p_updated_by, @p_updated_date)", con))
                    {
                        cmd.Parameters.AddWithValue("p_id", model.id);
                        cmd.Parameters.AddWithValue("p_employeecode", model.employeecode ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_assignment_level", model.assignment_level ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_level_code", model.level_code ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_role_type", model.role_type ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_effective_from", model.effective_from ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_effective_to", model.effective_to ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("p_updated_by", empcode);
                        cmd.Parameters.AddWithValue("p_updated_date", DateTime.Now);

                        cmd.ExecuteNonQuery();

                        response.Status = true;
                        response.Message = "Location assignment updated successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = "Something went wrong: " + ex.Message;
            }

            return response;
        }


        public ResponseModel ToggleLocAssignmentIsActive(int id, bool IsActive)
        {
            var response = new ResponseModel();

            try
            {
                string modifyBy = UserManager.User.employeecode;
                using (var conn = new Npgsql.NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    conn.Open();
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT public.edf_fn_toggle_toggle_location_assignment_status(@p_id, @p_updated_by,@p_updated_date,@p_is_active)", conn))
                    {
                        cmd.Parameters.AddWithValue("p_id", id);
                        cmd.Parameters.AddWithValue("p_updated_by", modifyBy);
                        cmd.Parameters.AddWithValue("p_updated_date", DateTime.Now);
                        cmd.Parameters.AddWithValue("p_is_active", IsActive);

                        cmd.ExecuteNonQuery();
                    }
                }

                response.Status = true;
                response.Message = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "Error: " + ex.Message;
                ExceptionLogging.LogException(ex);
            }

            return response;
        }

        public List<string> GetFinancialYear()
        {
            var result = new List<string>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_all_active_financial_years();", con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["financial_year"] != DBNull.Value)
                                result.Add(reader["financial_year"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }

        public List<CmQtrComFrmYearModel> GetAllActiveQuaters(String financial_year)
        {
            var result = new List<CmQtrComFrmYearModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_all_active_financial_years(@p_financial_year);", con))
                    {
                        cmd.Parameters.AddWithValue("p_financial_year", financial_year);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new CmQtrComFrmYearModel
                                {
                                    FinancialYear = reader["financial_year"] != DBNull.Value ? reader["financial_year"].ToString() : null,
                                    QuarterName = reader["quarter_name"] != DBNull.Value ? reader["quarter_name"].ToString() : null,
                                    StartDate = reader["start_date"] != DBNull.Value ? Convert.ToDateTime(reader["start_date"]) : DateTime.MinValue,
                                    EndDate = reader["end_date"] != DBNull.Value ? Convert.ToDateTime(reader["end_date"]) : DateTime.MinValue
                                };

                                result.Add(model);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }

        public List<QuaterlyLabourComplianceModel> GetFilteredReports(string financialYear, string quarter, string status, string zoneCode, string regionCode, string ufcCode)
        {
            var result = new List<QuaterlyLabourComplianceModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    con.Open();

                    //using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_rpt_by_filters(@p_financial_year, @p_quarter, @p_status);", con))
                    using (var cmd = new NpgsqlCommand("SELECT * FROM public.edf_fn_get_cm_qrt_lab_com_frm_rpt_by_filters(@p_financial_year, @p_quarter, @p_status,@p_zone_code, @p_region_code, @p_ufc_code);", con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("@p_financial_year", string.IsNullOrEmpty(financialYear) ? (object)DBNull.Value : financialYear);
                        cmd.Parameters.AddWithValue("@p_quarter", string.IsNullOrEmpty(quarter) ? (object)DBNull.Value : quarter);
                        cmd.Parameters.AddWithValue("@p_status", string.IsNullOrEmpty(status) ? (object)DBNull.Value : status);
                    
                        cmd.Parameters.AddWithValue("@p_zone_code", string.IsNullOrEmpty(zoneCode) ? (object)DBNull.Value : zoneCode);

                        cmd.Parameters.AddWithValue("@p_region_code", string.IsNullOrEmpty(regionCode) ? (object)DBNull.Value : regionCode);

                        cmd.Parameters.AddWithValue("@p_ufc_code", string.IsNullOrEmpty(ufcCode) ? (object)DBNull.Value : ufcCode);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var model = new QuaterlyLabourComplianceModel
                                {
                                    Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    EmployeeCode = reader["employee_code"]?.ToString(),
                                    EmployeeName = reader["employee_name"]?.ToString(),
                                    EmployeeEmail = reader["employee_email"]?.ToString(),
                                    Designation = reader["designation"]?.ToString(),
                                    Department = reader["department"]?.ToString(),
                                    Location = reader["location"]?.ToString(),
                                    //Zone = reader["zone"]?.ToString(),
                                    Zone = reader["ufc"]?.ToString(),

                                    RZone = reader["zone"]?.ToString(),
                                    Region = reader["region"]?.ToString(),
                                    Role = reader["role"]?.ToString(),

                                    //RegionalHeadCode = reader["regional_head_code"]?.ToString(),
                                    //RegionalHeadName = reader["regional_head_name"]?.ToString(),
                                    //ZonalHeadCode = reader["zonal_head_code"]?.ToString(),
                                    //ZonalHeadName = reader["zonal_head_name"]?.ToString(),

                                    //RegionalHeadEmail = reader["regional_head_email"]?.ToString(),
                                    //ZonalHeadEmail = reader["zonal_head_email"]?.ToString(),

                                    SelectedQuarter = reader["quarter"]?.ToString(),
                                    FYYear = reader["fy_year"]?.ToString(),
                                    IsActive = reader["is_active"] != DBNull.Value && Convert.ToBoolean(reader["is_active"]),

                                    rh_is_approve = reader["rh_is_approve"] != DBNull.Value && Convert.ToBoolean(reader["rh_is_approve"]),
                                    hr_is_approve = reader["hr_is_approve"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["hr_is_approve"]),

                                    SubmissionStatus = reader["submission_status"]?.ToString()
                                };

                                result.Add(model);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return result;
        }


        public List<UFCMasterModel> GetUFCListByRegion(string regionCode)
        {
            List<UFCMasterModel> result = new List<UFCMasterModel>();

            try
            {
                using (var con = new NpgsqlConnection(CommonHelper.GetConnectionString))
                {
                    var param = new DynamicParameters();
                    param.Add("p_region_code", regionCode);

                    result = con.Query<UFCMasterModel>(
                        "select * from edf_fn_get_active_ufc_by_region(@p_region_code)",
                        param
                    ).ToList();
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException($"Error in DAL Method: GetUFCListByRegion()", ex);
            }

            return result;
        }


    }
}