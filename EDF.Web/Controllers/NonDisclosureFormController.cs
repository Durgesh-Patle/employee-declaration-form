using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    public class NonDisclosureFormController : Controller
    {
        // GET: NonDisclosureForm
        DalNonDisclosureForm obj = new DalNonDisclosureForm();
        public ActionResult Index()
        {
            //var elgflag = obj.GetNonDisFormElgPrd(UserManager.User.employeecode);
            //ViewBag.elg_flag = elgflag;
            return View();
        }
        public ActionResult GridView()
        {
            var result = obj.GetNonDisclosureGridDataByEmpCode(UserManager.User.employeecode);
            return View(result);
        }
        public JsonResult AddNonDisclosureForm(bool checkedStatus, string as_onDate)
        {
            var response = obj.AddNonDisclosureForm(checkedStatus, as_onDate);
            return Json(response);
        }


    }
}