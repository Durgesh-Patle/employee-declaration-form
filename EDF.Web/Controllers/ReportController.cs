using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    [CustomAuthorize]
    public class ReportController : Controller
    {
        DALReport objDALReports = new DALReport();
        // GET: Report
        public ActionResult Index()
        {
            ViewBag.EmpName = objDALReports.GetSubmittedFormEmpNameByFormcode("");
            ViewBag.band = objDALReports.GetFormDropdownList("Band");
            ViewBag.department = objDALReports.GetFormDropdownList("Department");
            ViewBag.designation = objDALReports.GetFormDropdownList("Designation");
            ViewBag.formType = objDALReports.GetFormTypeDropdown();
            ViewBag.periodFlag = objDALReports.GetElgPerionByFormCode("");
            ViewBag.statusDrp = objDALReports.GetStatusByFormCode("");

            return View();
        }

        public JsonResult GetEmployeeNameByFormCode(string formcode)
        {
            var empName = objDALReports.GetSubmittedFormEmpNameByFormcode(formcode);
            return Json(empName);
        }
        public JsonResult GetElgPerionByFormCode(string formcode)
        {
            var empName = objDALReports.GetElgPerionByFormCode(formcode);
            return Json(empName);
        }
        public JsonResult GetStatusByFormCode(string formcode)
        {
            var empName = objDALReports.GetStatusByFormCode(formcode);
            return Json(empName);
        }

        public ActionResult Form5Rpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<RelationDetails> lstRelativeDetails = new List<RelationDetails>();
            List<RelationDetails> lstReport = objDALReports.GetFormFiveReport(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);
            ViewBag.EmpName = objDALReports.GetEmpNameDropdown();
            ViewBag.band = objDALReports.GetFormDropdownList("Band");
            ViewBag.department = objDALReports.GetFormDropdownList("Department");
            ViewBag.designation = objDALReports.GetFormDropdownList("Designation");
            ViewBag.lstnotapplicable = objDALReports.GetApplicableDropdown();
            ViewBag.lstperiodflagfor5 = objDALReports.GetPeriodFlagDropdownfor5();

            if (Request.IsAjaxRequest())
            {
                return Json(lstReport, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return View(lstReport);
            }
        }


        public ActionResult ExportToExcel(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {

            List<RelationDetails> lstReport = objDALReports.GetFormFiveReport(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Form5Report");

                // Add heading
                ws.Cells["A1:K1"].Merge = true;
                ws.Cells["A1"].Value = "Form5 Report";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                // Add headers            
                ws.Cells["A2:K2"].Style.Font.Bold = true;
                ws.Cells["A2:K2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                ws.Cells["A2:K2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A2:K2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells["A2:K2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A2"].Value = "Employee Code";
                ws.Cells["B2"].Value = "Employee Name";
                ws.Cells["C2"].Value = "Period";
                ws.Cells["D2"].Value = "Relationship With Employee";
                ws.Cells["E2"].Value = "Name Of Relative";
                ws.Cells["F2"].Value = "Nature Of Engagement";
                ws.Cells["G2"].Value = "Institution/Firm with Relative is associated";
                ws.Cells["H2"].Value = "Names of Mutual Funds/AMCs";
                ws.Cells["I2"].Value = "Designation/Agency/ARN Code etc";
                ws.Cells["J2"].Value = "Place Of Posting/Operation";
                ws.Cells["K2"].Value = "Action Date";
                // Add data
                int row = 3;
                foreach (var item in lstReport)
                {
                    ws.Cells["A" + row].Value = item.employeecode;
                    ws.Cells["B" + row].Value = item.employeename;
                    ws.Cells["C" + row].Value = item.quarter;
                    ws.Cells["D" + row].Value = item.relationshipEmployee;
                    ws.Cells["E" + row].Value = item.relativeName;
                    ws.Cells["F" + row].Value = item.natureOfEngagement;
                    ws.Cells["G" + row].Value = item.firmsAssociated;
                    ws.Cells["H" + row].Value = item.mutualfundName;
                    ws.Cells["I" + row].Value = item.relativeDesignation;
                    ws.Cells["J" + row].Value = item.placeOfPosting;
                    ws.Cells["K" + row].Value = item.actionDate;
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                byte[] excelBytes = excelPackage.GetAsByteArray();

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Form5Report.xlsx");
            }
        }


        public ActionResult Form2ARpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<PropertyDetails> lstpropReport = objDALReports.GetFormTwoReport(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);
            ViewBag.EmpName = objDALReports.GetEmpNamefor2ADropdown();
            ViewBag.band = objDALReports.GetFormDropdownList("Band");
            ViewBag.department = objDALReports.GetFormDropdownList("Department");
            ViewBag.designation = objDALReports.GetFormDropdownList("Designation");
            ViewBag.lstapplicable = objDALReports.GetApplicableDropdownfor2A();
            ViewBag.lstperiodflag = objDALReports.GetPeriodFlagDropdownfor2A();

            if (Request.IsAjaxRequest())
            {
                return Json(lstpropReport, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return View(lstpropReport);
            }
        }


        public ActionResult ExportToExcel2ARpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, bool? is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {

            List<PropertyDetails> lstpropReport = objDALReports.GetFormTwoReport(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Form2AReport");

                // Add heading
                ws.Cells["A1:X1"].Merge = true;
                ws.Cells["A1"].Value = "Form2A Report";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                // Add headers            
                ws.Cells["A2:X2"].Style.Font.Bold = true;
                ws.Cells["A2:X2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                ws.Cells["A2:X2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A2:X2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells["A2:X2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A2"].Value = "Employee Code";
                ws.Cells["B2"].Value = "Employee Name";
                ws.Cells["C2"].Value = "Nature of Property";
                ws.Cells["D2"].Value = "Present Market Value";
                ws.Cells["E2"].Value = "Property Owned By";
                ws.Cells["F2"].Value = "Name Of Spouse";
                ws.Cells["G2"].Value = "Nature of Acuisition";
                ws.Cells["H2"].Value = "Date of Acuisition";
                ws.Cells["I2"].Value = "Country";
                ws.Cells["J2"].Value = "State";
                ws.Cells["K2"].Value = "City";
                ws.Cells["L2"].Value = "Pin Code";
                ws.Cells["M2"].Value = "Street Address";
                ws.Cells["N2"].Value = "Acquired Name";
                ws.Cells["O2"].Value = "Acquired Address";
                ws.Cells["P2"].Value = "House Loan";
                ws.Cells["Q2"].Value = "PF Loan";
                ws.Cells["R2"].Value = "Saving";
                ws.Cells["S2"].Value = "Others";
                ws.Cells["T2"].Value = "Total";
                ws.Cells["U2"].Value = "Annual Income Property";
                ws.Cells["V2"].Value = "Remarks";
                ws.Cells["W2"].Value = "Action Date";
                ws.Cells["X2"].Value = "As On Date";
                // Add data
                int row = 3;
                foreach (var item in lstpropReport)
                {
                    ws.Cells["A" + row].Value = item.employeecode;
                    ws.Cells["B" + row].Value = item.employeename;
                    ws.Cells["C" + row].Value = item.natureOfProperty;
                    ws.Cells["D" + row].Value = item.presentMarketValue;
                    ws.Cells["E" + row].Value = item.propertyOwnedBy;
                    ws.Cells["F" + row].Value = item.nameOfSpouse;
                    ws.Cells["G" + row].Value = item.natureOfAcuisition;
                    ws.Cells["H" + row].Value = item.dateOfAcuisition;
                    ws.Cells["I" + row].Value = item.country;
                    ws.Cells["J" + row].Value = item.state;
                    ws.Cells["K" + row].Value = item.city;
                    ws.Cells["L" + row].Value = item.pinCode;
                    ws.Cells["M" + row].Value = item.streetAddress;
                    ws.Cells["N" + row].Value = item.acquiredName;
                    ws.Cells["O" + row].Value = item.acquiredAddress;
                    ws.Cells["P" + row].Value = item.housingLoan;
                    ws.Cells["Q" + row].Value = item.pfLoan;
                    ws.Cells["R" + row].Value = item.saving;
                    ws.Cells["S" + row].Value = item.others;
                    ws.Cells["T" + row].Value = item.total;
                    ws.Cells["U" + row].Value = item.annualIncomeFromProperty;
                    ws.Cells["V" + row].Value = item.remarks;
                    ws.Cells["W" + row].Value = item.created_date2;
                    ws.Cells["X" + row].Value = item.actionDate2;
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                byte[] excelBytes = excelPackage.GetAsByteArray();

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Form5Report.xlsx");
            }
        }

        public ActionResult NonObligationAgreementRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetNonDisclosureFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);
            ViewBag.EmpName = objDALReports.GetEmpNameforNonDisclosureForm();
            ViewBag.band = objDALReports.GetFormDropdownList("Band");
            ViewBag.department = objDALReports.GetFormDropdownList("Department");
            ViewBag.designation = objDALReports.GetFormDropdownList("Designation");
            ViewBag.lstapplicable = objDALReports.GetApplicableDropdownfor2A();
            //ViewBag.lstperiodflag = objDALReports.GetPeriodFlagDropdownfor2A();

            if (Request.IsAjaxRequest())
            {
                return Json(lstpropReport, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return View(lstpropReport);
            }
        }

        public ActionResult ExportToExcelNonDisRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {

            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetNonDisclosureFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Non_DisclosureOblAgreementReport");

                // Add heading
                ws.Cells["A1:F1"].Merge = true;
                ws.Cells["A1"].Value = "Non-Disclosure Obligation Agreement Report";
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 16;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                // Add headers            
                ws.Cells["A2:F2"].Style.Font.Bold = true;
                ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A2"].Value = "Employee Code";
                ws.Cells["B2"].Value = "Employee Name";
                ws.Cells["C2"].Value = "Designation";
                ws.Cells["D2"].Value = "Department";
                ws.Cells["E2"].Value = "Submitted Date&Time";
                ws.Cells["F2"].Value = "Is Submitted";

                // Add data
                int row = 3;
                foreach (var item in lstpropReport)
                {
                    ws.Cells["A" + row].Value = item.employee_code;
                    ws.Cells["B" + row].Value = item.employee_name;
                    ws.Cells["C" + row].Value = item.designation;
                    ws.Cells["D" + row].Value = item.department;
                    ws.Cells["E" + row].Value = item.created_date1;
                    ws.Cells["F" + row].Value = item.is_submitted;
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                byte[] excelBytes = excelPackage.GetAsByteArray();

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "NonDisclosureOblAgreementReport.xlsx");
            }
        }

        public ActionResult _Form5Report(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_period_flag, string search_band, string departmentSearch, string designationSearch, int is_search_not_applicable)
        {

            List<RelationDetails> lstRelativeDetails = new List<RelationDetails>();
            List<RelationDetails> lstReport = objDALReports.GetFormFiveReport_new(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);

            return PartialView("_Form5Report", lstReport);
        }

        public ActionResult _Form2AReport(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, int is_search_not_applicable, string search_period_flag, string search_band, string departmentSearch, string designationSearch)
        {
            List<PropertyDetails> lstpropReport = objDALReports.GetFormTwoReport_new(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);
            return PartialView("_Form2AReport", lstpropReport);
        }

        public ActionResult _NonDisclosureReport(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetNonDisclosureFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }

        public ActionResult _AntiFrdDecFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiFrdDecFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _AffConCftFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAffConCftFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }

        public ActionResult _AnnDecConIntFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAnnDecConFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _AntiBriberyDecFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiBriberyDecFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _CodeOfEthicsFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetCodeOfEthicsFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }

        public ActionResult _ConOfIntHODFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetConOfIntHODFFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _AntiBriberyDecHODFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiBriberyDecHODFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _AntiFrdDecHODFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_submitted = 0)
        {
            List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiFrdDecHODFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

            return PartialView("_NonDisclosureReport", lstpropReport);
        }
        public ActionResult _AffirCompOblRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_period_flag, string search_band, string departmentSearch, string designationSearch, int p_status = 0)
        {
            List<AffirComplianceOblAggrList> lstpropReport = objDALReports.GetAffirComplianceOblRpt(employeeCodeSearch, from_date, to_date, search_period_flag, search_band, departmentSearch, designationSearch, p_status);
            return PartialView("_AffirCompOblRpt", lstpropReport);
        }

        public ActionResult _QtrlyDeclFormRpt(string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_period_flag, string search_band, string departmentSearch, string designationSearch, int p_status = 0)
        {
            List<QuarterlyDeclGiftDataList> lstpropReport = objDALReports.GetQtrlyDecGiftRpt(employeeCodeSearch, from_date, to_date, search_period_flag, search_band, departmentSearch, designationSearch, p_status);

            return PartialView("_QtrlyDeclFormRpt", lstpropReport);
        }

        public ActionResult ReportExportToExcel(string report_type, string employeeCodeSearch, DateTime? from_date, DateTime? to_date, string search_band, string departmentSearch, string designationSearch, int is_search_not_applicable, string search_period_flag, int is_submitted = 0)
        {
            string WorkbookName = "";
            byte[] excelBytes = null;
            if (report_type == "#NDOA#")
            {
                WorkbookName = "NonDisclosureOblAgreementReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetNonDisclosureFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Non_DisclosureOblAgreementReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Non-Disclosure Obligation Agreement Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#ADUAFP#")
            {
                WorkbookName = "AnnualDeclarationunderAnti-FraudPolicyReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiFrdDecFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("AnnualDeclarationunderAnti-FraudPolicyReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Annual Declaration under Anti-Fraud Policy Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#ACTACRG#")
            {
                WorkbookName = "AffirmationComplianceToTheAML&CFTRules/GuidelinesReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAffConCftFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("AffirmationComplianceToTheAML&CFTRules/GuidelinesReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Affirmation of Compliance to the AML & CFT Rules/Guidelines Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#ADUCOI#")
            {
                WorkbookName = "AnnualDeclarationUnderConflictsOfInterestReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAnnDecConFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("AnnualDeclarationUnderConflictsOfInterestReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Annual Declaration under Conflicts of Interest Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#ABDER#")
            {
                WorkbookName = "Anti-BriberyDeclarationReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAnnDecConFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Anti-BriberyDeclarationReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Anti-Bribery Declaration Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#COER#")
            {
                WorkbookName = "CodeOfEthicsReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetCodeOfEthicsFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("CodeOfEthicsReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Code Of Ethics Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#HODF#")
            {
                WorkbookName = "ConflictOfInterestFormHodReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetConOfIntHODFFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("ConflictOfInterestFormHodReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Conflict Of Interest Form Hod Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#ABDHR#")
            {
                WorkbookName = "Anti-BriberyDeclarationFormHodReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiBriberyDecHODFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Anti-BriberyDeclarationFormHodReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Anti-Bribery Declaration Hod Form Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#AFDHR#")
            {
                WorkbookName = "Anti-FraudDeclarationHODFormHodReport";

                List<NonDisclosureFormModelRpt> lstpropReport = objDALReports.GetAntiFrdDecHODFormRpt(employeeCodeSearch, from_date, to_date, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Anti-FraudDeclarationHODFormHodReport");

                    // Add heading
                    ws.Cells["A1:F1"].Merge = true;
                    ws.Cells["A1"].Value = "Anti-Fraud Declaration Hod Form Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:F2"].Style.Font.Bold = true;
                    ws.Cells["A2:F2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:F2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:F2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:F2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Submitted Date&Time";
                    ws.Cells["F2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employee_code;
                        ws.Cells["B" + row].Value = item.employee_name;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.created_date1;
                        ws.Cells["F" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#FORM5#")
            {
                WorkbookName = "Form5Report";

                List<RelationDetails> lstReport = objDALReports.GetFormFiveReport_new(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Form5Report");

                    // Add heading
                    ws.Cells["A1:K1"].Merge = true;
                    ws.Cells["A1"].Value = "Form5 Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:K2"].Style.Font.Bold = true;
                    ws.Cells["A2:K2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:K2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:K2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:K2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Period";
                    ws.Cells["D2"].Value = "Relationship With Employee";
                    ws.Cells["E2"].Value = "Name Of Relative";
                    ws.Cells["F2"].Value = "Nature Of Engagement";
                    ws.Cells["G2"].Value = "Institution/Firm with Relative is associated";
                    ws.Cells["H2"].Value = "Names of Mutual Funds/AMCs";
                    ws.Cells["I2"].Value = "Designation/Agency/ARN Code etc";
                    ws.Cells["J2"].Value = "Place Of Posting/Operation";
                    ws.Cells["K2"].Value = "Action Date";
                    // Add data
                    int row = 3;
                    foreach (var item in lstReport)
                    {
                        ws.Cells["A" + row].Value = item.employeecode;
                        ws.Cells["B" + row].Value = item.employeename;
                        ws.Cells["C" + row].Value = item.quarter;
                        ws.Cells["D" + row].Value = item.relationshipEmployee;
                        ws.Cells["E" + row].Value = item.relativeName;
                        ws.Cells["F" + row].Value = item.natureOfEngagement;
                        ws.Cells["G" + row].Value = item.firmsAssociated;
                        ws.Cells["H" + row].Value = item.mutualfundName;
                        ws.Cells["I" + row].Value = item.relativeDesignation;
                        ws.Cells["J" + row].Value = item.placeOfPosting;
                        ws.Cells["K" + row].Value = item.actionDate;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }

            }

            else if (report_type == "#FORM2A#")
            {
                List<PropertyDetails> lstpropReport = objDALReports.GetFormTwoReport_new(employeeCodeSearch, from_date, to_date, is_search_not_applicable, search_period_flag, search_band, departmentSearch, designationSearch);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Form2AReport");

                    // Add heading
                    ws.Cells["A1:X1"].Merge = true;
                    ws.Cells["A1"].Value = "Form2A Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:X2"].Style.Font.Bold = true;
                    ws.Cells["A2:X2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:X2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:X2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:X2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Nature of Property";
                    ws.Cells["D2"].Value = "Present Market Value";
                    ws.Cells["E2"].Value = "Property Owned By";
                    ws.Cells["F2"].Value = "Name Of Spouse";
                    ws.Cells["G2"].Value = "Nature of Acuisition";
                    ws.Cells["H2"].Value = "Date of Acuisition";
                    ws.Cells["I2"].Value = "Country";
                    ws.Cells["J2"].Value = "State";
                    ws.Cells["K2"].Value = "City";
                    ws.Cells["L2"].Value = "Pin Code";
                    ws.Cells["M2"].Value = "Street Address";
                    ws.Cells["N2"].Value = "Acquired Name";
                    ws.Cells["O2"].Value = "Acquired Address";
                    ws.Cells["P2"].Value = "House Loan";
                    ws.Cells["Q2"].Value = "PF Loan";
                    ws.Cells["R2"].Value = "Saving";
                    ws.Cells["S2"].Value = "Others";
                    ws.Cells["T2"].Value = "Total";
                    ws.Cells["U2"].Value = "Annual Income Property";
                    ws.Cells["V2"].Value = "Remarks";
                    ws.Cells["W2"].Value = "Action Date";
                    ws.Cells["X2"].Value = "As On Date";
                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employeecode;
                        ws.Cells["B" + row].Value = item.employeename;
                        ws.Cells["C" + row].Value = item.natureOfProperty;
                        ws.Cells["D" + row].Value = item.presentMarketValue;
                        ws.Cells["E" + row].Value = item.propertyOwnedBy;
                        ws.Cells["F" + row].Value = item.nameOfSpouse;
                        ws.Cells["G" + row].Value = item.natureOfAcuisition;
                        ws.Cells["H" + row].Value = item.dateOfAcuisition;
                        ws.Cells["I" + row].Value = item.country;
                        ws.Cells["J" + row].Value = item.state;
                        ws.Cells["K" + row].Value = item.city;
                        ws.Cells["L" + row].Value = item.pinCode;
                        ws.Cells["M" + row].Value = item.streetAddress;
                        ws.Cells["N" + row].Value = item.acquiredName;
                        ws.Cells["O" + row].Value = item.acquiredAddress;
                        ws.Cells["P" + row].Value = item.housingLoan;
                        ws.Cells["Q" + row].Value = item.pfLoan;
                        ws.Cells["R" + row].Value = item.saving;
                        ws.Cells["S" + row].Value = item.others;
                        ws.Cells["T" + row].Value = item.total;
                        ws.Cells["U" + row].Value = item.annualIncomeFromProperty;
                        ws.Cells["V" + row].Value = item.remarks;
                        ws.Cells["W" + row].Value = item.created_date2;
                        ws.Cells["X" + row].Value = item.actionDate2;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();


                    WorkbookName = "Form2AReport";

                }

            }

            else if (report_type == "#AFCOBLA#")
            {
                WorkbookName = "AffirmationComplianceObligationAggrementReport";

                List<AffirComplianceOblAggrList> lstpropReport = objDALReports.GetAffirComplianceOblRpt(employeeCodeSearch, from_date, to_date, search_period_flag, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("ComplianceObligationAggrementReport");

                    // Add heading
                    ws.Cells["A1:H1"].Merge = true;
                    ws.Cells["A1"].Value = "Affirmation Compliance Obligation Agreement Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:H2"].Style.Font.Bold = true;
                    ws.Cells["A2:H2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:H2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:H2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:H2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Submission Period";
                    ws.Cells["D2"].Value = "Selected Option";
                    ws.Cells["E2"].Value = "Person/Beneficiary Name who entered into the agreement";
                    ws.Cells["F2"].Value = "Institution/Person Name with whom the agreement has been entered";
                    ws.Cells["G2"].Value = "Details of the agreement";
                    ws.Cells["H2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employeecode;
                        ws.Cells["B" + row].Value = item.employeename;
                        ws.Cells["C" + row].Value = item.period_flag + "(" + item.elg_period + ")";
                        ws.Cells["D" + row].Value = item.selected_option;
                        ws.Cells["E" + row].Value = item.person_name_ent_aggre;
                        ws.Cells["F" + row].Value = item.inst_name_person_ent_aggre;
                        ws.Cells["G" + row].Value = item.aggrementdetails;
                        ws.Cells["H" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }

            else if (report_type == "#QDGRF#")
            {
                WorkbookName = "Quarterly Declaration Gift/Reward";

                List<QuarterlyDeclGiftDataList> lstpropReport = objDALReports.GetQtrlyDecGiftRpt(employeeCodeSearch, from_date, to_date, search_period_flag, search_band, departmentSearch, designationSearch, is_submitted);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Quarterly Decl Gift/Rewd");

                    // Add heading
                    ws.Cells["A1:L1"].Merge = true;
                    ws.Cells["A1"].Value = "Quarterly Declaration Gift/Reward Report";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align heading

                    // Add headers            
                    ws.Cells["A2:L2"].Style.Font.Bold = true;
                    ws.Cells["A2:L2"].Style.Font.Color.SetColor(System.Drawing.Color.Blue);
                    ws.Cells["A2:L2"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells["A2:L2"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    ws.Cells["A2:L2"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells["A2"].Value = "Employee Code";
                    ws.Cells["B2"].Value = "Employee Name";
                    ws.Cells["C2"].Value = "Designation";
                    ws.Cells["D2"].Value = "Department";
                    ws.Cells["E2"].Value = "Band";
                    ws.Cells["F2"].Value = "Submission Period";
                    ws.Cells["G2"].Value = "Selected Option";
                    ws.Cells["H2"].Value = "Arn Number";
                    ws.Cells["I2"].Value = "Name of MFD/ Distributor";
                    ws.Cells["J2"].Value = "Description of Gift/ Reward";
                    ws.Cells["K2"].Value = "Amount of Gift/ Reward";
                    ws.Cells["L2"].Value = "Is Submitted";

                    // Add data
                    int row = 3;
                    foreach (var item in lstpropReport)
                    {
                        ws.Cells["A" + row].Value = item.employeecode;
                        ws.Cells["B" + row].Value = item.employeename;
                        ws.Cells["C" + row].Value = item.designation;
                        ws.Cells["D" + row].Value = item.department;
                        ws.Cells["E" + row].Value = item.band;
                        ws.Cells["F" + row].Value = item.period_flag + "(" + item.elg_period + ")";
                        ws.Cells["G" + row].Value = item.selected_option;
                        ws.Cells["H" + row].Value = item.arn_no;
                        ws.Cells["I" + row].Value = item.distributor_name;
                        ws.Cells["J" + row].Value = item.gift_desc;
                        ws.Cells["K" + row].Value = item.gift_amt;
                        ws.Cells["L" + row].Value = item.is_submitted;
                        row++;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    excelBytes = excelPackage.GetAsByteArray();

                }
            }


            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", WorkbookName + ".xlsx");
        }
    }
}