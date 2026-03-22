using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Web;

namespace EDF.Web.Models.NISMCertification
{
    public class NismCertificationModel
    {
        public int Id { get; set; }
        public int Cert_Id { get; set; }
        public string Cert_Name { get; set; }
        public string Department_Id { get; set; }
        public string Department_Name { get; set; }
        public string Cert_Type { get; set; }
        public string Cert_Amount { get; set; }
        public bool Is_Active { get; set; }
    }

    public class DepartmentModel
    {
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    public class DepartmentInfo
    {
        public string DepartmentIds { get; set; }
        public string DepartmentNames { get; set; }
    }


    public class CertificationNamesModel
    {
        public int cert_name_id { get; set; }
        public string cert_name { get; set; }
        public string cert_amount { get; set; }
    }
    public class NismCertSaveModel
    {
        public int Id { get; set; }
        public string employee_email { get; set; }
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
        public string sub_department { get; set; }
        public string role { get; set; }
        public DateTime? date_of_appointment { get; set; }
        public DateTime? exitdate { get; set; }
        public string nismtype { get; set; }
        public string certificationnumber { get; set; }
        public DateTime issuedate { get; set; }
        public DateTime validfromdate { get; set; }
        public DateTime tilldate { get; set; }
        public string applyforreimbursement { get; set; }
        public string nismreimbursementtype { get; set; }
        public string nismreimbursementtypeName { get; set; }
        public string certificationamount { get; set; }
        public string reimbursement_amt { get; set; }
        public string certificatepath { get; set; }
        public string certificateName { get; set; }
        public string certificateExtention { get; set; }
        public bool is_active { get; set; }
        public bool? IsApproved { get; set; }
        public bool? is_submitted { get; set; }
        public string Status { get; set; }
        public string reject_reason { get; set; }
        public string existingCertificatePath { get; set; }
        public string existingCertificateName { get; set; }
        public string existingCertificateExtension { get; set; }
        public string lot_name { get; set; }
        public string bacth_name { get; set; }
        public string branch_name { get; set; }
        public string bank_name { get; set; }
        public string ifsc_code { get; set; }
        public string account_no { get; set; }
        // public string status { get; set; }

        // Receipt file properties
        public string receiptpath { get; set; }
        public string receiptName { get; set; }
        public string receiptExtention { get; set; }

        // Existing receipt properties (for edit scenarios)
        public string existingReceiptPath { get; set; }
        public string existingReceiptName { get; set; }
        public string existingReceiptExtension { get; set; }
    }

    public class EmployeesListModel
    {
        public string employeecode { get; set; }
        public string employeename { get; set; }
        public string email { get; set; }
        public string department { get; set; }
        public BigInteger employeeid { get; set; }
        public Boolean is_active { get; set; }
    }
}