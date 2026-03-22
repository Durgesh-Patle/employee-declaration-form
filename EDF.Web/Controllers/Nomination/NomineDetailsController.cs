using DocumentFormat.OpenXml.EMMA;
using EDF.Web.Models;
using ENF.Data_Access_Layer.DAL;
using ENF.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using static ENF.Models.EmpDetails;

namespace ENF.Controllers
{
    public class NomineDetailsController : Controller
    {

        DALNomineeDetails dAL = new DALNomineeDetails();
        DALEmpDetails iDALEmp = new DALEmpDetails();



        public ActionResult Index(EmpDetailsSearch e)
        {
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            var empcategoryCodeList = dAL.GetFamilyPercentageSharingHighlight(employeeID);
            // Extract distinct nomination category codes
            var nominationCategoryCodes = empcategoryCodeList
                                           .Select(f => f.Nomination_Category_Code)
                                           .Distinct()
                                           .ToList();

            // Store in ViewBag
            ViewBag.NominationCategoryCodes = nominationCategoryCodes;

            var employeeDetails = dAL.GetEmployeeFullDetails(employeeID);


            return View(employeeDetails);

        }
        public JsonResult Submit(NominationCategory model)//33964
        {
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            var a = dAL.InsertFamilyPercentageSharing(model, employeeID);
            return Json(new { success = false, message = "Validation failed." });
        }

        public JsonResult GetFamilyDropdown(string nomination_cat_code)
        {
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            var a = dAL.GetEmployeeFalilyDetails(employeeID, nomination_cat_code);
            return Json(a);
        }


        public ActionResult _NomineeDetails(string nomination_cat_code)
        {
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;

            var employeeFamilyDetails = dAL.GetEmployeeFalilyDetails(employeeID, nomination_cat_code);

            return PartialView("_NomineeDetails", employeeFamilyDetails);
        }










    }
}
