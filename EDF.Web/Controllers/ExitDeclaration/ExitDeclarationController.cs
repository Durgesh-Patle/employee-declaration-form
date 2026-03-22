using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers.ExitDeclaration
{
    public class ExitDeclarationController : Controller
    {
        DALExitDeclaration objExitDec = new DALExitDeclaration();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ExitDeclarationFormCreation()
        {
            ViewBag.seprationType = objExitDec.GetSeprationType();
            ViewBag.fieldType = objExitDec.GetFieldType();
            return View();
        }

        public JsonResult GetModuleTypeList(int? id)
        {
            var moduleList = objExitDec.GetModuleType(id);
            return Json(moduleList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveCreationForm(ExitDeclarationModel model)
        {
            var result = objExitDec.SaveFormCreation(model);
            return Json(new { success = result.Status, message = result.Message }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ExitDeclarationFormList()
        {
            //var res = objExitDec.ExitDeclarationFormList();
            var res = objExitDec.GetDistinctSeparationModuleList();
            return View(res);
        }

        public ActionResult UpdateExitDeclaration(int separationId, int moduleId)
        {
            ViewBag.SeparationType = objExitDec.GetSeprationType();
            ViewBag.FieldType = objExitDec.GetFieldType();

            var model = objExitDec.ExitDeclarationFormList(separationId, moduleId)
                         .FirstOrDefault();

            return View(model);
        }


        [HttpPost]
        public JsonResult UpdateExitDeclarationForm(ExitDeclarationModel model)
        {
            var res = objExitDec.UpdateExitDeclarationForm(model);
            return Json(res);
        }

        [HttpPost]
        public JsonResult ToggleActive(int separationId, int moduleId, bool IsActive)
        {
            var response = objExitDec.UpdateStatus(separationId, moduleId, IsActive);
            return Json(new { response });
        }

    }
}