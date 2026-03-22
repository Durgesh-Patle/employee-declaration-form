using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EDF.Web.DataAccessLayer;
using EDF.Web.Models;

namespace EDF.Web.Controllers
{
    public class AnnDeclDealWithConfOfIntrstFormController : Controller
    {
        DalAnnDeclDealWithConfOfIntrst Ann_obj = new DalAnnDeclDealWithConfOfIntrst();
        // GET: AnnDeclrAntiFraudForm
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Item()
        {
            var employeecode = UserManager.User.employeecode.ToString();

            var result = Ann_obj.GetAnnDeclDealWithConflOfIntrst(UserManager.User.employeecode);

            return View(result);
        }

        public JsonResult AddAnnDeclConfOfIntrstForm(bool checkedStatus)
        {
            var data = Ann_obj.GetEmployeeElgAnnDeclForm(UserManager.User.employeecode);
            var fir = data.FirstOrDefault();
            DateTime asondata = (DateTime)fir.action_date_1;
            var response = Ann_obj.AddAnnDeclConfOfIntrstForm(checkedStatus, asondata);
            return Json(response);
        }

    }
}