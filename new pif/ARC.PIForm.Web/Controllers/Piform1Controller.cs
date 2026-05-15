using Arc.SharepointService;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Model.Helpers;
using ARC.PIForm.Service.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    public class Piform1Controller : Controller
    {
        //
        // GET: /Piform_USA/
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private GraphSharePointService _graphSharePointService;
        public Piform1Controller()
        {
            _graphSharePointService = new GraphSharePointService();
        }

        public Piform1Controller(GraphSharePointService graphSharePointService)
        {
            _graphSharePointService = graphSharePointService;
        }
        //
        public ActionResult Index()
        {
            ViewData["SubmitMessage"] = "The details are submitted successfully for further process. Thank you!";
            return View();
        }

        // GET: Piform/Details/5
        public ActionResult Details()
        {

            try
            {
                ViewBag.stateList = CandidateService.GetStateList();
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateId = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                Logger.Info("Piform1  Controller : Details method get validation on review page");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var candidateViewData = CandidateService.GetCandidateDetails(Convert.ToInt32(candidateId));
                    if (candidateViewData.IsNotNull())
                    {
                        candidateViewData.PIFCanidateValidations = CandidateService.GetCandidatePIFTabValidations(Convert.ToInt32(candidateAdminId));
                        candidateViewData.Documents = GetCandidateDocumentDetails(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                        candidateViewData.AccountMenu = CandidateService.GetMenuItems(Convert.ToInt32(candidateAdminId));
                    }
                    return View(candidateViewData);
                }
                ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                return View("~/Views/Home/Index.cshtml");
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller  Controller : Details method" + ex.Message);
                return null;
            }
        }
        //private static string CandidateValidation(CandidateAdmin candidateAdmin)
        //{
        //    if (candidateAdmin.IsNotNull())
        //    {
        //        if (candidateAdmin.IsLocked)
        //            return Enums.LinkValidationMessage.Locked.GetDescription();

        //        if (candidateAdmin.IsDeleted)
        //            return Enums.LinkValidationMessage.Deleted.GetDescription();

        //        if (DateTime.Now.Date > candidateAdmin.ExpiryDate.Date)
        //            return Enums.LinkValidationMessage.Expired.GetDescription();

        //        if (candidateAdmin.IsBGV && (candidateAdmin.BGVStatus == Enums.Statuses.InProgress.ToString() || candidateAdmin.BGVStatus == Enums.Statuses.Rejected.ToString()))
        //            return string.Empty;

        //        if (candidateAdmin.BGVStatus == Enums.Statuses.Submitted.ToString()
        //            || candidateAdmin.BGVStatus == Enums.Statuses.Approved.ToString()
        //            || candidateAdmin.BGVStatus == Enums.Statuses.EmployeeCreated.ToString())
        //            return Enums.LinkValidationMessage.Submitted.GetDescription();


        //        if (candidateAdmin.Status == Enums.Statuses.Submitted.ToString()
        //            || candidateAdmin.Status == Enums.Statuses.Approved.ToString()
        //            || candidateAdmin.Status == Enums.Statuses.EmployeeCreated.ToString())
        //            return Enums.LinkValidationMessage.Submitted.GetDescription();

        //        return string.Empty;
        //    }
        //    return Enums.LinkValidationMessage.Invalid.GetDescription();
        //}

        // GET: Piform/Create
        public ActionResult Create()
        {
            //var query = Request.QueryString.Count > 0 ? Request.QueryString.GetValues(0) : null;
            //var candidateAdmin = query.IsNotNull() ? CandidateService.IsUniqeIdentifierValid(query.FirstOrDefault()) : null;
            //var validationErrors = CandidateValidation(candidateAdmin);

            //if (string.IsNullOrEmpty(validationErrors))
            //    Session["CandidateAdminId"] = candidateAdmin != null ? candidateAdmin.CandidateAdminId : 0;
            //    Session["CandidateRejectedComments"] = candidateAdmin.CommentType == "Rejected" ? candidateAdmin.Comments : "";
            try
            {
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);

                ViewBag.nationalIdentifierList = CandidateService.GetNationalIdentifierList(data.Location);
                ViewBag.ethinicityList = CandidateService.GetEthinicityList();
                ViewBag.educationList = CandidateService.GetEducationList();
                Logger.Info("Piform1  Controller : Create method get Details");
                var candidateAdminId = Session["CandidateAdminId"];
                List<string> CountryList = new List<string>();
                CultureInfo[] CInfoList = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
                foreach (CultureInfo CInfo in CInfoList)
                {
                    RegionInfo R = new RegionInfo(CInfo.LCID);
                    if (!(CountryList.Contains(R.EnglishName)))
                    {
                        CountryList.Add(R.EnglishName);
                    }
                }
                string[] singleCountry = { "Schengen" };
                CountryList.AddRange(singleCountry);

                CountryList.Sort();

                ViewBag.CountryList = CountryList.Select(x =>
                                      new SelectListItem()
                                      {
                                          Value = x.ToString(),
                                          Text = x.ToString()
                                      });
                //var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), 0);
                if (candidateAdminId.IsNotNull())
                {
                    int candidateId;
                    var personalInformationEntity = CandidateService.GetCandidateViewData(Convert.ToInt32(candidateAdminId), out candidateId);
                    Session["CandidateId"] = candidateId;
                    //var contactViewData = CandidateService.GetCandidateContactInfoEntity(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                    SharepointOps Ops = new SharepointOps();

                    List<CandidateDocuments> photoIdList = doc.FindAll(x => x.FileType.StartsWith("IdPhoto"));
                    personalInformationEntity.PhotoIdFileList = photoIdList;
                    return View(personalInformationEntity);
                }
                ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                return View("~/Views/Home/Index.cshtml");
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller: Create method" + ex.Message);
                return null;
            }
        }

        // POST: Piform/Create
        [HttpPost]
        public ActionResult Create(PersonalInformationEntity personalInformation, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                Logger.Info("Piform1  Controller : Create method to post Details");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var result = CandidateService.InsertCandidate(personalInformation, Convert.ToInt32(candidateAdminId), Convert.ToInt32(candidateId));
                    AddPhotoIdDocument(personalInformation, 0);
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
                ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
                return View("~/Views/Home/Index.cshtml");
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller : Create method to post data" + ex.Message);
                return null;
            }
        }

        // POST: Piform/Submit
        public ActionResult Submit(FormCollection formCollection)
        {
            try
            {
                var submittedLocation = formCollection["txtSubmittedLocation"];
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                var result = CandidateService.UpdateCandidateAdminStatus(Convert.ToInt32(candidateAdminId),
                    submittedLocation);
                Logger.Info("Piform1  Controller : Submit method to post all pif data");
                if (result)
                {
                    var candidateDetails = CandidateService.GetCandidateDetailsFromAdminId(Convert.ToInt32(candidateAdminId));
                    CandidateService.CandidatePIFStatusUpdateAlert(candidateDetails.FirstName + " " + candidateDetails.LastName);
                    try
                    {
                        CandidateService.InsertCandidateSubmittedHistory(new CandidateSubmittedHistory()
                        {
                            CandidateAdminId = Convert.ToInt32(candidateAdminId),
                            SubmittedDate = DateTime.Now
                        });
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Message = "The details are submitted successfully for further process. Thank you!";
                        Session["CandidateId"] = null;
                        Session["CandidateAdminId"] = null;
                        return View("~/Views/Home/Index.cshtml");
                    }
                    finally
                    {

                    }

                    ViewBag.Message = "The details are submitted successfully for further process. Thank you!";
                    Session["CandidateId"] = null;
                    Session["CandidateAdminId"] = null;
                    return View("~/Views/Home/Index.cshtml");
                }
                return Details();
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller : Submit method" + ex.Message);
                return null;
            }
        }

        public CandidateDocumentsEntity GetCandidateDocumentDetails(int cId, int cAdminId)
        {
            try
            {
                int candidateId = cId;
                int candidateAdminId = cAdminId;
                int candidate_Id;

                //var candidateDetails = CandidateService.GetCandidateDetails(Convert.ToInt32(candidateId));
                //var candidateAdminDetails = CandidateService.GetCandidateAdminByCandidateAdmin(Convert.ToInt32(candidateAdminId));
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                Logger.Info("Piform1  Controller : GetCandidateDocumentDetails method to get Documents");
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

                List<CandidateDocuments> Visa = doc.FindAll(x => x.FileType.StartsWith("Visa"));
                documentDetails.VisaList = Visa;

                List<CandidateDocuments> I_94 = doc.FindAll(x => x.FileType.StartsWith("I_94"));
                documentDetails.I_94List = I_94;

                List<CandidateDocuments> I_797 = doc.FindAll(x => x.FileType.StartsWith("I_797"));
                documentDetails.I_797List = I_797;

                List<CandidateDocuments> SsnCard = doc.FindAll(x => x.FileType.StartsWith("SsnCard"));
                documentDetails.SsnCardList = SsnCard;

                List<CandidateDocuments> SignedOfferletter = doc.FindAll(x => x.FileType.StartsWith("SignedOfferletter"));
                documentDetails.SignedOfferletterList = SignedOfferletter;

                List<CandidateDocuments> I_9Supportingdocument = doc.FindAll(x => x.FileType.StartsWith("I_9Supportingdocument"));
                documentDetails.I_9SupportingdocumentList = I_9Supportingdocument;

                List<CandidateDocuments> W_4 = doc.FindAll(x => x.FileType.StartsWith("W_4"));
                documentDetails.W_4List = W_4;

                List<CandidateDocuments> Statetaxform = doc.FindAll(x => x.FileType.StartsWith("Statetaxform"));
                documentDetails.StatetaxformList = Statetaxform;

                List<CandidateDocuments> DirectDepositform = doc.FindAll(x => x.FileType.StartsWith("DirectDepositform"));
                documentDetails.DirectDepositformList = DirectDepositform;

                List<CandidateDocuments> Voidedcheque = doc.FindAll(x => x.FileType.StartsWith("Voidedcheque"));
                documentDetails.VoidedchequeList = Voidedcheque;

                //contact

                List<CandidateDocuments> RA = doc.FindAll(x => x.FileType.StartsWith("RA")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.RAFileList = RA;

                List<CandidateDocuments> EB = doc.FindAll(x => x.FileType.StartsWith("EB")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.EBFileList = EB;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                documentDetails.PermanentAddressFileList = PermanentAddress;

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

                List<CandidateDocuments> certificate = doc.FindAll(x => x.FileType.StartsWith("Certificate")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.CertificateEducationFileList = certificate;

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

                List<CandidateDocuments> Document = doc.FindAll(x => x.FileType.StartsWith("Document"));
                documentDetails.DocumentsFileList = Document;

                List<CandidateDocuments> WriteUpLetter = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.WriteUpFileList = WriteUpLetter;

                List<CandidateDocuments> LOA = doc.FindAll(x => x.FileType.StartsWith("LOA")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.LOAFileList = LOA;

                List<CandidateDocuments> PhotoId = doc.FindAll(x => x.FileType.StartsWith("IdPhoto")); // Ops.ListFilesbyName(filePath,"Passport");// UploadDoc(filePath, stream, file.FileName); 
                documentDetails.PhotoIdFilesList = PhotoId;

                //personalInformationEntity.fileList = list;
                return documentDetails;
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller: GetCandidateDocumentDetails method" + ex.Message);
                return null;
            }
        }

        public ActionResult DownloadFile(string filename, string filepath)
        {
            try
            {
                var empEmidsId = Convert.ToString(Session["EmpEmidsId"]);
                int candidateId = Convert.ToInt32(Session["candidateId"]);

                var imageFileTypes = new string[] { "jpg", "jpeg", "png" };

                Logger.Info("DocumentDetails Controller : DownloadFile method to download files");

                var stream = _graphSharePointService.DownloadDoc(filepath, filename);

                if (stream == null)
                {
                    return HttpNotFound("File not found");
                }

                int fileextindex = filename.LastIndexOf('.');
                string ext = filename.Substring(fileextindex + 1).ToLower();

                string doctype;

                if (imageFileTypes.Contains(ext))
                    doctype = "image/" + ext;
                else if (ext == "doc")
                    doctype = "application/msword";
                else if (ext == "docx")
                    doctype = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                else
                    doctype = "application/octet-stream";

                return File(stream, doctype, filename);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }
        public JsonResult GetCountryList()
        {
            List<string> CountryList = new List<string>();
            CultureInfo[] CInfoList = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
            foreach (CultureInfo CInfo in CInfoList)
            {
                RegionInfo R = new RegionInfo(CInfo.LCID);
                if (!(CountryList.Contains(R.EnglishName)))
                {
                    CountryList.Add(R.EnglishName);
                }
            }
            string[] singleCountry = { "Schengen" };
            CountryList.AddRange(singleCountry);

            CountryList.Sort();

            return Json(CountryList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AddPhotoIdDocument(PersonalInformationEntity model, int MidwayDocumentDetailsId)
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
                filePath = rootFolderPath + "/" + "Personal";
                if (model.PhotoIdFiles != null)
                {
                    foreach (HttpPostedFileBase file in model.PhotoIdFiles)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "IdPhoto_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "IdPhoto", file.FileName);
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
                if (dbList.Count > 0)
                {
                    TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                }
                return RedirectToAction("Create");
            }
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
                Logger.Info("Piform1  Controller : DeleteFile method Delete document");
                _graphSharePointService.DeleteFile(filename, filepath);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                CandidateService.DeleteDocumentInfo(Convert.ToInt32(candidateAdminId), filepath, filename);
                return RedirectToAction("Create", "Piform1");
            }
            catch (Exception ex)
            {
                Logger.Error("Piform1  Controller : DeleteFile method" + ex.Message);
                return null;
            }

        }
    }

}



