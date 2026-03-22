using EDF.Web.DataAccessLayer.HOD;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers.HOD
{
    public class HodAntiBriberyDeclController : Controller
    {
        // GET: HodAntiBriberyDecl
        HodANtibriberydec anti = new HodANtibriberydec();
        // GET: AntiFraudDeclaration
        public ActionResult Index()
        {
            string employeecode = UserManager.User.employeecode;
            Session["curr_elg_period"] = "";
            ViewBag.PropertyDetails = anti.GetAntiBriberyDec(employeecode);

            return View();
        }


        public ActionResult item()
        {
            string employeecode = UserManager.User.employeecode;
            // ViewBag.EmployeeCode = employeecode;
            ViewBag.AsOnDate = anti.GetEmployeeElgPrdAntiBribery(employeecode);


            Session["curr_elg_period"] = ViewBag.AsOnDate[0].action_date_1;
            return View();
        }

        public JsonResult AddAntibriberyData(AntiBriberyDecModel objModel)
        {
            objModel.action_date = (DateTime?)Session["curr_elg_period"];
            objModel.employeecode = UserManager.User.employeecode;
            var result = anti.AddFormtwoData(objModel);
            return Json(result);
        }
    }
}