using DocumentFormat.OpenXml.Vml.Office;
using EDF.Web.Models;
using ENF_NEW.Data_Access_Layer.DAL;
using ENF_NEW.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using static ENF_NEW.Models.FamilyDetails;

namespace ENF_NEW.Controllers
{
    public class FamilyDetailsController : Controller
    {

        DALFamilyDetails familyDetails = new DALFamilyDetails();
        // GET: FamilyDetails        

        public ActionResult Index()
        {
            ViewBag.employeecode = UserManager.User.employeecode;
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            ViewBag.EmployeeName = UserManager.User.employeename;
            var deactive_reasonlst = familyDetails.GetDeactiveReason();
            ViewBag.deactive_reasonlst = new SelectList(deactive_reasonlst, "reason_id", "reason_name");
            List<FamilyDetails> details = familyDetails.GetFamilyDetailsList(employeeID);
            int activeMembersCount = details.Count(f => f.is_active == "Y");

            // Pass the count to the view
            ViewBag.ActiveMembersCount = activeMembersCount;
            return View(details);

        }

        public JsonResult CheckAssignedPercentage(int familyId)
        {
            var assignedPercentages = familyDetails.GetAssignedPercentages(familyId);

            return Json(new { assignedPercentages });
        }

        public ActionResult AddFamilyDetails(int? id)
        {
            var model = new FamilyDetails();
            ViewBag.employeecode = UserManager.User.employeecode;
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            ViewBag.EmployeeName = UserManager.User.employeename;
            ViewBag.dateofbirth = UserManager.User.DateofBirth;
            //string dob = ViewBag.dateofbirth;
            var employeeDetails = familyDetails.GetEmployeeMaritalStatus(employeeID);
            // bool isMarried = employeeDetails.MaritalStatus == "Married";
            bool isMarried = employeeDetails != null && employeeDetails.maritalstatus == "Married";
            var relations = familyDetails.GetRelationtype();

            if (!isMarried)
            {
                relations = relations.Where(r => r.relationship_code != "SPO").ToList();
            }

            ViewBag.relation = relations.Select(item => new Relationtype
            {
                relationship_code = item.relationship_code,
                relationship_name = item.relationship_name,
                gender = item.gender
            }).ToList();
            //var employeeID = ViewBag.EmployeeID;            
            //ViewBag.relation = new SelectList(relation, "relationship_code", "relationship_name");

            var banklst = familyDetails.GetBankList();
            ViewBag.banklst = new SelectList(banklst, "bank_id", "bank_name");

            var country = familyDetails.GetCountryList();
            ViewBag.country = new SelectList(country, "cm_id", "cm_name");

            var state = familyDetails.GetStateList(id);
            ViewBag.state = new SelectList(state, "state_id", "state_name");

            var city = familyDetails.GetCityList(id);
            ViewBag.city = new SelectList(city, "city_id", "city_name");

            var selfDetails = familyDetails.GetSelfDetails(employeeID);
            if (selfDetails != null)
            {
                model.cm_name = selfDetails.country;
                model.state_name = selfDetails.state;
                model.city_name = selfDetails.city;
                model.pin_code = selfDetails.pincode;
                model.address = selfDetails.full_address;

                //model.address = selfDetails.address;
            }
            return View(model);
        }

        public JsonResult statefilter(int id)
        {
            var state = familyDetails.GetStateList(id);
            return Json(state);
        }

        public JsonResult cityfilter(int id)
        {
            var city = familyDetails.GetCityList(id);
            return Json(city);
        }

        public JsonResult SaveFamilyDetails(FamilyDetails famInfo)
        {
            return Json(familyDetails.AddfamilyDetails(famInfo));
        }

        public ActionResult EditFamilyDetails(int? id)
        {
            var model = new FamilyDetails();
            ViewBag.employeecode = UserManager.User.employeecode;
            int employeeID = (int)UserManager.User.employeeid;
            ViewBag.EmployeeID = employeeID;
            ViewBag.EmployeeName = UserManager.User.employeename;
            ViewBag.dateofbirth = UserManager.User.DateofBirth;
            //var employeeID = ViewBag.EmployeeID;
            //var relation = familyDetails.GetRelationtype();
            //ViewBag.relation = new SelectList(relation, "relationship_code", "relationship_name");
            var relations = familyDetails.GetRelationtype();
            ViewBag.relation = relations.Select(item => new Relationtype
            {
                relationship_code = item.relationship_code,
                relationship_name = item.relationship_name,
                gender = item.gender
            }).ToList();

            var banklst = familyDetails.GetBankList();
            ViewBag.banklst = new SelectList(banklst, "bank_id", "bank_name");

            //var country = familyDetails.GetCountryList();
            //ViewBag.country = new SelectList(country, "cm_id", "cm_name");

            //var state = familyDetails.GetStateList(id);
            //ViewBag.state = new SelectList(state, "state_id", "state_name");

            //var city = familyDetails.GetCityList(id);
            //ViewBag.city = new SelectList(city, "city_id", "city_name");

            List<FamilyDetails> details = familyDetails.GetFamilyDetailsById(id);
            var selfDetails = familyDetails.GetSelfDetails(employeeID);
            if (selfDetails != null)
            {
                model.cm_name = selfDetails.country;
                model.state_name = selfDetails.state;
                model.city_name = selfDetails.city;
                model.pin_code = selfDetails.pincode;
                model.address = selfDetails.full_address;
                //model.address = selfDetails.address;
            }
            var famDetails = details.FirstOrDefault();

            bool isSameAddress = famDetails != null &&
                                 famDetails.cm_name == selfDetails.country &&
                                 famDetails.state_name == selfDetails.state &&
                                 famDetails.city_name == selfDetails.city &&
                                 famDetails.pin_code == selfDetails.pincode &&
                                 famDetails.address == selfDetails.full_address;
            //famDetails.address == selfDetails.address;

            ViewBag.IsSameAddress = isSameAddress;

            return View(famDetails);
            //return View();
            //return View(details.FirstOrDefault());

        }
        public JsonResult UpdateFamilyDetails(FamilyDetails famInfo)
        {
            return Json(familyDetails.UpdatefamilyDetails(famInfo));
            //return Json(famInfo);
        }

        public ActionResult DeactivateFamilyMember(int familyId, string employeecode, int reason_id, string remark)
        {
            return Json(familyDetails.DeactivatefamilyMember(familyId, employeecode, reason_id, remark));
        }

        public ActionResult ActivateFamilyMember(int familyId, string employeecode)
        {
            return Json(familyDetails.ActivateFamilyMember(familyId, employeecode));
        }


    }
}
