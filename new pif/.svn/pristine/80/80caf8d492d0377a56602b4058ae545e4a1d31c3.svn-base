using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using ARC.PIForm.Model.Helpers;
using ARC.PIForm.Model;
using ARC.PIForm.Web.ActionFilters;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    
    public class AdditionalDetailsController : Controller
    {
        private CandidateService _candidateService;
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);

        public ActionResult Create()
        {
            var candidateAdminId = Session["CandidateAdminId"];
            var candidateId = Session["CandidateId"];
            if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
            {
                var candidateAdditionalDetails = CandidateService.GetCandidateAdditionalDetails(Convert.ToInt32(candidateId));

                return View(candidateAdditionalDetails);
            }
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View("~/Views/Home/Index.cshtml");
        }

        [HttpPost]
        public ActionResult Create(AdditionalDetailsEntity additionalDetailsEntity, string nagvigateUrl)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var candidateId = Session["CandidateId"];
                    var candidateAdminId = Session["CandidateAdminId"];
                    Logger.Info("AdditionalDetails Controller : Create method to post data");
                    if (additionalDetailsEntity.AdditionalDetailsEntityId > 0)
                    {
                        CandidateService.UpdateCandidateAdditionalDetails(Convert.ToInt32(candidateId), additionalDetailsEntity);
                    }
                    else
                    {
                        CandidateService.InsertAdditionalDetails(additionalDetailsEntity, Convert.ToInt32(candidateId));
                    }

                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        return RedirectToAction("Create");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
                else
                {
                    return View(additionalDetailsEntity);
                }
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
            

        }
    }
}
