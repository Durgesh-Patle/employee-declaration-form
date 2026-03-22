using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class AffirEmpComplianceOblModel
    {
        //public int Id { get; set; }
        public string Employeecode { get; set; }
        public string SlctedOption { get; set; }
        public string PeriodFlag { get; set; }
        public string ElgPeriod { get; set; }
        public DateTime? ActionDate { get; set; }
        public HttpPostedFile files { get; set; }
        //public bool IsActive { get; set; }
        //public string CreatedBy { get; set; }
        //public DateTime CreatedDate { get; set; }
        public List<EmployeeAgreementDetails> AggrementDetails { get; set; }
    }

    //public class EmployeeAffirComplianceOblDetails
    //{

    //}


    public class EmployeeAgreementDetails
    {
        public string Employeecode { get; set; }
        public int SrNoSeq { get; set; }
        public string PersonNameBenfWhoEntAggrement { get; set; }
        public string InstNamePersonWithWhomAggEntered { get; set; }
        public string FileUrl { get; set; }
        public string FileName { get; set; }
        public string AggrementDetail { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class EmployeeEligibility
    {
        public string employee_code { get; set; }
        public string doj { get; set; }
        public string eligibility { get; set; }
        public string elg_flag { get; set; }
        public string elg_period { get; set; }
        public DateTime? action_date_1 { get; set; }
        public string as_on_date { get; set; }
        public string fyflag { get; set; }
    }


    public class AffirComplianceOblAggrList
    {
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string period_flag { get; set; }
        public string elg_period { get; set; }
        public string selected_option { get; set; }
        public string action_date { get; set; }
        public int srno_seq { get; set; }
        public string person_name_ent_aggre { get; set; }
        public string inst_name_person_ent_aggre { get; set; }
        public string filename { get; set; }
        public string aggrementdetails { get; set; }
        public string is_submitted { get; set; }
        public DateTime? created_date { get; set; }
    }
}