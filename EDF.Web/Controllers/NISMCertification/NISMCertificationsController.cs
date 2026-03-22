using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DocumentFormat.OpenXml.VariantTypes;
using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.DataAccessLayer.NISMCertification;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using EDF.Web.Models.NISMCertification;
using EDF.Web.Models.Nomination;

namespace EDF.Web.Controllers.NISMCertification
{
    public class NISMCertificationsController : Controller
    {
        // GET: NISMCertifications
        DALNISMCertification objnism = new DALNISMCertification();
        DALUndertakingForm objForm = new DALUndertakingForm();


        #region Employee Mannage Which Employee Are elgiable for Nism Certification
        public ActionResult NISMCertificationEmployeeList()
        {
            ViewBag.NISMCertNames = objnism.GetActiveNISMCertNames();
            return View();
        }

        [HttpGet]
        public ActionResult _GetNismCertNameByEmp(string certName)
        {
            var res = objnism.GetEmployeeList(certName);
            return PartialView("_GetNismCertNameByEmp", res);
        }
        #endregion

        [HttpPost]
        public JsonResult NismCertNtElgEmployee(string certName, string employeeCode, Boolean IsActive)
        {
            var res = objnism.SaveNismCertNtElgEmployee(certName, employeeCode, IsActive);
            return Json(res);
        }

        #region Admin Name creation
        public ActionResult NISMCertificationNamesList()
        {
            var list = objnism.GetAllCertificationNames();
            return View(list);
        }

        public ActionResult NismCertNamesCreation()
        {
            ViewBag.Departments = objnism.GetDepartmentList();

            return View();
        }

        //[HttpPost]
        //public JsonResult SaveNismCertName(string certification_name)
        //{
        //    var res = objnism.SaveNismCertificationName(certification_name);
        //    return Json(res);
        //}
        [HttpPost]
        public JsonResult SaveNismCertName(string certification_name, string department_ids, string department_names)
        {
            var res = objnism.SaveNismCertificationName(certification_name, department_ids, department_names);
            return Json(res);
        }

        [HttpPost]
        public JsonResult ToggleActiveNismNames(int id, bool IsActive)
        {
            var res = objnism.IsActiveNismNames(id, IsActive);
            return Json(new { Status = res.Status });
        }

        #endregion

        #region Admin Certificate Type 

        public ActionResult NISMCertificationsList()
        {
            var res = objnism.NISMCertificationsFormsList(null);
            return View(res);
        }

        public ActionResult Index()
        {
            ViewBag.NISMCertNames = objnism.GetActiveNISMCertNames();
            //ViewBag.Departments = objnism.GetDepartmentList();
            return View();
        }

        [HttpGet]
        public JsonResult GetDepartmentByCert(int certId)
        {
            var dept = objnism.GetDepartmentByCert(certId);
            return Json(new
            {
                DepartmentIds = dept.DepartmentIds,
                DepartmentNames = dept.DepartmentNames
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SaveNismCertification(NismCertificationModel model)
        {
            var res = objnism.SaveNismCertificationForm(model);
            return Json(res);
        }

        [HttpPost]
        public JsonResult ToggleActive(int id, bool IsActive)
        {
            var res = objnism.CertificationIsActive(id, IsActive);
            return Json(new { Status = res.Status });
        }

        public ActionResult UpdateNismCertification(int id)
        {
            ViewBag.NISMCertNames = objnism.GetActiveNISMCertNames();
            var res = objnism.NISMCertificationsFormsList(id).FirstOrDefault();
            ViewBag.Departments = objnism.GetDepartmentList();
            return View(res);
        }

        [HttpPost]
        public JsonResult UpdateNismCertificationPost(NismCertificationModel model)
        {
            var res = objnism.UpdateNismCertificationForm(model);
            return Json(res);
        }


        #endregion

        #region Employee Certificate Submission

        [HttpGet]
        public JsonResult GetCertDropDownValues(string department)
        {
            var res = objnism.GetNismCertDropDownValues(department);
            return Json(new { success = true, data = res }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateIssueDate(string empCode, string nismType, DateTime issueDate)
        {
            var validationResult = objnism.ValidateIssueDate(empCode, nismType, issueDate);

            return Json(new
            {
                success = validationResult.Status,
                message = validationResult.Message
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult NISMCertSubmissionForm(string nismType = null)
        {
            string empcode = UserManager.User.employeecode;
            var empdetails = objForm.GetEmployeeDetailsAutofilled(empcode).FirstOrDefault();

            // Initialize variables
            bool recordExists = false;
            string renewalMessage = "";
            string certStatus = "";
            bool allowForm = false;
            bool showReimbursement = false;
            ViewBag.SelectedCert = nismType;
            // Run logic only if a certification type is selected
            //if (!string.IsNullOrEmpty(nismType))
            //{
            recordExists = objnism.CheckNISMCertRecordExists(empcode, nismType);
            renewalMessage = objnism.GetNismCertStatusMessage(empcode, nismType);
            certStatus = objnism.GetLatestCertificateStatus(empcode, nismType);

            // Business rules
            if (!recordExists || certStatus == "Rejected")
            {
                allowForm = true;
            }
            else if (certStatus == "RenewalRejected" ||
                     (!string.IsNullOrEmpty(renewalMessage) && renewalMessage.Contains("eligible to apply for renewal")))
            {
                allowForm = true;
                showReimbursement = true;
            }
            else
            {
                allowForm = false;
            }
            //}
            //else
            //{
            //    // If no certification selected yet
            //    renewalMessage = "Please select a certification type to proceed.";
            //}

            // Pass values to view
            ViewBag.RecordExists = recordExists;
            ViewBag.AllowForm = allowForm;
            ViewBag.ShowReimbursement = showReimbursement;
            ViewBag.RenewalMessage = renewalMessage;
            ViewBag.CertStatus = certStatus;
            ViewBag.SelectedCert = nismType;

            return View(empdetails);
        }


        //public ActionResult NISMCertSubmissionForm()
        //{
        //    string empcode = UserManager.User.employeecode;
        //    var empdetails = objForm.GetEmployeeDetailsAutofilled(empcode).FirstOrDefault();

        //    bool recordExists = objnism.CheckNISMCertRecordExists(empcode);
        //    string renewalMessage = objnism.GetNismCertStatusMessage(empcode);
        //    string certStatus = objnism.GetLatestCertificateStatus(empcode); // Approved, Rejected, Pending, RenewalRejected

        //    bool allowForm = false;
        //    bool showReimbursement = false;

        //    if (!recordExists)
        //    {
        //        allowForm = true; 
        //    }
        //    else if (certStatus == "Rejected")
        //    {
        //        allowForm = true; 
        //    }
        //    else if (certStatus == "RenewalRejected")
        //    {
        //        allowForm = true; 
        //        showReimbursement = true;
        //    }
        //    else if (renewalMessage.Contains("eligible to apply for renewal"))
        //    {
        //        allowForm = true;
        //        showReimbursement = true;
        //    }
        //    else
        //    {
        //        allowForm = false; 
        //    }

        //    ViewBag.RecordExists = recordExists;
        //    ViewBag.AllowForm = allowForm;
        //    ViewBag.ShowReimbursement = showReimbursement;
        //    ViewBag.RenewalMessage = renewalMessage;
        //    ViewBag.CertStatus = certStatus;

        //    return View(empdetails);
        //}


        //public ActionResult NISMCertSubmissionForm()
        //{
        //    string empcode = UserManager.User.employeecode;
        //    var empdetails = objForm.GetEmployeeDetailsAutofilled(empcode).FirstOrDefault();

        //    bool recordExists = objnism.CheckNISMCertRecordExists(empcode); 

        //    string renewalMessage = objnism.GetNismCertStatusMessage(empcode);

        //    ViewBag.RecordExists = recordExists;
        //    ViewBag.ShowReimbursement = recordExists ? (renewalMessage == "You are eligible to apply for renewal.") : true;

        //    ViewBag.RenewalMessage = renewalMessage;

        //    return View(empdetails);
        //}


        [HttpGet]
        public JsonResult GetReimbursementTypes(string nismType)
        {
            var res = objnism.GetReimbursementTypesValues(nismType);
            return Json(new { success = true, data = res }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SubmitNismCerts(NismCertSaveModel model, HttpPostedFileBase certificatefile, HttpPostedFileBase issuedReceiptFile)
        {
            try
            {
                // Handle certificate file upload
                if (certificatefile != null && certificatefile.ContentLength > 0)
                {
                    SaveNismFile(certificatefile, model, false);
                }

                // Handle receipt file upload (only if applying for reimbursement)
                if (model.applyforreimbursement == "yes" && issuedReceiptFile != null && issuedReceiptFile.ContentLength > 0)
                {
                    SaveNismFile(issuedReceiptFile, model, true);
                }

                var res = objnism.NismCertFormSave(model);
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private void SaveNismFile(HttpPostedFileBase file, NismCertSaveModel model, bool isReceipt)
        {
            if (file == null || file.ContentLength == 0)
                return;

            string basePath = Server.MapPath("~/Uploads/NISM/");
            string subFolder = isReceipt ? "Receipts" : "Certificates";
            string finalPath = Path.Combine(basePath, subFolder);

            if (!Directory.Exists(finalPath))
                Directory.CreateDirectory(finalPath);

            string fileName = BuildNismFileName(model, isReceipt);
            string fullPath = Path.Combine(finalPath, fileName);

            file.SaveAs(fullPath);

            if (isReceipt)
            {
                model.receiptpath = $"/Uploads/NISM/Receipts/{fileName}";
                model.receiptName = Path.GetFileNameWithoutExtension(fileName);
                model.receiptExtention = "pdf";
            }
            else
            {
                model.certificatepath = $"/Uploads/NISM/Certificates/{fileName}";
                model.certificateName = Path.GetFileNameWithoutExtension(fileName);
                model.certificateExtention = "pdf";
            }
        }

        private string BuildNismFileName(NismCertSaveModel model, bool isReceipt)
        {
            string today = DateTime.Now.ToString("ddMMyyyy");

            return isReceipt
                ? $"{model.employeecode}_{model.nismtype}_Receipt_{today}.pdf"
                : $"{model.employeecode}_{model.nismtype}_{today}.pdf";
        }

        //[HttpPost]
        //public JsonResult SubmitNismCerts(NismCertSaveModel model, HttpPostedFileBase certificatefile, HttpPostedFileBase issuedReceiptFile)
        //{
        //    try
        //    {
        //        // Handle certificate file upload
        //        if (certificatefile != null && certificatefile.ContentLength > 0)
        //        {
        //            var uploadsPath = Server.MapPath("~/Uploads");
        //            if (!Directory.Exists(uploadsPath))
        //                Directory.CreateDirectory(uploadsPath);
        //            var originalName = Path.GetFileNameWithoutExtension(certificatefile.FileName);
        //            var extension = Path.GetExtension(certificatefile.FileName);
        //            var uniqueFileName = Guid.NewGuid().ToString() + extension;
        //            var fullPath = Path.Combine(uploadsPath, uniqueFileName);
        //            certificatefile.SaveAs(fullPath);
        //            model.certificatepath = "/Uploads/" + uniqueFileName;
        //            model.certificateName = originalName;
        //            model.certificateExtention = extension.TrimStart('.');
        //        }
        //        else
        //        {
        //            model.certificatepath = model.existingCertificatePath;
        //            model.certificateName = model.existingCertificateName;
        //            model.certificateExtention = model.existingCertificateExtension;
        //        }

        //        // Handle receipt file upload (only if applying for reimbursement)
        //        if (model.applyforreimbursement == "yes")
        //        {
        //            if (issuedReceiptFile != null && issuedReceiptFile.ContentLength > 0)
        //            {
        //                var uploadsPath = Server.MapPath("~/Uploads");
        //                if (!Directory.Exists(uploadsPath))
        //                    Directory.CreateDirectory(uploadsPath);
        //                var originalNameReceipt = Path.GetFileNameWithoutExtension(issuedReceiptFile.FileName);
        //                var extensionReceipt = Path.GetExtension(issuedReceiptFile.FileName);
        //                var uniqueFileNameReceipt = Guid.NewGuid().ToString() + extensionReceipt;
        //                var fullPathReceipt = Path.Combine(uploadsPath, uniqueFileNameReceipt);
        //                issuedReceiptFile.SaveAs(fullPathReceipt);
        //                model.receiptpath = "/Uploads/" + uniqueFileNameReceipt;
        //                model.receiptName = originalNameReceipt;
        //                model.receiptExtention = extensionReceipt.TrimStart('.');
        //            }
        //            else
        //            {
        //                model.receiptpath = model.existingReceiptPath ?? "";
        //                model.receiptName = model.existingReceiptName ?? "";
        //                model.receiptExtention = model.existingReceiptExtension ?? "";
        //            }
        //        }
        //        else
        //        {
        //            model.receiptpath = null;
        //            model.receiptName = null;
        //            model.receiptExtention = null;
        //        }

        //        var res = objnism.NismCertFormSave(model);
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}

        //[HttpPost]
        //public JsonResult SubmitNismCerts(NismCertSaveModel model, HttpPostedFileBase certificatefile)
        //{
        //    try
        //    {
        //        if (certificatefile != null && certificatefile.ContentLength > 0)
        //        {
        //            var uploadsPath = Server.MapPath("~/Uploads");
        //            if (!Directory.Exists(uploadsPath))
        //                Directory.CreateDirectory(uploadsPath);

        //            var originalName = Path.GetFileNameWithoutExtension(certificatefile.FileName);
        //            var extension = Path.GetExtension(certificatefile.FileName);

        //            var uniqueFileName = Guid.NewGuid().ToString() + extension;
        //            var fullPath = Path.Combine(uploadsPath, uniqueFileName);

        //            certificatefile.SaveAs(fullPath);

        //            model.certificatepath = "/Uploads/" + uniqueFileName;
        //            model.certificateName = originalName;
        //            model.certificateExtention = extension.TrimStart('.');
        //        }
        //        else
        //        {
        //            model.certificatepath = model.existingCertificatePath;
        //            model.certificateName = model.existingCertificateName;
        //            model.certificateExtention = model.existingCertificateExtension;
        //        }

        //        var res = objnism.NismCertFormSave(model);

        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}


        public ActionResult GetNISMCertSaveList()
        {
            var res = objnism.GetNISMCertSaveFormsList(null);
            return View(res);
        }

        public ActionResult EditNISMCertForm(int id, string nismType = null)
        {

            string empcode = UserManager.User.employeecode;
            var empdetails = objForm.GetEmployeeDetailsAutofilled(empcode).FirstOrDefault();

            bool recordExists = objnism.CheckNISMCertRecordExists(empcode, nismType);

            string renewalMessage = objnism.GetNismCertStatusMessage(empcode, nismType);

            ViewBag.RecordExists = recordExists;
            ViewBag.ShowReimbursement = recordExists ? (renewalMessage == "You are eligible to apply for renewal.") : true;

            ViewBag.RenewalMessage = renewalMessage;
            var res = objnism.GetNISMCertSaveFormsList(id).FirstOrDefault();
            return View(res);
            // var res = objnism.GetNISMCertSaveFormsList(id).FirstOrDefault();
            //return View(res);
        }


        //public ActionResult EditNISMCertForm(int id)
        //{
        //    var res = objnism.GetNISMCertSaveFormsList(id).FirstOrDefault();
        //    return View(res);
        //}

        #endregion

        #region Admin Certificate Approval 
        public ActionResult GetNISMCertSaveAllEMPList()
        {
            var res = objnism.GetNISMCertSaveAllEMPList(null, null);
            return View(res);
        }

        public ActionResult AppRejNISMCertForm(int id, string empcd)
        {
            var res = objnism.GetNISMCertSaveAllEMPList(id, empcd).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult ApproveRejectNISMCertFrm(int id, string empcd, bool isApproved, string remarks, string certificationNumber, string validfromdate, string tilldate, string reimbus_amt = null)
        {
            var res = objnism.NISMCertFrmAppRejAction(id, empcd, isApproved, remarks, certificationNumber, validfromdate, tilldate, reimbus_amt);
            return Json(res);
        }

        #endregion

        #region Admin Lot Generation
        public ActionResult GetNISMCertApprovedEMPList()
        {
            var res = objnism.GetNISMCertAprdEMPList();
            return View(res);
        }

        [HttpPost]
        public JsonResult GenerateLot(string ids)
        {
            var res = objnism.NismCertGenerateLot(ids);
            return Json(res);
        }

        #endregion

        #region Batch Creation
        public ActionResult GetNISMCertLotGenEMPList()
        {
            var res = objnism.GetNISMCertLotGenList();
            return View(res);
        }
        [HttpPost]
        public JsonResult NismFrmbatchCreation(string ids)
        {
            var res = objnism.NismCertBatchCreation(ids);
            return Json(res);
        }
        #endregion

        #region Admin SAP File Generation 
        public ActionResult GetNISMCertBatchGenEMPList()
        {
            var res = objnism.GetNISMCertBatchGenList();
            return View(res);
        }

        [HttpPost]
        public ActionResult GenerateSapExcel(string ids)
        {
            var res = objnism.NismCertSaveSAPCreation(ids);

            var idList = ids.Split(',').Select(int.Parse).ToList();

            var data = objnism.GetNISMCertBatchGenList()
                         .Where(x => idList.Contains(x.Id))
                         .ToList();

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("NISM Certification");

                ws.Cell(1, 1).Value = "Employee Code";
                ws.Cell(1, 2).Value = "Employee Name";
                ws.Cell(1, 3).Value = "Designation";
                ws.Cell(1, 4).Value = "Department";
                ws.Cell(1, 5).Value = "NISM Type";
                ws.Cell(1, 6).Value = "Certification No.";
                //ws.Cell(1, 7).Value = "Issue Date";
                ws.Cell(1, 7).Value = "Valid From";
                ws.Cell(1, 8).Value = "Till Date";
                ws.Cell(1, 9).Value = "Reimbursement Type";
                ws.Cell(1, 10).Value = "Amount";
                ws.Cell(1, 11).Value = "Reimbursement Amount";
                ws.Cell(1, 12).Value = "Batch Name";
                ws.Cell(1, 13).Value = "Lot Name";
                ws.Cell(1, 14).Value = "Account No";
                ws.Cell(1, 15).Value = "IFSC Code";
                ws.Cell(1, 16).Value = "Bank Name";
                ws.Cell(1, 17).Value = "Branch Name";

                var headerRange = ws.Range("A1:Q1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;

                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.employeecode;
                    ws.Cell(row, 2).Value = item.employeename;
                    ws.Cell(row, 3).Value = item.designation;
                    ws.Cell(row, 4).Value = item.department;
                    ws.Cell(row, 5).Value = item.nismtype;
                    ws.Cell(row, 6).Value = item.certificationnumber;
                    //ws.Cell(row, 7).Value = item.issuedate.ToString("yyyy-MM-dd");
                    ws.Cell(row, 7).Value = item.validfromdate.ToString("dd-MMM-yyyy");
                    ws.Cell(row, 8).Value = item.tilldate.ToString("dd-MMM-yyyy");
                    ws.Cell(row, 9).Value = item.nismreimbursementtypeName;
                    ws.Cell(row, 10).Value = item.certificationamount;
                    ws.Cell(row, 11).Value = item.reimbursement_amt;
                    ws.Cell(row, 12).Value = item.bacth_name;
                    ws.Cell(row, 13).Value = item.lot_name;
                    ws.Cell(row, 14).Value = item.account_no;
                    ws.Cell(row, 15).Value = item.ifsc_code;
                    ws.Cell(row, 16).Value = item.bank_name;
                    ws.Cell(row, 17).Value = item.branch_name;
                    row++;
                }

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "NISM_Certification_List.xlsx");
                }
            }
        }

        #endregion

        #region NISM Certification Reports
        public ActionResult GetNismCertificationReport()
        {
            ViewBag.NISMCertNames = objnism.GetActiveNISMCertNames();
            var model = objnism.GetAllNismCertifications(null, null, null, null, null, null);
            return View(model);
        }

        [HttpGet]
        public PartialViewResult GetFilteredNismReport(string nismType = null, string reimType = null, DateTime? fromDate = null, DateTime? toDate = null, string paymentStatus = null, bool? isRejected = null)
        {
            var data = objnism.GetAllNismCertifications(nismType, reimType, fromDate, toDate, paymentStatus, isRejected);
            return PartialView("_NismCertificationReportTable", data);
        }
        [HttpGet]
        public ActionResult ExportNismCertificationReportExcel(string nismType, string reimType, DateTime? fromDate, DateTime? toDate, string paymentStatus)
        {
            bool? isRejected = null;
            var data = objnism.GetAllNismCertifications(nismType, reimType, fromDate, toDate, paymentStatus, isRejected);
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("NISM Certification Report");

                //  HEADER (Exactly as UI)
                string[] headers =
                {
                    "S. No.",
                    "Employee Code",
                    "Employee Name",
                    "Designation",
                    "Department",
                    "NISM Type",
                    "Reimbursement Type",
                    "Certification Number",
                    "Valid From",
                    "Till Date",
                    "Amount",
                    "Reimbursement Amount",
                    "Batch Number",
                    "Lot Number",
                    "Certificate Name",
                    "Status"
                };

                for (int col = 0; col < headers.Length; col++)
                {
                    ws.Cells[1, col + 1].Value = headers[col];
                    ws.Cells[1, col + 1].Style.Font.Bold = true;
                }

                //  DATA ROWS
                int row = 2;
                int srNo = 1;

                foreach (var item in data)
                {
                    ws.Cells[row, 1].Value = srNo++;
                    ws.Cells[row, 2].Value = item.employeecode;
                    ws.Cells[row, 3].Value = item.employeename;
                    ws.Cells[row, 4].Value = item.designation;
                    ws.Cells[row, 5].Value = item.department;
                    ws.Cells[row, 6].Value = item.nismtype;
                    ws.Cells[row, 7].Value = item.nismreimbursementtypeName;
                    ws.Cells[row, 8].Value = item.certificationnumber;
                    ws.Cells[row, 9].Value = item.validfromdate.ToString("dd-MMM-yyyy");
                    ws.Cells[row, 10].Value = item.tilldate.ToString("dd-MMM-yyyy");
                    ws.Cells[row, 11].Value = item.certificationamount;
                    ws.Cells[row, 12].Value = item.reimbursement_amt;
                    ws.Cells[row, 13].Value = item.bacth_name;
                    ws.Cells[row, 14].Value = item.lot_name;
                    ws.Cells[row, 15].Value = item.certificateName;
                    ws.Cells[row, 16].Value = item.Status;

                    row++;
                }

                ws.Cells.AutoFitColumns();

                var fileName = $"NISM_Certification_Report_{DateTime.Now:ddMMyyyy}.xlsx";

                return File(
                    package.GetAsByteArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
        }
        #endregion

    }
}