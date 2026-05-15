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
    
    public class EducationDetailsController : Controller
    {
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private GraphSharePointService _graphSharePointService;
        public EducationDetailsController()
        {
            _graphSharePointService = new GraphSharePointService();
        }

        public EducationDetailsController(GraphSharePointService graphSharePointService)
        {
            _graphSharePointService = graphSharePointService;
        }
        //
        public ActionResult Create()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                var Location = Convert.ToString(Session["Location1"]);
                Logger.Info("EducationalDetais  Controller : Create method to Get Details");
                if (candidateId.IsNotNull())
                {
                    if (Location == "India")
                    {
                        var educationalDetailsEntity = CandidateService.GetEducationalDetailsEntity(Convert.ToInt32(candidateId));

                        return View(educationalDetailsEntity);
                    }
                    else
                    {
                        var educationalDetailsEntity = CandidateService.GetEducationalDetailsEntityUSA(Convert.ToInt32(candidateId));
                        return View(educationalDetailsEntity);
                    }
                }
                ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                return View("~/Views/Home/Index.cshtml");
            }
            catch(Exception ex)
            {
                Logger.Error("EducationalDetais  Controller : Create method" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create(string nagvigateUrl)
        {
            Logger.Info("EducationalDetais  Controller : Create method to post Data");
            if (string.IsNullOrWhiteSpace(nagvigateUrl))
                return RedirectToAction("Create");
            else
                return Redirect(nagvigateUrl);
        }

        [HttpGet]
        public ActionResult CreateEducation(int educationId)
        {
            try
            {
                var educationList = CandidateService.GetEducationList();
                ViewBag.educationList = educationList;
                var candidateAdminId = Session["CandidateAdminId"];

                //ViewBag.country = CandidateService.
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;

                ViewBag.highestDegree = CandidateService.GetHighestDegreeList();
                Console.WriteLine(ViewBag.highestDegree);
                var candidateId = Session["CandidateId"];
                // var candidateAdminId = Session["CandidateAdminId"];
                var educationalDetailsEntity = CandidateService.GetEducationalDetailsById(Convert.ToInt32(candidateId), educationId);
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), educationId);
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                string educationCategoryName = "";
                string prefixFileName = "";
                Logger.Info("EducationalDetais  Controller : CreateEducation method to post Details");
                if (educationalDetailsEntity != null)
                {
                    educationCategoryName = educationList.Where(m => m.Education == educationalDetailsEntity.Course).Select(m => m.EducationCategory).FirstOrDefault();
                }
                switch (educationCategoryName)
                {
                    case "Tenth":
                        prefixFileName = "Tenth";
                        break;
                    case "Twelveth":
                        prefixFileName = "Twelth";
                        break;
                    case "BE":
                        prefixFileName = "BE";
                        break;
                    case "Higher":
                        prefixFileName = "Higher";
                        break;
                    case "Diploma":
                        prefixFileName = "Diploma";
                        break;
                    //case "Certificate":
                    //    prefixFileName = "Certificate";
                    //    break;
                    default:
                        prefixFileName = "OtherEducation";
                        break;

                }
                List<CandidateDocuments> tenth = doc.FindAll(x => x.FileType.StartsWith(prefixFileName));
                educationalDetailsEntity.TenthFileList = tenth;
                List<CandidateDocuments> certificate = doc.FindAll(x => x.FileType.StartsWith("Certificate"));
                educationalDetailsEntity.CertificateEducationFileList = certificate;
                if (educationId > 0)
                    ViewBag.ModalTitle = "Edit Education Details";
                else
                    ViewBag.ModalTitle = "Add Education Details";

                return View("~/Views/EducationDetails/_CreateEductionDetails.cshtml", educationalDetailsEntity);
            }
            catch (Exception ex)
            {
                Logger.Error("EducationalDetais  Controller : CreateEducation" + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult CreateEducation(EducationEntity model)
        {
            var candidateId = Session["CandidateId"];
            
            var candidateAdminId = Session["CandidateAdminId"];
            int CandidateEducationDetailsId = 0;
            if (model.IsNotNull())
            {
                if (model.CandidateEducationDetailsId > 0)
                {
                    CandidateEducationDetailsId = model.CandidateEducationDetailsId;
                    CandidateService.UpdateEducation(model, Convert.ToInt32(candidateId));
                }
                else
                {
                    CandidateEducationDetailsId = CandidateService.InsertEducation(model, Convert.ToInt32(candidateId));
                }
                var successMsg = AddEducationDocument(model, CandidateEducationDetailsId);
                var successMsgCert = AddEducationDocumentCertificate(model, CandidateEducationDetailsId);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
            }
            return RedirectToAction("Create", "EducationDetails");
        }

        [HttpGet]
        public ActionResult DeleteEducation(int educationId)
        {
            try
            {
                var candidateId = Session["CandidateId"];
                Logger.Info("EducationalDetais  Controller : DeleteEducation method to delete Details");
                if (candidateId.IsNotNull())
                {
                    CandidateService.DeleteEducation(Convert.ToInt32(candidateId), educationId);
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                }
                return Json("success", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.Error("EducationalDetais  Controller : DeleteEducation" + ex.Message);
                return null;
            }
        }

        [HttpGet]
        public ActionResult CreateTraining(int trainingId)
        {
            var candidateId = Session["CandidateId"];

            var trainingDetailsEntity = CandidateService.GetTrainingDetailsById(Convert.ToInt32(candidateId), trainingId);
            if (trainingId > 0)
                ViewBag.ModalTitle = "Edit Training Details";
            else
                ViewBag.ModalTitle = "Add Training Details";

            return View("~/Views/EducationDetails/_CreateTrainingDetails.cshtml", trainingDetailsEntity);
        }

        [HttpPost]
        public ActionResult CreateTraining(TrainingsEntity model)
        {
            var candidateId = Session["CandidateId"];
            if (model.IsNotNull())
            {
                if (model.CandidateTrainingId > 0)
                    CandidateService.UpdateTraining(model, Convert.ToInt32(candidateId));
                else
                    CandidateService.InsertTraining(model, Convert.ToInt32(candidateId));

                TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
            }
            return RedirectToAction("Create", "EducationDetails");
        }

        [HttpGet]
        public ActionResult DeleteTraining(int trainingId)
        {
            var candidateId = Session["CandidateId"];
            if (candidateId.IsNotNull())
            {
                CandidateService.DeleteTraining(Convert.ToInt32(candidateId), trainingId);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
            }
            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddEducationDocument(EducationEntity model,int MidwayDocumentDetailsId)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                var educationList = CandidateService.GetEducationList();
                string educationCategoryName = "";
                string prefixFileName = "";
                Logger.Info("EducationalDetais  Controller : AddEducationDocument method to post Details");
                if (model != null)
                {
                    educationCategoryName = educationList.Where(m => m.Education == model.Course).Select(m => m.EducationCategory).FirstOrDefault();
                }
                switch (educationCategoryName)
                {
                    case "Tenth":
                        prefixFileName = "Tenth";
                        break;
                    case "Twelveth":
                        prefixFileName = "Twelth";
                        break;
                    case "BE":
                        prefixFileName = "BE";
                        break;
                    case "Higher":
                        prefixFileName = "Higher";
                        break;
                    case "Diploma":
                        prefixFileName = "Diploma";
                        break;
                    //case "Certificate":
                    //    prefixFileName = "Certificate";
                    //    break;
                    default:
                        prefixFileName = "OtherEducation";
                        break;

                }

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
                        filePath = rootFolderPath + "/" + "Education";
                        if (model.Tenth != null)
                        {
                            foreach (HttpPostedFileBase file in model.Tenth)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, prefixFileName + "_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, prefixFileName, file.FileName);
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
                        return RedirectToAction("Create");
                    }
                    #endregion
                    if (dbList.Count > 0)
                    {
                        TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                    }
                    return RedirectToAction("Create");
                }
                return null;
            }
            catch (Exception ex)
            {
                Logger.Error("EducationalDetais  Controller : AddEducationDocument" + ex.Message);
                return null;
            }
        }
        public ActionResult AddEducationDocumentCertificate(EducationEntity model, int MidwayDocumentDetailsId)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty, rootFolderPath = string.Empty;

            var candidateId = Session["CandidateAdminId"];
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
            var educationList = CandidateService.GetEducationList();
            //string educationCategoryName = "";
            //string prefixFileName = "";
            //if (model != null)
            //{
            //    educationCategoryName = educationList.Where(m => m.Education == model.Course).Select(m => m.EducationCategory).FirstOrDefault();
            //}
            //switch (educationCategoryName)
            //{
            //    case "Tenth":
            //        prefixFileName = "Tenth";
            //        break;
            //    case "Twelveth":
            //        prefixFileName = "Twelth";
            //        break;
            //    case "BE":
            //        prefixFileName = "BE";
            //        break;
            //    case "Higher":
            //        prefixFileName = "Higher";
            //        break;
            //    case "Diploma":
            //        prefixFileName = "Diploma";
            //        break;
            //    case "Certificate":
            //        prefixFileName = "Certificate";
            //        break;
            //    default:
            //        prefixFileName = "OtherEducation";
            //        break;

            //}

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
                    filePath = rootFolderPath + "/" + "Education";
                    if (model.CertificateEducationFiles != null)
                    {
                        foreach (HttpPostedFileBase file in model.CertificateEducationFiles)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(filePath, file, "Certificate_" + file.FileName);
                                filedetail = UpdateFileDetail(filePath, "Certificate", file.FileName);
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
                    return RedirectToAction("Create");
                }
                #endregion
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                return RedirectToAction("Create");
            }
            return null;
        }
        public string[] UpdateFileDetail(string filePath, string fileType, string fileName)
        {
            string[] fileDetail = new string[3];

            fileDetail[0] = filePath;
            fileDetail[1] = fileType;
            fileDetail[2] = fileType + "_" + fileName;
            return fileDetail;
        }
        public ActionResult DeleteFile(string filename, string filepath)
        {
            try
            {
                var empEmidsId = Convert.ToString(Session["EmpEmidsId"]);
                int candidateAdminId = Convert.ToInt32(Session["CandidateAdminId"].ToString());
                Logger.Info("EducationalDetais  Controller : DeleteFile method to Delete Details");
                SharepointOps ops = new SharepointOps();
                _graphSharePointService.DeleteFile(filename, filepath);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                CandidateService.DeleteDocumentInfo(Convert.ToInt32(candidateAdminId), filepath, filename);
                return RedirectToAction("Create", "EducationDetails");
            }
            catch (Exception ex)
            {
                Logger.Error("EducationalDetais  Controller : DeleteFile" + ex.Message);
                return null;
            }
        }

    }
}
