using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    public class CODEOFETHICSController : Controller
    {
        CODEOFETHICS anti = new CODEOFETHICS();
        // GET: AntiFraudDeclaration
        public ActionResult Index()
        {

            string employeecode = UserManager.User.employeecode;
            Session["curr_elg_period"] = "";
            ViewBag.PropertyDetails = anti.GetCODEOFETHICS(employeecode);

            return View();
        }


        public ActionResult item()
        {
            //string employeecode = UserManager.User.employeecode;
            //ViewBag.EmployeeCode = employeecode;
            //ViewBag.AsOnDate = anti.GetEmployeeElgPrdCODEOFETHICS(employeecode);
            //return View();

            string employeecode = UserManager.User.employeecode;
            // ViewBag.EmployeeCode = employeecode;
            ViewBag.AsOnDate = anti.GetEmployeeElgPrdCODEOFETHICS(employeecode);


            Session["curr_elg_period"] = ViewBag.AsOnDate[0].action_date_1;
            return View();
        }

        public JsonResult AddCodeOfEthicsData(AntiBriberyDecModel objModel)
        {
            //objModel.action_date = (DateTime?)Session["curr_elg_period"];
            //objModel.employeecode = UserManager.User.employeecode;
            //var result = anti.AddCODEOFETHICS(objModel);
            //return Json(result);

            objModel.action_date = (DateTime?)Session["curr_elg_period"];
            objModel.employeecode = UserManager.User.employeecode;
            var result = anti.AddCODEOFETHICS(objModel);
            return Json(result);
        }
    }
}