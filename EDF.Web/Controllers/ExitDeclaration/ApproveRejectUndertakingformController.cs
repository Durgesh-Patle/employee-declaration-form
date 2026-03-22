using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EDF.Web.DataAccessLayer.ExitDeclaration;
using EDF.Web.Models;
using EDF.Web.Models.ExitDeclaration;

namespace EDF.Web.Controllers.ExitDeclaration
{
    public class ApproveRejectUndertakingformController : Controller
    {
        DALUndertakingForm objForm = new DALUndertakingForm();
        DALApproveRejectUndertakingform objAppRej = new DALApproveRejectUndertakingform();

        // GET: ApproveRejectUndertakingform
        //public ActionResult Index()
        //{
        //    return View();
        //}

        public ActionResult UndertakingFormsEmpList()
        {
            var res = objAppRej.GetUndertakingFormList();
            return View(res);
        }

        //public ActionResult ApproveRejectUndertakingForm(int id, string empcd)
        //{
        //    var jsonData = objForm.GetUndertakingFormsforAppRej(id, empcd);
        //    ViewBag.GetModuleNames = objForm.GetModuleNames();
        //    ViewBag.seprationType = objForm.GetSeprationType();

        //    var formData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);

        //    return View(formData);
        //}

        public ActionResult ApproveRejectUndertakingForm(int id, string empcd)
        {
            try
            {
                var jsonData = objForm.GetUndertakingFormsforAppRej(id, empcd);
                var formData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);
                var employee = formData.employee_details;

                int separationId = Convert.ToInt32(employee.sepration_type);
                long empidLong = UserManager.User.employeeid;
                int empid = (int)empidLong;

                var modules = objForm.GetModulesBySeparationId(separationId)
                                     .Where(m => m.module_id != 0).ToList();

                var allFields = objForm.GetFormFieldsBySeparationId(separationId)
                                       .Where(f => f.FieldTypeId != 0).ToList();

                var dependents = objForm.GetNominationDependentsByEmpID(empid);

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
                    Modules = modules,
                    NominationDetails = dependents
                };

                ViewBag.EmployeeDetails = employee;
                ViewBag.seprationType = objForm.GetSeprationType();
                ViewBag.IsApproved = employee.IsApproved;
                ViewBag.IsDemise = employee.is_demise_case;

                return View(model);
            }
            catch (Exception ex)
            {
                return new ContentResult
                {
                    Content = "Error: " + ex.Message + " | StackTrace: " + ex.StackTrace
                };
            }
        }

        [HttpPost]
        public JsonResult ApproveRejectUndertakingFrm(int id, string empcd, string isApproved, string remarks)
        {
            try
            {
                bool approved = isApproved == "true" || isApproved == "True";
                //var result = objForm.ApproveRejectUndertakingFrm(id, empcd, approved, remarks);
                var result = objAppRej.UndertakingFormAppRejAction(id, empcd, approved, remarks);
                //return Json(new
                //{
                //    Status = result,
                //    Message = approved ? "Approved successfully." : "Rejected successfully."
                //});

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = ex.Message });
            }
        }

    }
}