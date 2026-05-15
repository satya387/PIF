using ARC.PIForm.Model;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model.Helpers;
using Arc.SharepointService;
using System.IO;

namespace ARC.PIForm.Web.Controllers.INSPC
{
    public class PersonalInfoController : Controller
    {
        private CandidateService _candidateService;
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }

        // GET: PersonalInfo
        public ActionResult Index()
        {
            return View();
        }

        // GET: Piform/Create
        public ActionResult Create()
        {
            ViewBag.educationList = CandidateService.GetEducationList();
            ViewBag.stateList = CandidateService.GetStateList();
            var candidateAdminId = Session["CandidateAdminId"];

            int candidateId;
            var personalInformationEntity = CandidateService.GetSPCCandidateViewData(Convert.ToInt32(candidateAdminId), out candidateId);

            Session["CandidateId"] = candidateId;

            return View(personalInformationEntity);
        }

        // POST: Piform/Create
        [HttpPost]
        public ActionResult Create(SPCPersonalInformationEntity personalInformation, string nagvigateUrl)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            var candidateId = Session["CandidateId"];

            var result = CandidateService.InsertCandidate(personalInformation, Convert.ToInt32(candidateAdminId), Convert.ToInt32(candidateId));
            Session["CandidateId"] = result.CandidateId;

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

        public ActionResult Details()
        {
            var candidateId = Session["CandidateId"];
            ViewBag.CandidateId = candidateId;
            var candidateAdminId = Session["CandidateAdminId"];
            var spcCandidateViewModel = new SPCCandidateViewModel()
            {
                CandidateDetails = CandidateService.GetINSPCCandidateDetails(Convert.ToInt32(candidateId)),
                PIFCanidateValidations = CandidateService.GetCandidatePIFTabValidations(Convert.ToInt32(candidateAdminId)),
                Documents = GetCandidateDocumentDetails(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId))
            };
            return View(spcCandidateViewModel);
        }

        // POST: PersonalInfo/Submit
        public ActionResult Submit(FormCollection formCollection)
        {
            var submittedLocation = formCollection["txtSubmittedLocation"];
            var candidateAdminId = Session["CandidateAdminId"];
            var candidateId = Session["CandidateId"];
            var result = CandidateService.UpdateCandidateAdminStatus(Convert.ToInt32(candidateAdminId),
                submittedLocation);
            if (result)
            {
                var candidateDetails = CandidateService.GetCandidateDetailsFromAdminId(Convert.ToInt32(candidateAdminId));
                CandidateService.CandidatePIFStatusUpdateAlert(candidateDetails.FirstName + " " + candidateDetails.LastName);

                ViewBag.Message = "The details are submitted successfully for further process. Thank you!.";
                return View("~/Views/Home/Index.cshtml");
            }
            return Details();
        }

        public CandidateDocumentsEntity GetCandidateDocumentDetails(int cId, int cAdminId)
        {
            int candidateId = cId;
            int candidateAdminId = cAdminId;
            int candidate_Id;

            //var candidateDetails = CandidateService.GetCandidateDetails(Convert.ToInt32(candidateId));
            //var candidateAdminDetails = CandidateService.GetCandidateAdminByCandidateAdmin(Convert.ToInt32(candidateAdminId));
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));

            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty;
            if (documentDetails != null)
            {
                filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + documentDetails.Name + "_" + Session["CandidateAdminId"] + "/" + "Personal";
            }
            SharepointOps Ops = new SharepointOps();


            //List<string[]> list = Ops.ListFilesbyName(filePath,"");// UploadDoc(filePath, stream, file.FileName); 

            //documentDetails.PassportFileList = list.Find(x=>x.passportlist;

            List<CandidateDocuments> passportlist = doc.FindAll(x => x.FileType.StartsWith("Passport")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.PassportFileList = passportlist;

            List<CandidateDocuments> adharlist = doc.FindAll(x => x.FileType.StartsWith("Adhar")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.AdharFilesList = adharlist;

            List<CandidateDocuments> panList = doc.FindAll(x => x.FileType.StartsWith("Pan")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.PanFilesList = panList;

            List<CandidateDocuments> cvList = doc.FindAll(x => x.FileType.StartsWith("CV")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.CVFileList = cvList;

            List<CandidateDocuments> photolist = doc.FindAll(x => x.FileType.StartsWith("Photo")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.PhotoList = photolist;

            List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.RAFileList = raList;

            List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.EBFileList = ebList;

            //contact

            List<CandidateDocuments> RA = doc.FindAll(x => x.FileType.StartsWith("RA")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.RAFileList = RA;

            List<CandidateDocuments> EB = doc.FindAll(x => x.FileType.StartsWith("EB")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.EBFileList = EB;

            //Education

            List<CandidateDocuments> tenth = doc.FindAll(x => x.FileType.StartsWith("Tenth")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.TenthFileList = tenth;

            List<CandidateDocuments> Twelth = doc.FindAll(x => x.FileType.StartsWith("Twelth")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.TwelthFileList = Twelth;

            List<CandidateDocuments> BEList = doc.FindAll(x => x.FileType.StartsWith("BE")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.BEFileList = BEList;

            List<CandidateDocuments> diploma = doc.FindAll(x => x.FileType.StartsWith("Diploma")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.DiplomaFileList = diploma;

            List<CandidateDocuments> highers = doc.FindAll(x => x.FileType.StartsWith("Higher")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.HigherFileList = highers;

            List<CandidateDocuments> OtherEducation = doc.FindAll(x => x.FileType.StartsWith("OtherEducation")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.OtherEducationFileList = OtherEducation;

            //empoyment
            List<CandidateDocuments> ApointmentLetter = doc.FindAll(x => x.FileType.StartsWith("ApointmentLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.ApointmentLetterFileList = ApointmentLetter;

            List<CandidateDocuments> OfferLetter = doc.FindAll(x => x.FileType.StartsWith("OfferLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.OfferLetterFileList = OfferLetter;

            List<CandidateDocuments> RelievingLetter = doc.FindAll(x => x.FileType.StartsWith("RelievingLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.RelievingLetterFileList = RelievingLetter;

            List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.ResignationAcceptanceFileList = ResignationLetter;

            List<CandidateDocuments> ServiceLetter = doc.FindAll(x => x.FileType.StartsWith("ServiceLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.ServiceLetterFileList = ServiceLetter;

            List<CandidateDocuments> SalarySlip = doc.FindAll(x => x.FileType.StartsWith("SalarySlip")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.SalarySlipFileList = SalarySlip;

            List<CandidateDocuments> ContractLetter = doc.FindAll(x => x.FileType.StartsWith("ContractLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.ContractFileList = ContractLetter;

            List<CandidateDocuments> DeputationLetter = doc.FindAll(x => x.FileType.StartsWith("DeputationLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.DeputationFileList = DeputationLetter;

            List<CandidateDocuments> WriteUpLetter = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.WriteUpFileList = WriteUpLetter;

            List<CandidateDocuments> LOA = doc.FindAll(x => x.FileType.StartsWith("LOA")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
            documentDetails.LOAFileList = LOA;

            //personalInformationEntity.fileList = list;
            return documentDetails;
        }

    }
}