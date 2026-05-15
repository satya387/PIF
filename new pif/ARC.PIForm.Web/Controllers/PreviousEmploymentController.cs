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
using Arc.SharepointService;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    
    public class PreviousEmploymentController : Controller
    {
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private GraphSharePointService _graphSharePointService;
        public PreviousEmploymentController()
        {
            _graphSharePointService = new GraphSharePointService();
        }

        public PreviousEmploymentController(GraphSharePointService graphSharePointService)
        {
            _graphSharePointService = graphSharePointService;
        }
        // GET: PreviousEmployment/Create
        public ActionResult Create()
        {
            try
            {
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateID = candidateId;
                Logger.Info("PreviousEmployment Controller :  Create method get DEtails");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull() && data.Location.IsNotNull())
                {
                    var previousEmploymentDetails = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId));
                    if (previousEmploymentDetails.ManagerReferences == null ||
                        previousEmploymentDetails.ManagerReferences.Count < 3)
                    {
                        previousEmploymentDetails.ManagerReferences =
                            new List<ManagerReferenceDetails>()
                            {
                                new ManagerReferenceDetails(),
                                new ManagerReferenceDetails(),
                                new ManagerReferenceDetails()
                            };
                    }
                    return View(previousEmploymentDetails);
                    Logger.Info("PreviousEmployment Controller :  Create method get DEtails from CandidateService.GetPreviousEmploymentEntity");
                }
                ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                return View("~/Views/Home/Index.cshtml");
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: Create method" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create(string nagvigateUrl)
        {
            try
            {
                Logger.Info("PreviousEmployment Controller :  Create method to post data");
                if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    return RedirectToAction("Create");
                else
                    return Redirect(nagvigateUrl);
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: Post Create method" + ex.Message);
                return null;
            }
        }

        [HttpGet]
        public ActionResult CreatePreviousEmployMent(int previousEmploymentId)
        {
            try
            {
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var candidateId = Session["CandidateId"];
                var candidateAdminId = Session["CandidateAdminId"];
                Logger.Info("PreviousEmployment Controller :  CreatePreviousEmployMent method to get data");
                PreviousEmploymentEntity employmentDetailsEntity = new PreviousEmploymentEntity();
                employmentDetailsEntity = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId), previousEmploymentId);
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), previousEmploymentId);
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                Logger.Info("PreviousEmployment Controller :  get CandidateService.GetPreviousEmploymentEntity, CandidateService.GetDocumentInfo, CandidateService.GetCandidateDocumentEntity");
                ViewBag.EmployeeTypeId = documentDetails.EmployeeTypeId;
                if (previousEmploymentId > 0)
                    ViewBag.ModalTitle = "Edit Previous Employment Details";
                else
                    ViewBag.ModalTitle = "Add Previous Employment Details";
                if (employmentDetailsEntity.IsNotNull() && data.Location.IsNotNull())
                {
                    employmentDetailsEntity.EmployeeTypeId = documentDetails.EmployeeTypeId;
                    SharepointOps Ops = new SharepointOps();
                    List<CandidateDocuments> ApointmentLetter = doc.FindAll(x => x.FileType.StartsWith("ApointmentLetter"));
                    employmentDetailsEntity.ApointmentLetterFileList = ApointmentLetter;

                    List<CandidateDocuments> OfferLetter = doc.FindAll(x => x.FileType.StartsWith("OfferLetter"));
                    employmentDetailsEntity.OfferLetterFileList = OfferLetter;

                    List<CandidateDocuments> RelievingLetter = doc.FindAll(x => x.FileType.StartsWith("RelievingLetter"));
                    employmentDetailsEntity.RelievingLetterFileList = RelievingLetter;

                    //List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter"));
                    //employmentDetailsEntity.ResignationAcceptanceFileList = ResignationLetter;

                    List<CandidateDocuments> ServiceLetter = doc.FindAll(x => x.FileType.StartsWith("ServiceLetter"));
                    employmentDetailsEntity.ServiceLetterFileList = ServiceLetter;

                    List<CandidateDocuments> SalarySlip = doc.FindAll(x => x.FileType.StartsWith("SalarySlip"));
                    employmentDetailsEntity.SalarySlipFileList = SalarySlip;

                    List<CandidateDocuments> ContractLetter = doc.FindAll(x => x.FileType.StartsWith("ContractLetter"));
                    employmentDetailsEntity.ContractFileList = ContractLetter;

                    List<CandidateDocuments> DeputationLetter = doc.FindAll(x => x.FileType.StartsWith("DeputationLetter"));
                    employmentDetailsEntity.DeputationFileList = DeputationLetter;

                    List<CandidateDocuments> Document = doc.FindAll(x => x.FileType.StartsWith("Document"));
                    employmentDetailsEntity.DocumentsFileList = Document;
                }
                return View("~/Views/PreviousEmployment/_CreatePreviousEmployment.cshtml", employmentDetailsEntity);
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: get CreatePreviousEmployMent method" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult CreatePreviousEmployMent(PreviousEmploymentEntity model)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                var candidateAdminId = Session["CandidateAdminId"];
                int CandidateEmploymentDetailsId = 0;
                Logger.Info("PreviousEmployment Controller :  CreatePreviousEmployMent method to post data");
                if (model.IsNotNull())
                {
                    if (model.CandidateEmploymentDetailsId > 0)
                    {
                        CandidateEmploymentDetailsId = model.CandidateEmploymentDetailsId;
                        CandidateService.UpdatePreviousEmployment(model, Convert.ToInt32(candidateId));
                        Logger.Info("PreviousEmployment Controller :  CreatePreviousEmployMent method CandidateService.UpdatePreviousEmployment");
                    }
                    else
                        CandidateEmploymentDetailsId = CandidateService.InsertPreviousEmployment(model, Convert.ToInt32(candidateId));
                    AddPreviousEmploymentDocument(model, CandidateEmploymentDetailsId);
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                return RedirectToAction("Create", "PreviousEmployment");
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: post CreatePreviousEmployMent method" + ex.Message);
                return null;
            }
        }

        public ActionResult CreatePreviousEmployMentResignationMail(int previousEmploymentId)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                var candidateAdminId = Session["CandidateAdminId"];
                Logger.Info("PreviousEmployment Controller :  CreatePreviousEmployMentResignationMail method to get data");
                PreviousEmploymentEntity employmentDetailsEntity = new PreviousEmploymentEntity();
                employmentDetailsEntity = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId), previousEmploymentId);
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), previousEmploymentId);
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                ViewBag.EmployeeTypeId = documentDetails.EmployeeTypeId;
                Logger.Info("PreviousEmployment Controller :  get CandidateService.GetPreviousEmploymentEntity, CandidateService.GetDocumentInfo, CandidateService.GetCandidateDocumentEntity");
                if (employmentDetailsEntity.IsNotNull())
                {
                    employmentDetailsEntity.EmployeeTypeId = documentDetails.EmployeeTypeId;
                    SharepointOps Ops = new SharepointOps();
                    List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter"));
                    employmentDetailsEntity.ResignationAcceptanceFileList = ResignationLetter;

                }

                return View("~/Views/PreviousEmployment/_CreatePreviousEmployementResignationMail.cshtml", employmentDetailsEntity);
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: get  CreatePreviousEmployMentResignationMail method" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult CreatePreviousEmployMentResignationMail(PreviousEmploymentEntity model)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                var candidateAdminId = Session["CandidateAdminId"];
                int CandidateEmploymentDetailsId = 0;
                //ViewBag.IsResignationLetterUploaded = false;
                if (model.IsNotNull())
                {

                    // CandidateEmploymentDetailsId = CandidateService.InsertPreviousEmployment(model, Convert.ToInt32(candidateId));
                    AddPreviousEmploymentDocumentResignationMail(model, CandidateEmploymentDetailsId);
                    //CheckResignationLetter(model, Convert.ToInt32(candidateId));
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                    Logger.Info("PreviousEmployment Controller :  CreatePreviousEmployMentResignationMail method AddPreviousEmploymentDocumentResignationMail");
                    ViewBag.IsResignationLetterUploaded = true;
                }
                return RedirectToAction("Create", "PreviousEmployment");
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: post CreatePreviousEmployMentResignationMail method" + ex.Message);
                return null;
            }
        }

        [HttpGet]
        public ActionResult DeletePreviousEmployMent(int previousEmploymentId)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                if (candidateId.IsNotNull())
                {
                    CandidateService.DeletePreviousEmployment(Convert.ToInt32(candidateId), previousEmploymentId);
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                    Logger.Info("PreviousEmployment Controller :  DeletePreviousEmployMent method CandidateService.DeletePreviousEmployment");
                }
                return Json("success", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.Error("PreviousEmployment Controller: DeletePreviousEmployMent method" + ex.Message);
                return null;
            }
        }

        public ActionResult ValidateCanidateEmploymentDates(int previousEmployementId, DateTime startDate, DateTime? endDate)
        {
            var candidateId = Session["CandidateId"];
            var result = CandidateService.ValidateCanidateEmploymentDates(Convert.ToInt32(candidateId), previousEmployementId, startDate, endDate);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddPreviousEmploymentDocument(PreviousEmploymentEntity model, int MidwayDocumentDetailsId)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty, rootFolderPath = string.Empty;

            var candidateId = Session["CandidateAdminId"];
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));

            if (candidateId == null)
                return View();
            else
            {
                SharepointOps Ops = new SharepointOps();
                rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                 List<string[]> dbList = new List<string[]>();
                string[] filedetail = new string[3];

                #region Education Documents
                if (documentDetails.EmployeeTypeId == 1)
                {
                    filePath = rootFolderPath + "/" + "Employment";
                    if (model.ApointmentLetter != null)
                    {
                        foreach (HttpPostedFileBase file in model.ApointmentLetter)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(filePath, file, "ApointmentLetter_" + file.FileName);
                                filedetail = UpdateFileDetail(filePath, "ApointmentLetter", file.FileName);
                                dbList.Add(filedetail);
                            }
                        }
                    }
                    //foreach (HttpPostedFileBase file in model.OfferLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "OfferLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "OfferLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    //foreach (HttpPostedFileBase file in model.RelievingLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "RelievingLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "RelievingLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    //foreach (HttpPostedFileBase file in model.ResignationAcceptanceLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    if (model.ServiceLetter != null)
                    {
                        foreach (HttpPostedFileBase file in model.ServiceLetter)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(filePath, file, "ServiceLetter_" + file.FileName);
                                filedetail = UpdateFileDetail(filePath, "ServiceLetter", file.FileName);
                                dbList.Add(filedetail);
                            }
                        }
                    }

                    //foreach (HttpPostedFileBase file in model.SalarySlip)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "SalarySlip_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "SalarySlip", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}

                    //foreach (HttpPostedFileBase file in model.Documents)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "Document_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "Document", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}


                }
                if (documentDetails.EmployeeTypeId == 2)
                {
                    filePath = rootFolderPath + "/" + "Employment";
                    //foreach (HttpPostedFileBase file in model.ContractLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ContractLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ContractLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}


                    //foreach (HttpPostedFileBase file in model.ResignationAcceptanceLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}

                    foreach (HttpPostedFileBase file in model.Documents)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "Document_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "Document", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }

                }
                foreach (string[] item in dbList)
                {
                    CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, MidwayDocumentDetailsId);
                }
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                #endregion
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                return RedirectToAction("Create");
            }
            //return null;
        }
        public ActionResult AddPreviousEmploymentDocumentResignationMail(PreviousEmploymentEntity model, int MidwayDocumentDetailsId)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty, rootFolderPath = string.Empty;

            var candidateId = Session["CandidateAdminId"];
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));

            if (candidateId == null)
                return View();
            else
            {
                SharepointOps Ops = new SharepointOps();
                rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                List<string[]> dbList = new List<string[]>();
                string[] filedetail = new string[3];

                #region Education Documents
                if (documentDetails.EmployeeTypeId == 1)
                {
                    filePath = rootFolderPath + "/" + "Employment";
                    //foreach (HttpPostedFileBase file in model.ApointmentLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ApointmentLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ApointmentLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    //foreach (HttpPostedFileBase file in model.OfferLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "OfferLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "OfferLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    //foreach (HttpPostedFileBase file in model.RelievingLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "RelievingLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "RelievingLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}
                    foreach (HttpPostedFileBase file in model.ResignationAcceptanceLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                    //foreach (HttpPostedFileBase file in model.ServiceLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ServiceLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ServiceLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}

                    //foreach (HttpPostedFileBase file in model.SalarySlip)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "SalarySlip_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "SalarySlip", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}

                    //foreach (HttpPostedFileBase file in model.Documents)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "Document_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "Document", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}


                }
                if (documentDetails.EmployeeTypeId == 2)
                {
                    filePath = rootFolderPath + "/" + "Employment";
                    //foreach (HttpPostedFileBase file in model.ContractLetter)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "ContractLetter_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "ContractLetter", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}


                    foreach (HttpPostedFileBase file in model.ResignationAcceptanceLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }

                    //foreach (HttpPostedFileBase file in model.Documents)
                    //{
                    //    if (file != null)
                    //    {
                    //        _graphSharePointService.UploadDoc(filePath, file, "Document_" + file.FileName);
                    //        filedetail = UpdateFileDetail(filePath, "Document", file.FileName);
                    //        dbList.Add(filedetail);
                    //    }
                    //}

                }
                foreach (string[] item in dbList)
                {
                    CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, MidwayDocumentDetailsId);
                }
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                #endregion
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                return RedirectToAction("Create");
            }
            //return null;
        }
        public string[] UpdateFileDetail(string filePath, string fileType, string fileName)
        {
            string[] fileDetail = new string[3];

            fileDetail[0] = filePath;
            fileDetail[1] = fileType;
            fileDetail[2] = fileType + "_" + fileName;
            return fileDetail;
        }
        public ActionResult SavePrevExpinMonths(string expInMonths)
        {
            var candidateId = Session["CandidateId"];
            var result =CandidateService.SavePrevExpinMonths(expInMonths, Convert.ToInt32(candidateId));
            //return RedirectToAction("Create");
            if(result==1)
            return Json("Data saved successfully", JsonRequestBehavior.AllowGet);
            else
            return Json("Error Occured while procesign the request", JsonRequestBehavior.AllowGet);

        }
        /// <summary>
        /// To check Resigantion letter is uploaded OR not
        /// </summary>
        /// <returns></returns>
        public JsonResult CheckResignationLetter()
        {
            var IsCheckResignationLetter = CandidateService.GetResignationLetterUploaded(Convert.ToInt32(Session["CandidateAdminId"]));
            return Json(IsCheckResignationLetter, JsonRequestBehavior.AllowGet);
        }
    }

}
