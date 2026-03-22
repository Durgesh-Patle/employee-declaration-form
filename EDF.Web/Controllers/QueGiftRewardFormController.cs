using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    public class QueGiftRewardFormController : Controller
    {
        // GET: QueGiftRewardForm

        DalQueGiftReward objRwd = new DalQueGiftReward();
        public ActionResult Index()
        {
            string empcode = UserManager.User.employeecode;
            var result = objRwd.GetEmpQtrlyGiftFormDetails(empcode);
            Session["curr_elg_period"] = "";
            return View(result);
        }

        public ActionResult Item()
        {
            string empcode = UserManager.User.employeecode;
            ViewBag.AsOnDate = objRwd.GetEmployeeElgPrdQtrlyGiftForm(empcode);
            Session["curr_elg_period"] = ViewBag.AsOnDate[0].action_date_1;
            return View();
        }
        public ActionResult Add(QueGiftRewardModel objModel)
        {
            string empcode = UserManager.User.employeecode;
            objModel.Employeecode = empcode;

            objModel.ActionDate = (DateTime?)Session["curr_elg_period"];

            var resp = objRwd.AddQtrlyGiftForm(objModel);
            return Json(resp);
        }



    }
}