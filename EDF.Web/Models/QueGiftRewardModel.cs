using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EDF.Web.Models
{
    public class QueGiftRewardModel
    {
        public string Employeecode { get; set; }
        public string SlctedOption { get; set; }
        public string PeriodFlag { get; set; }
        public string ElgPeriod { get; set; }
        public DateTime? ActionDate { get; set; }
        public List<GiftDetail> giftDetails { get; set; }
    }

    public class GiftDetail
    {
        public string ArnNumber { get; set; }
        public string NameOfDistributor { get; set; }
        public string GiftDesc { get; set; }
        public decimal? GiftAmount { get; set; }
        public string Occasion { get; set; }
        public int SeqNo { get; set; }
    }

    public class QuarterlyDeclGiftDataList
    {
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string band { get; set; }
        public string period_flag { get; set; }
        public string elg_period { get; set; }
        public int seq_no { get; set; }
        public string selected_option { get; set; }
        public string action_date { get; set; }
        public string arn_no { get; set; }
        public string distributor_name { get; set; }
        public string gift_desc { get; set; }
        public string gift_amt { get; set; }
        public string occasion { get; set; }
        public string is_submitted { get; set; }
        public DateTime? created_date { get; set; }
    }



}