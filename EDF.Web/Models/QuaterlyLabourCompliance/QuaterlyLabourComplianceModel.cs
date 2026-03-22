using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using Newtonsoft.Json.Linq;

namespace EDF.Web.Models.QuaterlyLabourCompliance
{
    public class CmQtrComFrmYearModel
    {
        public string FinancialYear { get; set; }
        public string QuarterName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class QuaterlyLabourComplianceModel
    {
        public int Id { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Location { get; set; }
        public string Zone { get; set; }
        public string RZone { get; set; }
        public string Region { get; set; }
        public string Role { get; set; }

        public string RegionalHeadCode { get; set; }
        public string RegionalHeadName { get; set; }
        public string ZonalHeadCode { get; set; }
        public string ZonalHeadName { get; set; }

        public string SelectedQuarter { get; set; }
        public string FYYear { get; set; }
        public string FormData { get; set; }  //      JSON Form Data

        public string SNECertificateFilePath { get; set; }
        public string ExemptionCertificateFilePath { get; set; }
        public string POSHFlyerImagePath { get; set; }
        public string ChildLabourFlyerPath { get; set; }
        public string GratuityNoticePath { get; set; }

        public bool IsActive { get; set; } 
        public bool? rh_is_approve { get; set; } 
        public string rh_rejected_remarks { get; set; }  
        public bool? hr_is_approve { get; set; } 
        public string hr_rejected_remarks { get; set; }  
        public bool? zh_is_approve { get; set; } 
        public string zh_rejected_remarks { get; set; }  
        public string SubmissionStatus { get; set; }  
        public string RecordSource { get; set; }  
       
    }
    public class ActModel
    {
        public string act_name { get; set; }
        public Dictionary<string, object> form_data { get; set; }
    }

    public class ZoneMasterModel
    {
        public int zone_id { get; set; }
        public string zone_code { get; set; }
        public string zone_name { get; set; }
        public Boolean is_active { get; set; }
    }
    public class RegionMasterModel
    {
        public int Id { get; set; }
        public string Zone_Code { get; set; }
        public string Region_Code { get; set; }
        public string Region_Name { get; set; }
        public Boolean is_active { get; set; }
    }

    public class UFCMasterModel
    {
        public int Id { get; set; }
        public string zone_code { get; set; }
        public string region_code { get; set; }
        public string ufc_name { get; set; }
        public string ufc_code { get; set; }
        public Boolean is_active { get; set; }
    }

    public class EmployeeMaster
    {
        //public int Id { get; set; }
        public string employeecode { get; set; }
        public string employeename { get; set; }

    }

    public class LocationMaster
    {
        public string code { get; set; }
        public string name { get; set; }
    }

    public class LocationAssignmentModel
    {
        public int id { get; set; }
        public string employeecode { get; set; }
        public string assignment_level { get; set; }
        public string level_code { get; set; }
        public string role_type { get; set; }
        public DateTime? effective_from { get; set; }
        public DateTime? effective_to { get; set; }
        public string assigned_by { get; set; }
        public DateTime? assigned_date { get; set; }
        public string updated_by { get; set; }
        public DateTime? updated_date { get; set; }
        public bool is_active { get; set; }

    }

    public class QtrLabCompFormCMModel
    {
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string employee_email { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string sub_department { get; set; }
        public string last_place_of_posting { get; set; }
        public DateTime? date_of_appointment { get; set; }
        public string assignment_level { get; set; }
        public string level_code { get; set; }
        public string role_type { get; set; }
        public string ZonalHeadCode { get; set; }
        public string ZonalHeadName { get; set; }
        public string RegionHeadCode { get; set; }
        public string RegionHeadName { get; set; }
    }


}