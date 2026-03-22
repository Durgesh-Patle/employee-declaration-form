using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class FormTypeModel
    {
        public int id { get; set; }
        public string form_name { get; set; }
        public string form_code { get; set; }
    }

    public class StatusDropdown
    {
        public int id { get; set; }
        public string status { get; set; }

    }
}