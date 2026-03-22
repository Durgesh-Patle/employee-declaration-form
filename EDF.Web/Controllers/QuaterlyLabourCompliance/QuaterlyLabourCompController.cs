using DocumentFormat.OpenXml.Office2010.Excel;
using EDF.Web.DataAccessLayer.QuaterlyLabourCompliance;
using EDF.Web.Models.QuaterlyLabourCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using Qtr_Lab_Com_Form_Utility;

namespace EDF.Web.Controllers.QuaterlyLabourCompliance
{
    public class QuaterlyLabourCompController : Controller
    {
        // GET: QuaterlyLabourComp

        DALQuaterlyLabourComp dALQuaterlyLabour = new DALQuaterlyLabourComp();

        #region Zone Master 
        public ActionResult Index()
        {
            var res = dALQuaterlyLabour.GetZoneList();
            return View(res);
        }

        public ActionResult ZoneMasterFrom()
        {
            return View();
        }

        [HttpPost]
        public JsonResult SaveZoneName(string zone_name)
        {
            var res = dALQuaterlyLabour.SaveZoneData(zone_name);
            return Json(res);
        }

        [HttpPost]
        public JsonResult ToggleZoneMaster(int id, bool IsActive)
        {
            var res = dALQuaterlyLabour.ToggleZoneIsActive(id, IsActive);
            return Json(new { Status = res.Status });
        }
        #endregion

        #region Region Master
        public ActionResult RegionMasterList()
        {
            var res = dALQuaterlyLabour.GetRegionList(null);
            return View(res);
        }
        public ActionResult RegionMaster()
        {
            ViewBag.GetZoneList = dALQuaterlyLabour.GetActiveZoneList();
            return View();
        }

        [HttpPost]
        public JsonResult SaveRegion(RegionMasterModel model)
        {
            var res = dALQuaterlyLabour.SaveRegionData(model);
            return Json(res);
        }

        [HttpPost]
        public JsonResult ToggleRegionMaster(int id, bool IsActive)
        {
            var res = dALQuaterlyLabour.ToggleRegionIsActive(id, IsActive);
            return Json(new { Status = res.Status });
        }

        public ActionResult EditRegionMaster(int id)
        {
            ViewBag.GetZoneList = dALQuaterlyLabour.GetActiveZoneList();
            var res = dALQuaterlyLabour.GetRegionList(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult UpdateRegionMaster(RegionMasterModel model)
        {
            var res = dALQuaterlyLabour.UpdateRegionData(model);
            return Json(res);
        }
        #endregion

        #region UFC Master 
        public ActionResult UFCMasterList()
        {
            var res = dALQuaterlyLabour.GetUFCList(null);
            return View(res);
        }

        [HttpPost]
        public JsonResult ToggleUFCMaster(int id, bool IsActive)
        {
            var res = dALQuaterlyLabour.ToggleUFCIsActive(id, IsActive);
            return Json(new { Status = res.Status });
        }

        public ActionResult UFCMasterForm()
        {
            ViewBag.GetZoneList = dALQuaterlyLabour.GetActiveZoneList();
            return View();
        }

        [HttpGet]
        public JsonResult GetRegionsByZone(string zoneCode)
        {
            var res = dALQuaterlyLabour.GetActiveRegionList(zoneCode);
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveUFC(UFCMasterModel model)
        {
            var res = dALQuaterlyLabour.SaveUFCData(model);
            return Json(res);
            //return Json(new { });
        }

        public ActionResult EditUFCMaster(int id)
        {
            ViewBag.GetZoneList = dALQuaterlyLabour.GetActiveZoneList();
            var res = dALQuaterlyLabour.GetUFCList(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult UpdateUFCMaster(UFCMasterModel model)
        {
            var res = dALQuaterlyLabour.UpdateUFCData(model);
            return Json(res);
        }

        #endregion

        #region Admin Location Assign
        public ActionResult AssignLocation()
        {
            ViewBag.Emplst = dALQuaterlyLabour.GetAllEmployeeList();

            return View();
        }

        [HttpGet]
        public JsonResult GetLocations(string level)
        {
            List<LocationMaster> locations = new List<LocationMaster>();

            switch (level.ToUpper())
            {
                case "ZONE":
                    locations = dALQuaterlyLabour.GetActiveZoneList()
                        .Select(z => new LocationMaster { code = z.zone_code, name = z.zone_name })
                        .ToList();
                    break;

                case "REGION":
                    locations = dALQuaterlyLabour.GetActiveRegionList()
                        .Select(r => new LocationMaster { code = r.Region_Code, name = r.Region_Name })
                        .ToList();
                    break;

                case "UFC":
                    locations = dALQuaterlyLabour.GetActiveUFCList()
                        .Select(u => new LocationMaster { code = u.ufc_code, name = u.ufc_name })
                        .ToList();
                    break;
            }

            return Json(locations, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SubmitLocationAssignment(LocationAssignmentModel model)
        {
            var res = dALQuaterlyLabour.SaveLocationAssignment(model);
            return Json(res);
        }

        public ActionResult LocationAssignmentList()
        {
            var res = dALQuaterlyLabour.GetLocationAssignmentList();
            return View(res);
        }

        public ActionResult EditLocationAssignment(int id)
        {
            ViewBag.Emplst = dALQuaterlyLabour.GetAllEmployeeList();
            var res = dALQuaterlyLabour.GetLocationAssignmentList(id).FirstOrDefault();
            return View(res);
        }

        [HttpPost]
        public JsonResult UpdateLocationAssignment(LocationAssignmentModel model)
        {
            var res = dALQuaterlyLabour.UpdateLocationAssignment(model);
            return Json(res);
        }


        [HttpPost]
        public JsonResult ToggleLocationAssignment(int id, bool IsActive)
        {
            var res = dALQuaterlyLabour.ToggleLocAssignmentIsActive(id, IsActive);
            return Json(new { Status = res.Status });
        }

        #endregion

        #region  HR Admin Level Reports.
        public ActionResult CMQtrLabComFormReport()
        {
            ViewBag.GetFinancialYear = dALQuaterlyLabour.GetFinancialYear();

            ViewBag.GetZoneList = dALQuaterlyLabour.GetActiveZoneList();
            //ViewBag.GetRegionList = dALQuaterlyLabour.GetActiveRegionList();
            //ViewBag.GetUFCList = dALQuaterlyLabour.GetActiveUFCList();

            var res = dALQuaterlyLabour.GetFilteredReports(null, null, null, null, null, null);
            return View(res);
        }

        [HttpGet]
        public JsonResult GetUFCByRegion(string regionCode)
        {
            var ufcList = dALQuaterlyLabour.GetUFCListByRegion(regionCode);
            return Json(ufcList, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetQuaters(string financial_year)
        {
            var res = dALQuaterlyLabour.GetAllActiveQuaters(financial_year);
            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult _CMQtrLabComFormReportPartial(string financialYear, string quarter, string status, string zoneCode, string regionCode, string ufcCode)
        {
            var data = dALQuaterlyLabour.GetFilteredReports(financialYear, quarter, status, zoneCode, regionCode, ufcCode);

            return PartialView("_CMQtrLabComFormReportPartial", data);
        }

        //public JsonResult TriggerMail()
        //{
        //    string exePath = Server.MapPath("~/bin/Qtr_Lab_Com_Form_Utility.exe");
        //    System.Diagnostics.Process.Start(exePath);
        //    return Json(new { message = "Utility executed successfully!" }, JsonRequestBehavior.AllowGet);
        //} 

        public JsonResult TriggerMail(string actionName)
        {
            string msg = "";
            switch (actionName)
            {
                case "TriggerMailToCM":
                    msg = MailUtility.TriggerMailToCM();
                    break;
                case "TriggerMailToCMWithRH":
                    msg = MailUtility.TriggerMailToCMWithRH();
                    break;
                case "TriggerMailToRHWithZH":
                    msg = MailUtility.TriggerMailToRHWithZH();
                    break;
                default:
                    msg = "Invalid action.";
                    break;
            }
            return Json(new { message = msg }, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}