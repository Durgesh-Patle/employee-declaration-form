using EDF.Web.DataAccessLayer;
using EDF.Web.Models;
using EDF.Web.Models.Form;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    public class AffComplianceOblController : Controller
    {
        // GET: AffComplianceObl

        DalAffirComplianceObl obj = new DalAffirComplianceObl();
        public ActionResult Index()
        {
            string employeecode = UserManager.User.employeecode;
            var result = obj.GetEmpComlianceAggrementDetails(employeecode);
            Session["curr_elg_period"] = "";


            return View(result);
        }

        public ActionResult Item()
        {
            string employeecode = UserManager.User.employeecode;
            ViewBag.AsOnDate = obj.GetEmployeeElgPrdAffirComplianceOblig(employeecode);
            Session["curr_elg_period"] = ViewBag.AsOnDate[0].action_date_1;
            return View();
        }

        [HttpPost]
        public JsonResult Add()
        {
            try
            {
                ResponseModel objResponse = new ResponseModel();

                // Step 1: Get the form data (JSON data)
                var formData = Request.Form["jsonData"];

                // Step 2: Deserialize the JSON into your main model (AffirEmpComplianceOblModel)
                var objModel = JsonConvert.DeserializeObject<AffirEmpComplianceOblModel>(formData);

                // Step 3: Process the uploaded files
                var fileCount = Request.Files.Count; // Get the total count of uploaded files
                for (int i = 0; i < fileCount; i++)
                {
                    Guid filePrefixguid = Guid.NewGuid();
                    HttpPostedFileBase file = Request.Files[i]; // Use HttpPostedFileBase
                    if (file != null && file.ContentLength > 0)
                    {
                        //here checking the file is password protected or not?

                        string fileExtension = Path.GetExtension(file.FileName).ToLower();

                        using (var stream = file.InputStream)
                        {
                            bool isProtected = Helper.IsFilePasswordProtected(stream, fileExtension);

                            if (isProtected)
                            {
                                objResponse.Status = false;
                                objResponse.Message = "Password-protected files are not allowed.";
                                return Json(objResponse);
                            }
                        }

                        //end protected code

                        string fileNamePrefix = $"{UserManager.User.employeecode}_{filePrefixguid}_";
                        // Define the path where the file will be saved
                        string path = Server.MapPath("~/UploadFiles/FormFiles/") + fileNamePrefix + file.FileName;
                        file.SaveAs(path);

                        // Update the corresponding EmployeeAgreementDetails with file info
                        if (i < objModel.AggrementDetails.Count)
                        {

                            objModel.AggrementDetails[i].FileName = fileNamePrefix + file.FileName;
                            objModel.AggrementDetails[i].FileUrl = path; // Store the relative or absolute URL
                        }
                    }
                }

                // Step 4: Set additional data (e.g., CreatedBy, CreatedDate)
                foreach (var agreement in objModel.AggrementDetails)
                {
                    agreement.Employeecode = UserManager.User.employeecode; // Link employeecode to each agreement
                    agreement.CreatedBy = UserManager.User.employeecode; // Or another identifier
                    agreement.CreatedDate = DateTime.Now; // Set creation date
                }

                // Step 5: Add additional logic for saving to the database
                objModel.ActionDate = (DateTime?)Session["curr_elg_period"];
                objModel.Employeecode = UserManager.User.employeecode;

                var result = obj.AddAffrEmpCompObligationData(objModel);

                return Json(result);
            }
            catch (Exception ex)
            {
                // Handle any errors
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        public ActionResult DownloadFile(string fileName)
        {
            // Define the file path (e.g., located in the "Content/files" directory)
            string filePath = Path.Combine(Server.MapPath("~/UploadFiles/FormFiles/"), fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return HttpNotFound(); // Return 404 if file doesn't exist
            }

            // Get the file's bytes
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

            // Set the correct content type based on file extension
            string contentType;
            if (fileName.EndsWith(".pdf"))
            {
                contentType = "application/pdf";
            }
            else if (fileName.EndsWith(".docx"))
            {
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; // For .docx
            }
            else if (fileName.EndsWith(".doc"))
            {
                contentType = "application/msword"; // For .doc
            }
            else
            {
                return new HttpStatusCodeResult(400, "Unsupported file type.");
            }
            // Return the file as a download
            return File(fileBytes, contentType, fileName);
        }
    }
}