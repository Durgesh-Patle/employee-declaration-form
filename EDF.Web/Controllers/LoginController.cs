using EDF.Web.DataAccessLayer;
using EDF.Web.DataAccessLayer.HOD;
using EDF.Web.Models;
using ITASSET.Controllers.WebControllers;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Web.Mvc;

namespace EDF.Web.Controllers
{
    public class LoginController : Controller
    {
        DalForm5 objForm = new DalForm5();
        DalForm2A objForm2A = new DalForm2A();
        DalLogin objlogin = new DalLogin();
        DalNonDisclosureForm objnonDisForm = new DalNonDisclosureForm();
        DalAffirComplianceObl obj = new DalAffirComplianceObl();
        DalQueGiftReward objRwd = new DalQueGiftReward();
        AntiBriberyDec anti = new AntiBriberyDec();
        HodANtibriberydec hodanti = new HodANtibriberydec();
        DALFromAffirmationCompliance objAffirmation = new DALFromAffirmationCompliance();
        DalAnnDeclDealWithConfOfIntrst ConfOfIntrstObj = new DalAnnDeclDealWithConfOfIntrst();
        DalAntiFroudDecl_HOD antiFroudHod = new DalAntiFroudDecl_HOD();
        DALFormAnnualFraudDeclaration dALFormAnnual = new DALFormAnnualFraudDeclaration();
        DALFormConOfIntrestHOD dALFormConOfIntrestHOD = new DALFormConOfIntrestHOD();
        CODEOFETHICS dalCodeOfEthics = new CODEOFETHICS();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        // public ActionResult Index(string login_id)
        //{
        //    Login userlg = new Login();

        //    if (string.IsNullOrEmpty(login_id) && Request.Url.Host.Contains("localhost"))
        //    {
        //        //login_id = "1497";
        //        //login_id = "2941";
        //        //login_id = "2020";
        //        //login_id = "1548";
        //        //login_id = "4142";
        //        //login_id = "4119";
        //        // login_id = "0684";
        //        //login_id = "3576";
        //        //login_id = "2941";

        //        //login_id = "4421"; //only for hod
        //        //login_id = "4516"; // only for hod
        //        //login_id = "4244"; // only for hod
        //        //login_id = "2510"; // only for hod

        //        var encemp = Login.encrypt(login_id);
        //        Session["login_user"] = Login.encrypt(login_id);

        //        var result = objlogin.GetLoginEmpDetails(login_id);

        //        //result = null;

        //        //if (result == null)
        //        //{
        //        //    return RedirectToAction("AccessDenied", "Main");
        //        //}

        //        Session["UserDetails"] = JsonConvert.SerializeObject(result);

        //        //Session["employeecode"] = result.employeecode;
        //        //Session["employeename"] = result.employeename;
        //        return RedirectToAction("Index", "Main");

        //    }
        //    else
        //    {
        //        Session["login_user"] = login_id;
        //        //Uncomment before PRODUCTION publish-
        //        //login_id = Login.Decrypt(Request.QueryString["login_id"]);
        //        CommonHelper.write_log("loginid :" + login_id);
        //        var test = Login.encrypt(login_id);
        //        var result = objlogin.GetLoginEmpDetails(login_id);
        //        CommonHelper.write_log("loginid :" + result.employeeid);

        //        if (result.employeeid == 0)
        //        {
        //            return RedirectToAction("AccessDenied", "Main");
        //        }

        //        Session["UserDetails"] = JsonConvert.SerializeObject(result);

        //        //Session["employeecode"] = result.employeecode;
        //        //Session["employeename"] = result.employeename;

        //    }
        //    SessionObject obj = new SessionObject();

        //    return RedirectToAction("Index", "Main");

        //}

        public ActionResult Index(string login_id)
        {
            Login userlg = new Login();
            //login_id = "3576";
            //login_id = "4119"; //hr
            //login_id = "3010"; //hod
            //login_id = "2941"; //emp
            //login_id = "3010"; //hod

            Session["login_user"] = login_id;

            //Uncomment before PRODUCTION publish-
            //login_id = Login.Decrypt(Request.QueryString["login_id"]);
            CommonHelper.write_log("loginid :" + login_id);
            var test = Login.encrypt(login_id);
            var result = objlogin.GetLoginEmpDetails(login_id);
            CommonHelper.write_log("loginid :" + result.employeeid);

            if (result.employeeid == 0)
            {
                return RedirectToAction("AccessDenied", "Main");
                //return RedirectToAction("Index", "Main");
            }

            Session["UserDetails"] = JsonConvert.SerializeObject(result);
            Session["UserCode"] = result.employeecode;
            //NISM validation
            Session["UserDept"] = result.department;
            //Session["employeecode"] = result.employeecode;
            //Session["employeename"] = result.employeename;

            //}
            SessionObject obj = new SessionObject();

            return RedirectToAction("Index", "Main");

        }

        public JsonResult EligibilityCheck()
        {
            string employeecode = UserManager.User.employeecode;
            string department = UserManager.User.department;
            var eligibilityCount = objForm.GetEmployeeElgPrd(employeecode).Count();

            var elgibForm2ACount = objForm2A.GetEmployeeElgPrd2A(employeecode).Count();

            var elgibNonDisFormCount = objnonDisForm.GetNonDisFormElgPrd(employeecode).Count();
            var AffirCompOblFormCount = obj.GetEmployeeElgPrdAffirComplianceOblig(employeecode).Count();
            var QtrlyDecFrmCount = objRwd.GetEmployeeElgPrdQtrlyGiftForm(employeecode).Count();
            var AntibrdeclEmp = anti.GetEmployeeElgPrdAntiBribery(employeecode).Count();
            var hodantibr = hodanti.GetEmployeeElgPrdAntiBribery(employeecode).Count();
            var AffConFrmCount = objAffirmation.GetEmployeeElgPrdAffirCompliance(employeecode).Count();
            var AnnDeclDealConflCount = ConfOfIntrstObj.GetEmployeeElgAnnDeclForm(employeecode).Count();
            var AnnFraudDecFrmCount = dALFormAnnual.GetEmployeeElgPrdAnnFraudDeclaration(employeecode).Count();
            var AntiFroudHodCount = antiFroudHod.GetHodElgPrdAntiFroudDecl(employeecode).Count();
            var ConOfIntHODFrmCount = dALFormConOfIntrestHOD.GetHodElgPrdConOfIntrest(employeecode).Count();
            var codeOfEthicsFrmCount = dalCodeOfEthics.GetEmployeeElgPrdCODEOFETHICS(employeecode).Count();
            var is_HodCheack = objlogin.cheackHodStatus(employeecode);

            // Undertaking Form
            var is_FNFInitiated = objlogin.CheckIsFNFInitiated(employeecode);

            //NISM validation
            var is_NISMAvail = objlogin.CheckNISMEligibility(employeecode, department);
            var is_quaterlylbr = objlogin.GetActiveQuaterlyLbrRoleType(employeecode);


            return Json(new { countForm5 = Convert.ToString(eligibilityCount), 
                countForm2A = Convert.ToString(elgibForm2ACount), 
                elgibNonDisFormCount = Convert.ToString(elgibNonDisFormCount), 
                affirCompOblFormCount = Convert.ToString(AffirCompOblFormCount),
                qtrlyDecFrmCount = Convert.ToString(QtrlyDecFrmCount), 
                countAntibrdeclEmp = Convert.ToString(AntibrdeclEmp), 
                hodantibribery = Convert.ToString(hodantibr), 
                AffConFrmCounts = Convert.ToString(AffConFrmCount), 
                AnnDeclDealConflCounts = Convert.ToString(AnnDeclDealConflCount),
                AntiFroudHodCounts = Convert.ToString(AntiFroudHodCount),
                AnnFraudDecFrmCounts = Convert.ToString(AnnFraudDecFrmCount), 
                ConOfIntHODFrmCounts = Convert.ToString(ConOfIntHODFrmCount), 
                codeOfEthicsFrmCounts = Convert.ToString(codeOfEthicsFrmCount), 
                is_Hod = is_HodCheack,
                is_NISMAvail = is_NISMAvail,
                is_quaterlylbr = is_quaterlylbr,
                is_FNFInitiated = is_FNFInitiated
            });
        }

        public ActionResult Logout()
        {
            string empCode = UserManager.User.employeecode;

            if (empCode != null)
            {
                //string empcode = employeeDetail.employeeCode;
                string encryptedEmpCode = Login.encrypt(empCode);
                Session.Clear();
                Session.Abandon();
                //string logOutUrl = "https://eba.utiamc.com/Home/Logout?emp_code=" + encryptedEmpCode;
                //string logOutUrl = "http://localhost:50454/";
                //string logOutUrl = "https://edforms.cylsysuat.com/";
                string logOutUrl = "https://edf-uat.utiamc.com/";
                return Redirect(logOutUrl);
            }
            //return Redirect("https://eba.utiamc.com/Home/Logout");

            // For Cylsys UAT
            //return Redirect("https://edforms.cylsysuat.com/");

            // For UTI UAT 
            return Redirect("https://edf-uat.utiamc.com/");

            //For Local
            //return Redirect("http://localhost:50454/");
        }
    }
}