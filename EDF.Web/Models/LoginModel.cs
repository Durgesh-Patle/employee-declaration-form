using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class LoginModelDetails
    {
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public DateTime? curr_elg_period { get; set; }
        //added by Anisha      
        public long employeeid { get; set; }
        public string DateofBirth { get; set; }

        // added by abhay
        public string email { get; set; }
        public string mobile { get; set; }

        public string department { get; set; }
        public string designation { get; set; }
        public string band { get; set; }

    }
}