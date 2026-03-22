using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.DataAccessLayer.QuaterlyLabourCompliance;
using EDF.Web.Models;
using EDF.Web.Models.QuaterlyLabourCompliance;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers.QuaterlyLabourCompliance
{
    public class CMQuarterlyLabCompController : Controller
    {
        //DALUndertakingForm objForm = new DALUndertakingForm();
        DALCMQuarterlyLabComp objCMQtrLabComp = new DALCMQuarterlyLabComp();
        DALQuaterlyLabourComp dALQuaterlyLabour = new DALQuaterlyLabourComp();

        // GET: CMQuarterlyLabComp

        #region  CM Quarterly Compliance Form 
        public ActionResult Index()
        {
            //string empcode = UserManager.User.employeecode;
            //var empdetails = objCMQtrLabComp.GetCMDetailsAutofilled(empcode, ufcCode);
            ViewBag.GetUFCList = objCMQtrLabComp.GetUFCList() ?? new List<string>();
           
            //var model = empdetails.FirstOrDefault() ?? new QtrLabCompFormCMModel();

            return View();
        }
        [HttpGet]
        public JsonResult GetCMDetailsAutofilled(string ufcCode)
        {
            try
            {
                string empcode = UserManager.User.employeecode;
                var cmDetails = objCMQtrLabComp.GetCMDetailsAutofilled(empcode, ufcCode);
               
                return Json(new
                {
                    success = true,
                    data = cmDetails
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult GetQuartersByUFC(string ufcCode)
        {
            if (string.IsNullOrEmpty(ufcCode))
            {
                return Json(new
                {
                    success = false,
                    message = "UFC code is required",
                    data = new List<object>()
                }, JsonRequestBehavior.AllowGet);
            }

            var res = objCMQtrLabComp.GetCMQtrList(ufcCode);

            return Json(new
            {
                success = true,
                message = "Quarters fetched successfully",
                data = res.Select(q => new
                {
                    QuarterName = q.QuarterName,
                    FinancialYear = q.FinancialYear
                }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public JsonResult SaveQuarterlyComplianceForm(string modelJson, HttpPostedFileBase sneCertificateFile, HttpPostedFileBase exemptionCertificateFile, HttpPostedFileBase poshFlyerImage, HttpPostedFileBase childLabourFlyerImage, HttpPostedFileBase gratuityNoticeImage)
        {
            try
            {
                // Deserialize model from JSON
                var model = JsonConvert.DeserializeObject<QuaterlyLabourComplianceModel>(modelJson);

                //string uploadsPath = Server.MapPath("~/Uploads");
                //if (!Directory.Exists(uploadsPath))
                //    Directory.CreateDirectory(uploadsPath);

                string rootUploadsPath = Server.MapPath("~/Uploads");
                string complianceFolder = Path.Combine(rootUploadsPath, "QuarterlyCompliance");

                if (!Directory.Exists(complianceFolder))
                    Directory.CreateDirectory(complianceFolder);


                // Deserialize acts list
                var actsList = JsonConvert.DeserializeObject<List<ActModel>>(model.FormData);

                // === Bind files / preserve existing paths ===
                BindFilePath(actsList, sneCertificateFile, "Shops & Establishment Act", "SNECertificateFilePath", complianceFolder);
                BindFilePath(actsList, exemptionCertificateFile, "Shops & Establishment Act", "ExemptionCertificateFilePath", complianceFolder);
                BindFilePath(actsList, poshFlyerImage, "Prevention of Sexual Harassment Act", "POSHFlyerImagePath", complianceFolder);
                BindFilePath(actsList, childLabourFlyerImage, "Child Labour (Prohibition and Regulation) Act", "ChildLabourFlyerPath", complianceFolder);
                BindFilePath(actsList, gratuityNoticeImage, "Payment of Gratuity (Central) Rules 1972", "GratuityNoticePath", complianceFolder);

                // Serialize back to JSON
                model.FormData = JsonConvert.SerializeObject(actsList);

                var res = objCMQtrLabComp.SaveCMQuarterlyComplianceForm(model);

                //return Json(new { Status = true, Message = "Form saved successfully!", Data = actsList });
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        private void BindFilePath(List<ActModel> actsList, HttpPostedFileBase file, string actName, string key, string uploadsPath)
        {
            var act = actsList.FirstOrDefault(a => a.act_name == actName);
            if (act == null) return;

            if (file != null && file.ContentLength > 0)
            {
                string savedPath = SaveFile(file, uploadsPath);
                act.form_data[key] = savedPath;
            }
            else
            {
                if (!act.form_data.ContainsKey(key))
                    act.form_data[key] = null;
            }
        }

        // === Save File Helper ===
        private string SaveFile(HttpPostedFileBase file, string uploadsPath)
        {
            string extension = Path.GetExtension(file.FileName);
            string uniqueFileName = Guid.NewGuid().ToString() + extension;
            string fullPath = Path.Combine(uploadsPath, uniqueFileName);
            file.SaveAs(fullPath);
            //return "/Uploads/" + uniqueFileName;
            return "/Uploads/QuarterlyCompliance/" + uniqueFileName;
        }

        //[HttpPost]
        //public JsonResult SaveQuarterlyComplianceForm(QuaterlyLabourComplianceModel model)
        //{
        //    var res = objCMQtrLabComp.SaveCMQuarterlyComplianceForm(model);
        //    return Json(res);
        //}

        public ActionResult CMQuarterlyLabCompFormsList()
        {
            var res = objCMQtrLabComp.GetCMQtrComFormList(null);
            return View(res);
        }

        public ActionResult EditCMQtrLabComForm(int id)
        {
            //string empcode=UserManager.User.employeecode;
            //ViewBag.userDetails = objForm.GetEmployeeDetailsAutofilled(empcode);
            ViewBag.GetUFCList = objCMQtrLabComp.GetUFCList() ?? new List<string>();

            var res = objCMQtrLabComp.GetCMQtrComFormList(id).FirstOrDefault();
            return View(res);
        }

        //[HttpPost]
        //public JsonResult UpdateQuarterlyComplianceForm(QuaterlyLabourComplianceModel finalPayload)
        //{
        //    var res = objCMQtrLabComp.UpdateCMQuarterlyComplianceForm(finalPayload);
        //    return Json(res);
        //}

        [HttpPost]
        public JsonResult UpdateQuarterlyComplianceForm(string modelJson, HttpPostedFileBase sneCertificateFile, HttpPostedFileBase exemptionCertificateFile, HttpPostedFileBase poshFlyerImage, HttpPostedFileBase childLabourFlyerImage, HttpPostedFileBase gratuityNoticeImage)
        {
            try
            {
                // Deserialize model
                var model = JsonConvert.DeserializeObject<QuaterlyLabourComplianceModel>(modelJson);

                string uploadsPath = Server.MapPath("~/Uploads");
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                var actsList = JsonConvert.DeserializeObject<List<ActModel>>(model.FormData);

                // Bind files
                BindFilePath(actsList, sneCertificateFile, "Shops & Establishment Act", "SNECertificateFilePath", uploadsPath);
                BindFilePath(actsList, exemptionCertificateFile, "Shops & Establishment Act", "ExemptionCertificateFilePath", uploadsPath);
                BindFilePath(actsList, poshFlyerImage, "Prevention of Sexual Harassment Act", "POSHFlyerImagePath", uploadsPath);
                BindFilePath(actsList, childLabourFlyerImage, "Child Labour (Prohibition and Regulation) Act", "ChildLabourFlyerPath", uploadsPath);
                BindFilePath(actsList, gratuityNoticeImage, "Payment of Gratuity (Central) Rules 1972", "GratuityNoticePath", uploadsPath);

                model.FormData = JsonConvert.SerializeObject(actsList);

                // Save to DB
                var res = objCMQtrLabComp.UpdateCMQuarterlyComplianceForm(model);

                //var res = new { Status = true, Message = "Form updated successfully!", Data = actsList };
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        #endregion

        #region RH Approve Reject Quaterlly Labur Complince Forms
        public ActionResult RHAppRejQtrLabComFormList()
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmForAppRej(null);
            return View(res);
        }

        public ActionResult CMQtrLabComAppRejForm(int id)
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmForAppRej(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult RHApproveRejectQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var res = objCMQtrLabComp.RHAppRejCMQtrLabComForm(id, isApproved, remarks);
            return Json(res);
        }

        // History Pages
        public ActionResult RHHisQtrLabComFormList()
        {
            var res = objCMQtrLabComp.GetRHHisQtrLabComFormList(null,null);
            return View(res);
        }

        public ActionResult CMQtrLabComHistoryForm(int id, string source)
        {
            var res = objCMQtrLabComp.GetRHHisQtrLabComFormList(source,id).FirstOrDefault();
            return View(res);
        }
        #endregion


        #region ZH  Quaterlly Labur Complince Forms
        public ActionResult ZHQtrLabComFormList()
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmForZHView(null);
            return View(res);
        }

        public ActionResult CMQtrLabComViewForm(int id)
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmForZHView(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult ZHApproveRejectQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var res = objCMQtrLabComp.ZHAppRejCMQtrLabComForm(id, isApproved, remarks);
            return Json(res);
        }

        // History Pagesss...
        public ActionResult ZHHisQtrLabComFormList()
        {
            var res = objCMQtrLabComp.GetZHHisQtrLabComFormList(null,null);
            return View(res);
        }
        public ActionResult CMQtrLabComZHHistoryForm(int id, string source)
        {
            var res = objCMQtrLabComp.GetZHHisQtrLabComFormList(source, id).FirstOrDefault();
            return View(res);
        }

        #endregion

        #region HR Approve Reject Quaterlly Labur Complince Forms
        public ActionResult HRAppRejQtrLabComFormList()
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmHRAppRej(null);
            return View(res);
        }

        public ActionResult HRCMQtrLabComAppRejForm(int id)
        {
            var res = objCMQtrLabComp.GetCMQtrComFrmHRAppRej(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult HRApproveRejectQtrLabComForm(int id, bool isApproved, string remarks)
        {
            var res = objCMQtrLabComp.HRAppRejCMQtrLabComForm(id, isApproved, remarks);
            return Json(res);
        }
        #endregion

    }
}