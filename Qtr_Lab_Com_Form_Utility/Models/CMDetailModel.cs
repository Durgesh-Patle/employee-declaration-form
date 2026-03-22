using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qtr_Lab_Com_Form_Utility.Models
{
    public class CMDetailModel
    {
        public string CMName { get; set; }
        public string CMEmail { get; set; }
        public string RegionalHeadName { get; set; }
        public string RegionalHeadEmail { get; set; }
        public string ZonalHeadName { get; set; }
        public string ZonalHeadEmail { get; set; }
        public string CurrentFinancialYear { get; set; }
        public string UFCName { get; set; }
        public string Quarter { get; set; }
        public string LastFinancialYear { get; set; }
        public string LastQuarter { get; set; }
        public string NextFormToFill { get; set; }
        public string Status { get; set; }
    }
}
