using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EDF.Web.Models;
using EDF.Web.DataAccessLayer.HOD;
using EDF.Web.DataAccessLayer;

namespace EDF.Web.Controllers
{
    public class ConOfIntrestHODController : Controller
    {
        // GET: ConOfIntrestHOD
        DALFormConOfIntrestHOD dALFormConOfIntrestHOD = new DALFormConOfIntrestHOD();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GridView()
        {
            var result = dALFormConOfIntrestHOD.GetConOfIntrest(UserManager.User.employeecode);
            return View(result);
        }

        public JsonResult AddConOfIntData(bool checkedStatus)
        {
            var data = dALFormConOfIntrestHOD.GetHodElgPrdConOfIntrest(UserManager.User.employeecode);
            var fir = data.FirstOrDefault();
            DateTime asondata = (DateTime)fir.action_date_1;
            var response = dALFormConOfIntrestHOD.AddFormConOfIntrestData(checkedStatus, asondata);
            return Json(response);
        }

    }
}