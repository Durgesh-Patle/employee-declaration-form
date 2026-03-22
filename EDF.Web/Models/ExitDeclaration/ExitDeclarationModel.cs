using System;
using System.Collections.Generic;
using static EDF.Web.Models.ExitDeclaration.ExitDeclarationModel;

namespace EDF.Web.Models.ExitDeclaration
{
    public class ExitDeclarationModel
    {
        public int Id { get; set; }
        public int SeparationId { get; set; }
        public string SeparationType { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsMandatory { get; set; }
        public List<FieldDetail> Fields { get; set; } = new List<FieldDetail>();      
      
    }
    public class FieldOption
    {
        public int OptionId { get; set; }
        public string OptionName { get; set; }
        public string OptionValue { get; set; }
        public bool IsMandatory { get; set; }
        public List<SubField> SubFields { get; set; } = new List<SubField>();
        // public List<FieldDetail> Sub_Field { get; set; } = new List<FieldDetail>();
    }

    public class SubField
    {
        public int SubFieldId { get; set; }
        public string SubFieldName { get; set; }
        public string SubFieldType { get; set; }
        public string SubFieldValue { get; set; }
        public int SubFieldTypeId { get; set; }
        public bool IsMandatory { get; set; }
    }

    public class FieldDetail
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string FieldTypeName { get; set; }
        public int sort_order { get; set; }
        public int SortOrder { get; set; }
        public int FieldId { get; set; }
        public string FieldName { get; set; }
        public int FieldTypeId { get; set; }
        public string FieldType { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsActive { get; set; }
        public List<FieldOption> Options { get; set; } = new List<FieldOption>();
        public string FieldValue { get;  set; }
    }

   
    public class ExitDeclarationFormVM
    {
        public int id { get; set; }
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string employee_email { get; set; }
        public string designation { get; set; }
        public string role { get; set; }
        public string department { get; set; }
        public string sub_department { get; set; }
        public string last_place_of_posting { get; set; }
        public DateTime? date_of_appointment { get; set; }
        public DateTime? exitdate { get; set; }
        public string mobile_no { get; set; }
        public string alternate_contact_no { get; set; }
        public string personal_email_id { get; set; }
        public string permanent_address { get; set; }
        public string current_address { get; set; }
        public DateTime? date_of_relieving { get; set; }
        public string DateOfRelieving { get; set; }
        public string total_period_of_service { get; set; }
        public int separation_id { get; set; }
        public string separation_type { get; set; }
        public string created_by { get; set; }
        public bool is_save_for_later { get; set; }
        public bool? IsApproved { get; set; }
        public bool is_demise { get; set; }
        public DateTime created_date { get; set; }
        public string rejected_by { get; set; }
        public DateTime rejected_date { get; set; }

        public List<ModuleModel> Modules { get; set; }
        //public List<FieldDetail> Fields { get; set; }
        public List<NominationDetail> NominationDetails { get; set; }
        //public string assignment_level { get; set; }
        //public string level_code { get; set; }
        //public string role_type { get; set; }

        //public string ZonalHeadCode { get; set; }
        //public string ZonalHeadName { get; set; }
        //public string RegionHeadCode { get; set; }
        //public string RegionHeadName { get; set; }
    }

    public class NominationDetail
    {
        public string DependentName { get; set; }
        public string Date_of_birth { get; set; }
        public string Gender { get; set; }
        public string Relation { get; set; }
        public int Age { get; set; }
        public string PreExistingDisease { get; set; }
    }

    public class ModuleModel
    {
        public int module_id { get; set; }
        public string module_name { get; set; }
        public List<FieldDetail> Fields { get; set; }
    }

   
}