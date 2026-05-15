using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model;
using ARC.PIForm.Service.Services;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Model.Helpers;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    public class HomeController : Controller
    {
        private CandidateService _candidateService;
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        public ActionResult Index()
        {
            try
            {
                var query = Request.QueryString.Count > 0 ? Request.QueryString.GetValues(0) : null;
                var candidateAdmin = query.IsNotNull() ? CandidateService.IsUniqeIdentifierValid(query.FirstOrDefault()) : null;
                var validationErrors = CandidateValidation(candidateAdmin);

                if (string.IsNullOrEmpty(validationErrors))
                {
                    Session["CandidateAdminId"] = candidateAdmin != null ? candidateAdmin.CandidateAdminId : 0;
                    var id = (int)Session["CandidateAdminId"];
                    var data = CandidateService.GetCandidateLocation(id);
                    var Location = data.Location;
                    if (Location == "India")
                    {
                        Logger.Info("Home Controller : Index page India");
                        Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
                        ViewBag.NavigateLink = candidateAdmin.EmployeeTypeId == (int)Enums.EmployeeType.Employee ? "/Piform/Create" : "/PersonalInfo/Create";
                        ViewBag.ButtonText = candidateAdmin.Status == Enums.Statuses.Created.ToString() ? "Start" : "Continue";
                    }
                    else if (Location == "USA")
                    {
                        Logger.Info("Home Controller : Index page USA");
                        Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
                        ViewBag.NavigateLink = candidateAdmin.EmployeeTypeId == (int)Enums.EmployeeType.Employee ? "/Piform1/Create" : "/PersonalInfo/Create";
                        ViewBag.ButtonText = candidateAdmin.Status == Enums.Statuses.Created.ToString() ? "Start" : "Continue";

                    }
                    else if (Location == "Canada" || Location == "Armenia" || Location == "Romania" || Location == "Argentina")
                    {
                        Logger.Info("Home Controller : Index page Canada or Armenia or Romania");
                        Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
                        ViewBag.NavigateLink = candidateAdmin.EmployeeTypeId == (int)Enums.EmployeeType.Employee ? "/Piform2/Create" : "/PersonalInfo/Create";
                        ViewBag.ButtonText = candidateAdmin.Status == Enums.Statuses.Created.ToString() ? "Start" : "Continue";
                    }
                    else if (Location == "Mexico")
                    {
                        Logger.Info("Home Controller : Index page Mexico");
                        Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
                        ViewBag.NavigateLink = candidateAdmin.EmployeeTypeId == (int)Enums.EmployeeType.Employee ? "/Piform3/Create" : "/PersonalInfo/Create";
                        ViewBag.ButtonText = candidateAdmin.Status == Enums.Statuses.Created.ToString() ? "Start" : "Continue";
                    }
                    else if (Location == "Philippines")
                    {
                        Logger.Info("Home Controller : Index page USA");
                        Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
                        ViewBag.NavigateLink = candidateAdmin.EmployeeTypeId == (int)Enums.EmployeeType.Employee ? "/Piform4/Create" : "/PersonalInfo/Create";
                        ViewBag.ButtonText = candidateAdmin.Status == Enums.Statuses.Created.ToString() ? "Start" : "Continue";
                    }
                    else
                    {
                        ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                        return View("~/Views/Home/Index.cshtml");
                    }
                    Session["Location1"] = Location;
                    Session["DisplayReferenceTab"] = CandidateService.GetMenuItems(Convert.ToInt32(Session["CandidateAdminId"])).DisplayReferenceTab;
                    return View("~/Views/Home/LandingPage.cshtml");
                }
                Logger.Info("Home Controller : Index page");
                ViewBag.Message = validationErrors;
                return View();
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
                
            }
        }

        public ActionResult SessionExpired()
        {
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View();
        }

        private static string CandidateValidation(CandidateAdmin candidateAdmin)
        {
            if (candidateAdmin.IsNotNull())
            {
                if (candidateAdmin.IsLocked)
                    return Enums.LinkValidationMessage.Locked.GetDescription();

                if (candidateAdmin.IsDeleted)
                    return Enums.LinkValidationMessage.Deleted.GetDescription();

                if (DateTime.Now.Date > candidateAdmin.ExpiryDate.Date)
                    return Enums.LinkValidationMessage.Expired.GetDescription();

                if (candidateAdmin.IsBGV && (candidateAdmin.BGVStatus == Enums.Statuses.InProgress.ToString() || candidateAdmin.BGVStatus == Enums.Statuses.Rejected.ToString()))
                    return string.Empty;

                if (candidateAdmin.BGVStatus == Enums.Statuses.Submitted.ToString()
                    || candidateAdmin.BGVStatus == Enums.Statuses.Approved.ToString()
                    || candidateAdmin.BGVStatus == Enums.Statuses.EmployeeCreated.ToString())
                    return Enums.LinkValidationMessage.Submitted.GetDescription();


                if (candidateAdmin.Status == Enums.Statuses.Submitted.ToString()
                    || candidateAdmin.Status == Enums.Statuses.Approved.ToString()
                    || candidateAdmin.Status == Enums.Statuses.EmployeeCreated.ToString())
                    return Enums.LinkValidationMessage.Submitted.GetDescription();

                return string.Empty;
            }
            return Enums.LinkValidationMessage.Invalid.GetDescription();
        }

        [HttpGet]
        public JsonResult GetMenu()
        {
            var candidateAdminId = Convert.ToInt32(Session["CandidateAdminId"]);
            if (candidateAdminId != 0)
            {
                var menuDetails = CandidateService.GetMenuItems(candidateAdminId);
                return Json(menuDetails, JsonRequestBehavior.AllowGet);
            }
            return null;
        }

    }
}
