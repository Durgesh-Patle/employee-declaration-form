using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EDF.Web.DataAccessLayer;
using EDF.Web.Models;

namespace EDF.Web.Controllers
{
    public class AnnualFraudDeclarationController : Controller
    {
        // GET: AnnualFraudDeclaration
        DALFormAnnualFraudDeclaration dALFormAnnual = new DALFormAnnualFraudDeclaration();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GridView()
        {
            var result = dALFormAnnual.GetAnnFraudDeclarationDataByEmpCode(UserManager.User.employeecode);
            return View(result);
        }

        public JsonResult AddAnnFraudDeclarationForm(bool checkedStatus)
        {
            var empDetails = dALFormAnnual.GetEmployeeElgPrdAnnFraudDeclaration(UserManager.User.employeecode);
            var firstEmpDetail = empDetails.FirstOrDefault();
            DateTime? actionDate1 = firstEmpDetail?.action_date_1;
            var response = dALFormAnnual.AddAnnFraudDeclarationForm(checkedStatus, actionDate1);
            return Json(response);
        }
    }
}