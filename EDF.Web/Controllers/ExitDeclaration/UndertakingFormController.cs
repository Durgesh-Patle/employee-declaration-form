using Antlr.Runtime.Tree;
using DocumentFormat.OpenXml.Office.Word;
using EDF.Web.DataAccessLayer;
using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Drawing.Printing;

namespace EDF.Web.Controllers.ExitDeclaration
{
    public class UndertakingFormController : Controller
    {
        DALUndertakingForm objForm = new DALUndertakingForm();

        // GET: UndertakingForm
        //public ActionResult Index()
        //{
        //    return View();
        //}

        public ActionResult UndertakingFormSubmission()
        {
            string empcode = UserManager.User.employeecode;
            var empdetails = objForm.GetEmployeeDetailsAutofilled(empcode);

            ViewBag.seprationType = objForm.GetSeprationType();
            //return View(empdetails); 
            return View(empdetails.FirstOrDefault());
        }

        public ActionResult EmployeeDemiseUndertakingSubmission()
        {
            return View();
        }

        public JsonResult GetEmployeeDetails(string employeeCode)
        {
            var emp = objForm.GetEmployeeDetailsAutofilled(employeeCode);
            return Json(emp.FirstOrDefault(), JsonRequestBehavior.AllowGet);
        }

        public ActionResult EmployeeDemiseUndertakingFrmList()
        {
            var res = objForm.GetUndertakingDemiseFormList();
            return View(res);
        }

        public ActionResult LoadDynamicForm(int separationId, bool dependentDetails, string employeeCode)
        {
            try
            {
                //var empid = 0;
                //long empidLong = UserManager.User.employeeid;

                //if (dependentDetails)
                //{
                    //empid = objForm.GetEmployeeId(employeeCode);
                //}
                //else
                //{
                   //int empid = (int)empidLong;
                //}

                var modules = objForm.GetModulesBySeparationId(separationId)
                            .Where(m => m.module_id != 0)   // remove "Select"
                            .ToList();

                var fields = objForm.GetFormFieldsBySeparationId(separationId)
                                       .Where(f => f.FieldTypeId != 0)     // remove "Select"
                                       .ToList();

                int? employeeID = objForm.GetEmployeeId(employeeCode);

                //List<NominationDetail> dependents;

                //if (dependentDetails)
                //{
                //    dependents = new List<NominationDetail>();
                //}
                //else
                //{
                //    dependents = objForm.GetNominationDependentsByEmpID(empid);
                //}

                var dependents = objForm.GetNominationDependentsByEmpID(employeeID);

                foreach (var module in modules)
                {
                    module.Fields = fields
                                    .Where(f => f.ModuleId == module.module_id)
                                    .OrderBy(f => f.sort_order)
                                    .ToList();
                }

                var model = new ExitDeclarationFormVM
                {
                    Modules = modules,
                    NominationDetails = dependents
                };

                return PartialView("_DynamicModulewiseUndertakingForm", model);

            }
            catch (Exception ex)
            {
                return new ContentResult { Content = "Error: " + ex.Message + " | " + ex.StackTrace };
            }
        }


        public JsonResult SaveExitForm(ExitDeclarationFormVM request, string actionType)
        {
            var employeecode = UserManager.User.employeecode;
            var response = objForm.SaveExitForm(request, actionType);

            response.IsForm2AEligible = false;

            if (response.Status == true && actionType == "submit")
            {
                bool isEligibleForDOE = objForm.GetEmployeeElg2ADOE(employeecode);

                if (isEligibleForDOE)
                {
                    response.IsForm2AEligible = true;
                    response.Message =
                        "Your Undertaking Form has been submitted successfully.<br/><br/>" +
                        "<strong>You are eligible for Form 2A(DOE).</strong> Please proceed to complete Form 2A to avoid any delays.";
                }
                else
                {
                    response.Message = "Undertaking Form has been submitted successfully.";
                }
            }
            return Json(response);
        }


        public ActionResult UndertakingFormEmpList()
        {
            var res = objForm.GetUndertakingFormList();
            return View(res);
        }

        // Rotativa
        //public ActionResult UndertakingFormPdf(int id)
        //{
        //    //var wkhtml = ConfigurationManager.AppSettings["wkhtml"];

        //    try
        //    {

        //        var jsonData = objForm.GetUndertakingFormsforPDF(id);

        //        string fileName = $"UndertakingForm_{DateTime.Now:ddMMMyyyy}.pdf";

        //        ViewBag.GetModuleNames = objForm.GetModuleNames();
        //        ViewBag.seprationType = objForm.GetSeprationType();

        //        var viewModel = JsonConvert.DeserializeObject<dynamic>(jsonData);

        //        var pdf = new Rotativa.ViewAsPdf("UndertakingPdf", viewModel)
        //        {
        //            FileName = fileName,
        //            CustomSwitches = "--page-size A4 --orientation Portrait --enable-local-file-access --print-media-type"
        //        };

        //        return pdf;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonHelper.write_log($"Error: {ex.Message}");
        //        CommonHelper.write_log($"StackTrace: {ex.StackTrace}");
        //        return Json(new { });
        //    }
        //}

        public ActionResult UndertakingFormPdf(int id)
        {
            try
            {
                var jsonData = objForm.GetUndertakingFormsforPDF(id);
                var formData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);
                var employee = formData.employee_details;

                int separationId = Convert.ToInt32(employee.sepration_type);

                var modules = objForm.GetModulesBySeparationId(separationId)
                                     .Where(m => m.module_id != 0).ToList();

                var allFields = objForm.GetFormFieldsBySeparationId(separationId)
                                       .Where(f => f.FieldTypeId != 0).ToList();

                var filledModules = formData.modulewise_details;

                foreach (var module in modules)
                {
                    var moduleFields = allFields
                        .Where(f => f.ModuleId == module.module_id)
                        .OrderBy(f => f.sort_order)
                        .ToList();

                    dynamic filledModule = null;
                    if (filledModules != null)
                    {
                        foreach (var fm in filledModules)
                        {
                            if (Convert.ToInt32(fm.module_id) == module.module_id)
                            {
                                filledModule = fm;
                                break;
                            }
                        }
                    }

                    if (filledModule != null && filledModule.form_data != null)
                    {
                        foreach (var field in moduleFields)
                        {
                            if (field.FieldTypeName == "heading" || field.FieldTypeName == "readonlytable")
                                continue;

                            foreach (var fd in filledModule.form_data)
                            {
                                if (Convert.ToInt32(fd.FieldId) == field.FieldId)
                                {
                                    field.FieldValue = fd.FieldValue?.ToString();

                                    if (field.FieldTypeName == "Select (Dropdown)")
                                    {
                                        var masterOptions = objForm.GetFieldOptionsWithSubFields(field.FieldId);

                                        if (fd.Options != null)
                                        {
                                            foreach (var mopt in masterOptions)
                                            {
                                                foreach (var savedOpt in fd.Options)
                                                {
                                                    bool optMatch =
                                                        Convert.ToString(savedOpt.OptionId) == Convert.ToString(mopt.OptionId) ||
                                                        Convert.ToString(savedOpt.OptionValue) == Convert.ToString(mopt.OptionValue);

                                                    if (optMatch && mopt.SubFields != null && savedOpt.SubFields != null)
                                                    {
                                                        foreach (var sf in mopt.SubFields)
                                                        {
                                                            foreach (var savedSf in savedOpt.SubFields)
                                                            {
                                                                if (Convert.ToInt32(savedSf.SubFieldId) == sf.SubFieldId)
                                                                {
                                                                    sf.SubFieldValue = savedSf.SubFieldValue?.ToString();
                                                                    break;
                                                                }
                                                            }
                                                        }
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        field.Options = masterOptions;
                                    }
                                    break;
                                }
                            }
                        }
                    }

                    module.Fields = moduleFields;
                }

                var model = new EDF.Web.Models.ExitDeclaration.ExitDeclarationFormVM
                {
                    Modules = modules
                };

                ViewBag.EmployeeDetails = employee;
                ViewBag.Isdemise = employee.is_demise_case;
                ViewBag.GetModuleNames = objForm.GetModuleNames();
                ViewBag.seprationType = objForm.GetSeprationType();

                string fileName = $"UndertakingForm_{DateTime.Now:ddMMMyyyy}.pdf";

                var pdf = new Rotativa.ViewAsPdf("UndertakingPdf", model)
                {
                    FileName = fileName,
                    CustomSwitches = "--page-size A4 --orientation Portrait --enable-local-file-access --print-media-type"
                };

                return pdf;
            }
            catch (Exception ex)
            {
                CommonHelper.write_log($"Error: {ex.Message}");
                CommonHelper.write_log($"StackTrace: {ex.StackTrace}");
                return Json(new { });
            }
        }

        public ActionResult EditUndertakingForm(int id, string empcd)
        {
            var empdetails = objForm.GetEditUndertakingFormbyId(id, empcd);

            ViewBag.seprationType = objForm.GetSeprationType();
            return View(empdetails);
        }

        public ActionResult LoadEditDynamicForm(int separationId, int formId, string empcd)
            {
            try
            {
                long empidLong = UserManager.User.employeeid;
                int empid = (int)empidLong;

                var empdetails = objForm.GetEditUndertakingFormbyId(formId, empcd);

                //if (empdetails != null && empdetails.Modules != null)
                if (empdetails != null && empdetails.Modules != null && empdetails.separation_id == separationId)
                {
                    var allFields = objForm.GetFormFieldsBySeparationId(empdetails.separation_id)
                                           .Where(f => f.FieldTypeId != 0)
                                           .ToList();

                    foreach (var module in empdetails.Modules)
                    {
                        if (module.Fields != null && module.Fields.Count > 0)
                        {
                            var moduleFields = allFields
                                .Where(f => f.ModuleId == module.module_id)
                                .OrderBy(f => f.sort_order)
                                .ToList();

                            foreach (var field in moduleFields)
                            {
                                var existingField = module.Fields.FirstOrDefault(f => f.FieldId == field.FieldId);
                                if (existingField != null)
                                {
                                    field.FieldValue = existingField.FieldValue;

                                    if (field.FieldTypeName == "Select (Dropdown)")
                                    {
                                        var masterOptions = objForm.GetFieldOptionsWithSubFields(field.FieldId);

                                        foreach (var opt in masterOptions)
                                        {
                                            var savedOpt = existingField.Options
                                                ?.FirstOrDefault(o => o.OptionId == opt.OptionId
                                                                   || o.OptionValue == opt.OptionValue);

                                            if (savedOpt != null)
                                            {
                                                foreach (var sf in opt.SubFields)
                                                {
                                                    var savedSf = savedOpt.SubFields
                                                        ?.FirstOrDefault(s => s.SubFieldId == sf.SubFieldId);

                                                    if (savedSf != null)
                                                    {
                                                        sf.SubFieldValue = savedSf.SubFieldValue;
                                                    }
                                                }
                                            }
                                        }

                                        field.Options = masterOptions;
                                    }
                                    else
                                    {
                                        field.Options = existingField.Options;
                                    }
                                }
                            }

                            module.Fields = moduleFields;
                        }
                    }

                    empdetails.Modules = empdetails.Modules.OrderBy(m => m.module_id).ToList();

                    return PartialView("_DynamicModulewiseUndertakingFormforUpdate", empdetails);
                }
                else
                {
                    var modules = objForm.GetModulesBySeparationId(separationId)
                                         .Where(m => m.module_id != 0)
                                         .ToList();

                    var fields = objForm.GetFormFieldsBySeparationId(separationId)
                                        .Where(f => f.FieldTypeId != 0)
                                        .ToList();

                    var dependents = objForm.GetNominationDependentsByEmpID(empid);

                    foreach (var module in modules)
                    {
                        module.Fields = fields
                            .Where(f => f.ModuleId == module.module_id)
                            .OrderBy(f => f.sort_order)
                            .ToList();
                    }

                    var model = new ExitDeclarationFormVM
                    {
                        Modules = modules,
                        NominationDetails = dependents
                    };

                    return PartialView("_DynamicModulewiseUndertakingFormforUpdate", model);
                }
            }
            catch (Exception ex)
            {
                return new ContentResult
                {
                    Content = "Error: " + ex.Message + " | " + ex.StackTrace
                };
            }
        }


        [HttpGet]
        public ActionResult GetDropdownOptions(int fieldId)
        {
            var options = objForm.GetDropdownOptionsList(fieldId);
            return Json(new
            {
                success = true,
                options = options
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetSubFields(int fieldId, string optionValue)
        {
            int optionId = int.Parse(optionValue);
            var options = objForm.GetSubFieldsList(optionId);
            return Json(new
            {
                success = true,
                options = options
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateExitForm(ExitDeclarationFormVM request, string actionType)
        {
            var response = objForm.UpdateExitForm(request, actionType);
            return Json(response);
        }

        //public ActionResult LoadUpdateDynamicUndertakingForm(int separationId, int formId)
        //{
        //    try
        //    {
        //        long empidLong = UserManager.User.employeeid;
        //        int empid = (int)empidLong;

        //        var modules = objForm.GetModulesBySeparationId(separationId)
        //                    .Where(m => m.module_id != 0)   // remove "Select"
        //                    .ToList();

        //        var fields = objForm.GetFormFieldsBySeparationId(separationId)
        //                               .Where(f => f.FieldTypeId != 0)     // remove "Select"
        //                               .ToList();

        //        var dependents = objForm.GetNominationDependentsByEmpID(empid);

        //        foreach (var module in modules)
        //        {
        //            module.Fields = fields
        //                            .Where(f => f.ModuleId == module.module_id)
        //                            .OrderBy(f => f.sort_order)
        //                            .ToList();
        //        }

        //        var jsonData = objForm.GetUndertakingForms(formId, null);

        //        var formData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);

        //        ViewBag.FormData = formData.modulewise_details;

        //        var model = new ExitDeclarationFormVM
        //        {
        //            Modules = modules,
        //            NominationDetails = dependents
        //            //modulewise_details = formData
        //        };


        //        return PartialView("_LoadUpdateDynamicUndertakingForm", model);

        //    }
        //    catch (Exception ex)
        //    {
        //        return new ContentResult { Content = "Error: " + ex.Message + " | " + ex.StackTrace };
        //    }
        //}


    }
}