using System.Web.Mvc;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using System;

namespace ARC.PIForm.Web.Controllers.Admin
{
    public class RequestController : Controller
    {

        const string PIFormLink = "Home/Index?id=";

        private CandidateService _candidateService;
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }

        public ActionResult Index()
        {
            ViewBag.AccountList = CandidateService.GetAccountList();
            return View("Create");
        }

        [HttpPost]
        public ActionResult GenerateLink(NewCandidate model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Create");
                }
                else
                {
                    ModelState.Clear();
                    ViewBag.Message = CandidateService.GetCandidatePIFormUrl(ref model);
                    model.PIFormLink = string.Format("{0}://{1}{2}{3}{4}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"),
                        PIFormLink, model.UniqueId);

                    //TempData.Keep();
                    ViewBag.AccountList = CandidateService.GetAccountList();

                    return View("Create", model);
                }
            }
            catch(Exception ex)
            {
                return View("Create");
            }
        }
    }
}