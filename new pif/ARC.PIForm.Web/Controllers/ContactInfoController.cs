using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Helpers;
using Arc.SharepointService;
using log4net;

namespace ARC.PIForm.Web.Controllers
{
    public class ContactInfoController : Controller
    {
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private GraphSharePointService _graphSharePointService;
        public ContactInfoController()
        {
            _graphSharePointService = new GraphSharePointService();
        }

        public ContactInfoController(GraphSharePointService graphSharePointService)
        {
            _graphSharePointService = graphSharePointService;
        }
        public ActionResult Create()
        {
            
            ViewBag.stateList = CandidateService.GetStateList();

            var candidateId = Session["CandidateId"];
            var candidateAdminId = Session["CandidateAdminId"];
            Logger.Info("ContactInfo Controller : Create method to get data from India location");
            //ViewBag.country = CandidateService.
            var id = (int)Session["CandidateAdminId"];
            var data = CandidateService.GetCandidateLocation(id);
            ViewBag.Location = data.Location;
            Console.WriteLine(data);
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), 0);
            if (candidateId.IsNotNull() && data.Location.IsNotNull())
            {
                var contactViewData = CandidateService.GetCandidateContactInfoEntity(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA"));
                contactViewData.RAFileList = raList;

                List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB"));
                contactViewData.EBFileList = ebList;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                contactViewData.PermanentAddressFileList = PermanentAddress;
                
                return View(contactViewData);
            }
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View("~/Views/Home/Index.cshtml");
        }

        [HttpPost]
        public ActionResult Create(ContactInfoEntity model, string nagvigateUrl)
        {
            try
            {
                Logger.Info("ContactInfo Controller : Create method to post data from India location");
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var result = CandidateService.InsertContactDetails(model, Convert.ToInt32(candidateId));
                    CandidateService.UpdateCandidateAdminEmail(Convert.ToInt32(candidateAdminId), model);
                    AddPresentAddressDocument(model, 0);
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
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public ActionResult AddOtherAddress(int addressIndex)
        {
            ViewBag.AddressIndex = addressIndex;
            ViewBag.stateList = CandidateService.GetStateList();
            return View("~/Views/ContactInfo/_AddOtherAddress.cshtml");
        }

        public ActionResult AddPresentAddressDocument(ContactInfoEntity model, int MidwayDocumentDetailsId)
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
                if (model.RAFiles != null)
                {
                    foreach (HttpPostedFileBase file in model.RAFiles)
                    {
                        if (file != null)
                        {
                             _graphSharePointService.UploadDoc(filePath, file, "RA_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "RA", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }

                }
                if (model.EBFiles != null)
                {
                    foreach (HttpPostedFileBase file in model.EBFiles)
                    {
                        if (file != null)
                        {
                             _graphSharePointService.UploadDoc(filePath, file, "EB_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "EB", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                }
                if (model.PermanentAddressFiles != null)
                {
                    foreach (HttpPostedFileBase file in model.PermanentAddressFiles)
                    {
                        if (file != null)
                        {
                             _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName);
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
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id); 
                _graphSharePointService.DeleteFile(filename, filepath);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                CandidateService.DeleteDocumentInfo(Convert.ToInt32(candidateAdminId), filepath, filename);
                if (data.Location == "Armenia" || data.Location == "Mexico")
                {
                    Logger.Info("ContactInfo Controller : Delete File on Armenia or Mexico");
                    return RedirectToAction("Create1", "ContactInfo");
                }
                else if (data.Location == "USA")
                {
                    Logger.Info("ContactInfo Controller : Delete File on USA Location");
                    return RedirectToAction("Create2", "ContactInfo");
                }
                else if (data.Location == "India")
                {
                    Logger.Info("ContactInfo Controller : Delete File on India Location");
                    return RedirectToAction("Create", "ContactInfo");
                }
                else
                {
                    Logger.Info("ContactInfo Controller : Delete File on Canada");
                    return RedirectToAction("Create3", "ContactInfo");
                }
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }


        public ActionResult Create1()
        {

            ViewBag.stateList = CandidateService.GetStateList();

            var candidateId = Session["CandidateId"];
            var candidateAdminId = Session["CandidateAdminId"];

            //ViewBag.country = CandidateService.
            var id = (int)Session["CandidateAdminId"];
            var data = CandidateService.GetCandidateLocation(id);
            ViewBag.Location = data.Location;          
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), 0);
            if (candidateId.IsNotNull() && data.Location.IsNotNull())
            {
                var contactViewData = CandidateService.GetCandidateContactInfoEntity(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA"));
                contactViewData.RAFileList = raList;

                List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB"));
                contactViewData.EBFileList = ebList;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                contactViewData.PermanentAddressFileList = PermanentAddress;

                return View(contactViewData);
            }
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View("~/Views/Home/Index.cshtml");
        }

        [HttpPost]
        public ActionResult Create1(ContactInfoEntity model, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                Logger.Info("ContactInfo Controller : Create1 method to post data from Armenia or Mexico location");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var result = CandidateService.InsertContactDetails(model, Convert.ToInt32(candidateId));
                    AddPresentAddressDocument(model, 0);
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
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public ActionResult Create2()
        {

            ViewBag.stateList = CandidateService.GetStateList();

            var candidateId = Session["CandidateId"];
            var candidateAdminId = Session["CandidateAdminId"];

            //ViewBag.country = CandidateService.
            var id = (int)Session["CandidateAdminId"];
            var data = CandidateService.GetCandidateLocation(id);
            ViewBag.Location = data.Location;
            Console.WriteLine(data);
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), 0);
            if (candidateId.IsNotNull() && data.Location.IsNotNull())
            {
                var contactViewData = CandidateService.GetCandidateContactInfoEntity(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA"));
                contactViewData.RAFileList = raList;

                List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB"));
                contactViewData.EBFileList = ebList;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                contactViewData.PermanentAddressFileList = PermanentAddress;

                return View(contactViewData);
            }
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View("~/Views/Home/Index.cshtml");
        }

        [HttpPost]
        public ActionResult Create2(ContactInfoEntity model, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                Logger.Info("ContactInfo Controller : Create2 method to post data from USA location");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var result = CandidateService.InsertContactDetails(model, Convert.ToInt32(candidateId));
                    AddPresentAddressDocument(model, 0);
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
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public ActionResult Create3()
        {

            ViewBag.stateList = CandidateService.GetStateList();

            var candidateId = Session["CandidateId"];
            var candidateAdminId = Session["CandidateAdminId"];

            //ViewBag.country = CandidateService.
            var id = (int)Session["CandidateAdminId"];
            var data = CandidateService.GetCandidateLocation(id);
            ViewBag.Location = data.Location;
            Console.WriteLine(data);
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId), 0);
            if (candidateId.IsNotNull() && data.Location.IsNotNull())
            {
                var contactViewData = CandidateService.GetCandidateContactInfoEntity(Convert.ToInt32(candidateId), Convert.ToInt32(candidateAdminId));
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA"));
                contactViewData.RAFileList = raList;

                List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB"));
                contactViewData.EBFileList = ebList;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                contactViewData.PermanentAddressFileList = PermanentAddress;

                return View(contactViewData);
            }
            ViewBag.Message = Enums.LinkValidationMessage.SessionExpired.GetDescription();
            return View("~/Views/Home/Index.cshtml");
        }

        [HttpPost]
        public ActionResult Create3(ContactInfoEntity model, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                var candidateId = Session["CandidateId"];
                Logger.Info("ContactInfo Controller : Create method to post data from Canada location");
                if (candidateAdminId.IsNotNull() && candidateId.IsNotNull())
                {
                    var result = CandidateService.InsertContactDetails(model, Convert.ToInt32(candidateId));
                    AddPresentAddressDocument(model, 0);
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
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }
    }
}
