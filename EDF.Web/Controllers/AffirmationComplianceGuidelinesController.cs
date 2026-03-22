using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EDF.Web.DataAccessLayer;
using EDF.Web.Models;

namespace EDF.Web.Controllers
{
    public class AffirmationComplianceGuidelinesController : Controller
    {
        // GET: AffirmationComplianceGuidelinesController

        DALFromAffirmationCompliance objAffirmation = new DALFromAffirmationCompliance();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GridView()
        {
            var result = objAffirmation.GetAffirmationGridDataByEmpCode(UserManager.User.employeecode);
            return View(result);  
        }

        public JsonResult AddAffirmationComplianceForm(bool checkedStatus)
        {
            var empDetails = objAffirmation.GetEmployeeElgPrdAffirCompliance(UserManager.User.employeecode);
            var firstEmpDetail = empDetails.FirstOrDefault();
            DateTime? actionDate1 = firstEmpDetail?.action_date_1;

            var response = objAffirmation.AddAffirmationComplianceForm(checkedStatus , actionDate1);
            return Json(response);
        }
    }
}