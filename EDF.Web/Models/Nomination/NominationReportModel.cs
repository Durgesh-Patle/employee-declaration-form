using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class NominationReportModel
    {
        public int family_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public int employee_id { get; set; }
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string nomination_category_code { get; set; }
        public string nomination_category_name { get; set; }
        // public string nomination_type {  get; set; }
        public string relationship_code { get; set; }
        public string relationship_name { get; set; }
        public double share_of_percentage { get; set; }
        public double old_share_of_percentage { get; set; }
        public double new_share_of_percentage { get; set; }
        public char is_deleted { get; set; }
        public DateTime updated_date { get; set; }
        public DateTime date_of_birth { get; set; }
        public string gender { get; set; }
        public string qualification { get; set; }
        public double annual_income { get; set; }
        public string contact_no { get; set; }
        public string email_id { get; set; }
        public char is_active { get; set; }
        public bool is_dependent { get; set; }
        public bool is_employeed { get; set; }
        public string address { get; set; }
        public string pin_code { get; set; }
        public string old_data { get; set; }
        public string new_data { get; set; }
        public char action { get; set; }
        public int created_by { get; set; }
        public DateTime created_date { get; set; }



    }
}