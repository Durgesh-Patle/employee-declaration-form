using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models.Form
{
    public class AntiBriberyDecModel
    {

        public string employeecode { get; set; }
        public string employeename { get; set; }


        public string department { get; set; }

        public string designation { get; set; }
       
        public string period_flag { get; set; }
        public string elg_period { get; set; }
        public DateTime? action_date { get; set; }
        public string is_submitted { get; set; }
        public string submission_period { get; set; }
        public DateTime created_date { get; set; }




    }
}