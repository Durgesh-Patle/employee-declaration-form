using DocumentFormat.OpenXml.Drawing.Charts;
using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using ENF.Data_Access_Layer.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using static ENF.Models.EmpDetails;

namespace ENF.Controllers
{
    public class EmpDetailsController : Controller
    {
        DALEmpDetails iDALEmp = new DALEmpDetails();
        public ActionResult Index(EmpDetailsSearch e)
        {
            ViewBag.employeecode = UserManager.User.employeecode;
            var employeeDetails = iDALEmp.GetEmployeeDetails(e);
            var employeeRelationships = iDALEmp.GetEmployeeRelationshipDetails(e);

            //var relationships = employeeRelationships
            //    .GroupBy(x => x.relationship_code)
            //    .Select(g => new EmployeeRelationship
            //    {
            //        relationship_code = g.Key,
            //        relationship_name = g.First().relationship_name
            //    })
            //    .ToList();
            var relationships = employeeRelationships
            .Where(x => x.relationship_code != "SEL") // Exclude SEL relationship codes
            .GroupBy(x => x.relationship_code)
            .Select(g => new EmployeeRelationship
            {
                relationship_code = g.Key,
                relationship_name = g.First().relationship_name
            })
            .ToList();

            ViewBag.eligible = relationships;
            ViewBag.reg_cod = employeeRelationships;

            return View(employeeDetails);
        }



        public ActionResult AddRecord(EmpDetailsSearch e)
        {
            var employeeRelationships = iDALEmp.GetEmployeeRelationshipDetails(e);

            var Region = employeeRelationships.GroupBy(x => new { x.relationship_code, x.relationship_name }).Select(x => new EmployeeRelationship()
            {
                relationship_code = x.FirstOrDefault().relationship_code,
                relationship_name = x.FirstOrDefault().relationship_name
            });

            ViewBag.reg_cod = Region;

            return View();
        }

        public JsonResult CreateRecord(EmployeeDetailsNC e)
        {
            var result = iDALEmp.InsertCategoryMaster(e);
            return Json(new { status = result.Status, message = result.Message });
        }
        public ActionResult UpdateStatus(int nominationId, char status, String nominationCategoryCode)
        {
            var response = iDALEmp.UpdateRec(nominationId, status, nominationCategoryCode);
            return Json(response, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateEligibleCategories(List<CategoryUpdateModel> data)
        {
            var res = iDALEmp.Updatestatus(data);
            return Json(new { status = res.Status, message = res.Message });
        }




        public ActionResult EditRecord(string nominationId)
        {
            // Fetch a single EmployeeDetailsNC object
            var employeeDetails = iDALEmp.GetEmployeeDetailsById(nominationId).FirstOrDefault();
            var employeeRelationshipslist = iDALEmp.GetEmployeeRelationshipDetails();

            var eligibleList = employeeDetails.eligible;

            // Create employee relationships from the single object
            var employeeRelationships = employeeDetails.relationship_codes
                .Zip(employeeDetails.relationship_names, (code, name) => new EmployeeRelationship
                {
                    relationship_code = code,
                    relationship_name = name,
                    Eligble = eligibleList,

                    //Eligble= eligible
                    // Eligble = eligibleList.Contains(code) ? new string[] { "Y" } : new string[] { "N" }
                    //Eligble = (employeeDetails.Eligble != null && employeeDetails.Eligble.Contains(code)) ? "Y" : "N",



                })
                .ToList();

            // Filter and group relationships
            var relationships = employeeRelationshipslist
                .Where(x => x.relationship_code != "SEL") // Exclude "SEL" relationship codes
                .GroupBy(x => x.relationship_code)
                .Select(g => new EmployeeRelationship
                {
                    relationship_code = g.Key,
                    relationship_name = g.First().relationship_name,
                    Eligble = g.First().Eligble // Assigning the char value

                })
                .ToList();

            // Pass the lists via ViewBag

            ViewBag.eligible = relationships;
            ViewBag.reg_cod = employeeRelationships;
            //ViewBag.allRelationships = employeeRelationships;
            ViewBag.employeeEligible = employeeDetails.Eligble; // Adding EmployeeDetails' eligible list to ViewBag

            return View(employeeDetails); // Pass a single object to the view
        }




        //update

        public ActionResult UpdateGetById(List<CategoryUpdateModel> data)
        {

            var res = iDALEmp.UpdateNominationCategory(data);
            //return Json(new { status = res.Status, message = res.Message });
            if (res.Status)
            {
                return Json(new { status = true, message = "Update Successful", redirectUrl = Url.Action("Index", "EmpDetails") });
            }
            else
            {
                return Json(new { status = false, message = "Update Failed" });
            }
        }






    }
}