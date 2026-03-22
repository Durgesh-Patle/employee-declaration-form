using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class NonDisclosureFormModel
    {
        //public int Id { get; set; }  // Auto-incremented ID
        public string EmployeeCode { get; set; }  // Employee code, varchar(10)
        public bool Status { get; set; }  // Status, boolean
        public string as_on_date { get; set; }  // As on date, DateTime
        //public DateTime CreatedDate { get; set; }  // Created date, DateTime
        public string CreatedBy { get; set; }  // Created by, varchar(50)
    }

    public class NonDisclosureFormModelRpt
    {
        public string employee_code { get; set; }
        public string employee_name { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
       // public string as_on_date { get; set; }  // As on date, DateTime
        public string created_date1 { get; set; }
        public string asondate { get; set; }
        public string is_submitted { get; set; }
    }
}