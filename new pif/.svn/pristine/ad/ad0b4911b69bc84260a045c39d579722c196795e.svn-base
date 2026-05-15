using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Helpers;
using ARC.PIForm.Web.ActionFilters;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    
    public class ReferencesController : Controller
    {
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }

        // GET: References/Create
        public ActionResult Create()
        {
            var candidateId = Session["CandidateId"];
            var candidatReferenceDetails = CandidateService.GetCandidateReferenceDetails(Convert.ToInt32(candidateId));
            return View(candidatReferenceDetails);
        }

        [HttpPost]
        public ActionResult Create(string nagvigateUrl)
        {
            if (string.IsNullOrWhiteSpace(nagvigateUrl))
                return RedirectToAction("Create");
            else
                return Redirect(nagvigateUrl);
        }

        [HttpGet]
        public ActionResult CreateReferences(string referenceId)
        {
            try
            {
                var candidateId = Session["CandidateId"];

                var candidatReferenceDetails = CandidateService.GetCandidateReferenceDetails(Convert.ToInt32(candidateId), referenceId);
                var previousEmploymentDetails = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId));
                Logger.Info("References Controller :  CreateReferences method get CandidateService.GetCandidateReferenceDetails");
                if (previousEmploymentDetails.IsNotNull())
                {
                    ViewBag.previousOrganization = previousEmploymentDetails.PreviousEmployments.Select(x =>
                    new SelectListItem()
                    {
                        Text = x.OrganizationName.ToString(),
                        Value = x.OrganizationName.ToString()
                    }
                    ).ToList();
                }
                if (referenceId != string.Empty)
                    ViewBag.ModalTitle = "Edit Professional Reference Details";
                else
                    ViewBag.ModalTitle = "Add Professional Reference Details";
                return View("~/Views/References/_CreateReferences.cshtml", candidatReferenceDetails);
            }
            catch (Exception ex)
            {
                Logger.Error("References Controller: get CreateReferences method" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult CreateReferences(ReferenceDetails referenceDetails)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                var candidateAdminId = Session["CandidateAdminId"];
                if (referenceDetails.IsNotNull())
                {
                    var result = CandidateService.InsertUpdateReferenceDetails(referenceDetails, Convert.ToInt32(candidateId));
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                    Logger.Info("References Controller :  CreateReferences method post CandidateService.InsertUpdateReferenceDetails");
                }
                return RedirectToAction("Create", "References");
            }
            catch (Exception ex)
            {
                Logger.Error("References Controller: post CreateReferences method" + ex.Message);
                return null;
            }
        }

        [HttpGet]
        public ActionResult DeleteReferences(string referenceId)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                if (candidateId.IsNotNull())
                {
                    CandidateService.DeleteProfessionalReferences(Convert.ToInt32(candidateId), referenceId);
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                    Logger.Info("References Controller :  DeleteReferences method delete CandidateService.DeleteProfessionalReferencess");
                }
                return Json("success", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.Error("References Controller: Delete DeleteReferences method" + ex.Message);
                return null;
            }
        }

    }
}
