using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DocumentFormat.OpenXml.Office2010.Word;
using EDF.Web.DataAccessLayer;
using EDF.Web.DataAccessLayer.HOD;
using EDF.Web.Models;

namespace EDF.Web.Controllers
{
    public class AntiFroudDecl_HODController : Controller
    {
        // GET: AntiFroudDecl_HOD
        DalAntiFroudDecl_HOD anti = new DalAntiFroudDecl_HOD();
        
        // GET: AntiFraudDeclaration
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Item()
        {

            var result = anti.GetAntiFroudDec(UserManager.User.employeecode);
            return View(result);
        }

        public JsonResult AddAntiFroudData(bool checkedStatus)
        {
            var data = anti.GetHodElgPrdAntiFroudDecl(UserManager.User.employeecode);
            var fir = data.FirstOrDefault();
            DateTime asondata = (DateTime)fir.action_date_1;
            var response = anti.AddFormtwoData(checkedStatus, asondata);
            return Json(response);
        }
    }

     
    
}
