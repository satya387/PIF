using Arc.SharepointService;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using ARC.PIForm.Model.Helpers;
using System.Linq;
using ARC.PIForm.Web.ActionFilters;
using log4net;

namespace ARC.PIForm.Web.Controllers
{

    public class DocumentDetailsController : Controller
    {
        private CandidateService _candidateService;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateService CandidateService
        {
            get { return _candidateService ?? new CandidateService(); }
            set { _candidateService = value; }
        }
        private GraphSharePointService _graphSharePointService;
        public DocumentDetailsController()
        {
            _graphSharePointService = new GraphSharePointService();
        }

        public DocumentDetailsController(GraphSharePointService graphSharePointService)
        {
            _graphSharePointService = graphSharePointService;
        }
        //
        // GET: /DocumentDetails/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /DocumentDetails/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        

        //
        // GET: /DocumentDetails/Create        
        public ActionResult Create()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateIdForWUF = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                documentDetails.CandidateWriteUpDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
                documentDetails.PreviousEmploymentDetails = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId));
                documentDetails.EducationalDetailsEntity = CandidateService.GetEducationalDetailsEntity(Convert.ToInt32(candidateId));
                var isBGV = CandidateService.IsBGV(Convert.ToInt32(candidateAdminId));
                documentDetails.IsBGV = isBGV;
                documentDetails.pifSectionsApproveRejectState = CandidateService.GetPifSectionsApproveRejectState(Convert.ToInt32(candidateAdminId), isBGV);
                Logger.Info("DocumentDetails Controller : Create method to Get Documnets");
                if (documentDetails.CandidateWriteUpDetails == null)
                {
                    CandidateWriteupEntity CandidateWriteUpDetails = new CandidateWriteupEntity();
                    documentDetails.CandidateWriteUpDetails = CandidateWriteUpDetails;
                }
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty;
                if (documentDetails != null)
                {
                    filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
                }
                SharepointOps Ops = new SharepointOps();
                List<CandidateDocuments> passportlist = doc.FindAll(x => x.FileType.StartsWith("Passport"));
                documentDetails.PassportFileList = passportlist;

                List<CandidateDocuments> adharlist = doc.FindAll(x => x.FileType.StartsWith("Adhar"));
                documentDetails.AdharFilesList = adharlist;

                List<CandidateDocuments> panList = doc.FindAll(x => x.FileType.StartsWith("Pan"));
                documentDetails.PanFilesList = panList;

                List<CandidateDocuments> cvList = doc.FindAll(x => x.FileType.StartsWith("CV"));
                documentDetails.CVFileList = cvList;

                List<CandidateDocuments> NIFList = doc.FindAll(x => x.FileType.StartsWith("NIF"));
                documentDetails.NationalIndentifiesList = NIFList;

                List<CandidateDocuments> photolist = doc.FindAll(x => x.FileType.StartsWith("Photo"));
                documentDetails.PhotoList = photolist;

                List<CandidateDocuments> raList = doc.FindAll(x => x.FileType.StartsWith("RA"));
                documentDetails.RAFileList = raList;

                List<CandidateDocuments> ebList = doc.FindAll(x => x.FileType.StartsWith("EB"));
                documentDetails.EBFileList = ebList;

                //contact

                List<CandidateDocuments> RA = doc.FindAll(x => x.FileType.StartsWith("RA"));
                documentDetails.RAFileList = RA;

                List<CandidateDocuments> EB = doc.FindAll(x => x.FileType.StartsWith("EB"));
                documentDetails.EBFileList = EB;

                List<CandidateDocuments> PermanentAddress = doc.FindAll(x => x.FileType.StartsWith("PermanentAddress"));
                documentDetails.PermanentAddressFileList = PermanentAddress;
                //Education

                List<CandidateDocuments> tenth = doc.FindAll(x => x.FileType.StartsWith("Tenth"));
                documentDetails.TenthFileList = tenth;

                List<CandidateDocuments> Twelth = doc.FindAll(x => x.FileType.StartsWith("Twelth"));
                documentDetails.TwelthFileList = Twelth;

                List<CandidateDocuments> BEList = doc.FindAll(x => x.FileType.StartsWith("BE"));
                documentDetails.BEFileList = BEList;

                List<CandidateDocuments> diploma = doc.FindAll(x => x.FileType.StartsWith("Diploma"));
                documentDetails.DiplomaFileList = diploma;

                List<CandidateDocuments> highers = doc.FindAll(x => x.FileType.StartsWith("Higher"));
                documentDetails.HigherFileList = highers;

                List<CandidateDocuments> OtherEducation = doc.FindAll(x => x.FileType.StartsWith("OtherEducation"));
                documentDetails.OtherEducationFileList = OtherEducation;

                //empoyment
                List<CandidateDocuments> ApointmentLetter = doc.FindAll(x => x.FileType.StartsWith("ApointmentLetter"));
                documentDetails.ApointmentLetterFileList = ApointmentLetter;

                List<CandidateDocuments> OfferLetter = doc.FindAll(x => x.FileType.StartsWith("OfferLetter"));
                documentDetails.OfferLetterFileList = OfferLetter;

                List<CandidateDocuments> RelievingLetter = doc.FindAll(x => x.FileType.StartsWith("RelievingLetter"));
                documentDetails.RelievingLetterFileList = RelievingLetter;

                List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter"));
                documentDetails.ResignationAcceptanceFileList = ResignationLetter;

                List<CandidateDocuments> ServiceLetter = doc.FindAll(x => x.FileType.StartsWith("ServiceLetter"));
                documentDetails.ServiceLetterFileList = ServiceLetter;

                List<CandidateDocuments> SalarySlip = doc.FindAll(x => x.FileType.StartsWith("SalarySlip"));
                documentDetails.SalarySlipFileList = SalarySlip;

                List<CandidateDocuments> ContractLetter = doc.FindAll(x => x.FileType.StartsWith("ContractLetter"));
                documentDetails.ContractFileList = ContractLetter;

                List<CandidateDocuments> DeputationLetter = doc.FindAll(x => x.FileType.StartsWith("DeputationLetter"));
                documentDetails.DeputationFileList = DeputationLetter;

                List<CandidateDocuments> Document = doc.FindAll(x => x.FileType.StartsWith("Document"));
                documentDetails.DocumentsFileList = Document;


                List<CandidateDocuments> WriteUpLetter = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter"));
                documentDetails.WriteUpFileList = WriteUpLetter;

                List<CandidateDocuments> LOA = doc.FindAll(x => x.FileType.StartsWith("LOA"));
                documentDetails.LOAFileList = LOA;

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

                List<CandidateDocuments> EmployeeAgreement = doc.FindAll(x => x.FileType.StartsWith("EmployeeAgreement"));
                documentDetails.EmployeeAgreementFilesList = EmployeeAgreement;

                List<CandidateDocuments> SSSID_E1Form = doc.FindAll(x => x.FileType.StartsWith("SSSID/E1Form/SSS"));
                documentDetails.SSSID_E1FormFilesList = SSSID_E1Form;

                List<CandidateDocuments> TINID_BIR = doc.FindAll(x => x.FileType.StartsWith("TINID/BIR"));
                documentDetails.TINID_BIRFilesList = TINID_BIR;

                List<CandidateDocuments> Independentcontractor = doc.FindAll(x => x.FileType.StartsWith("Independentcontractor"));
                documentDetails.IndependentContractorFilesList = Independentcontractor;

                List<CandidateDocuments> PhilhealthID = doc.FindAll(x => x.FileType.StartsWith("PhilhealthID"));
                documentDetails.PhilhealthIDFilesList = PhilhealthID;

                List<CandidateDocuments> Pag_IBIGID = doc.FindAll(x => x.FileType.StartsWith("Pag-IBIGID/RegistrationForm"));
                documentDetails.Pag_IBIGIDFilesList = Pag_IBIGID;

                List<CandidateDocuments> PSA_Birth_Certificate = doc.FindAll(x => x.FileType.StartsWith("PSA-BirthCertificate"));
                documentDetails.PSA_Birth_CertificateFilesList = PSA_Birth_Certificate;

                List<CandidateDocuments> PSA_Marriage_Certificate = doc.FindAll(x => x.FileType.StartsWith("PSA-MarriageCertificate"));
                documentDetails.PSA_Marriage_CertificateFilesList = PSA_Marriage_Certificate;

                List<CandidateDocuments> PSA_Birth_Certificate_Dependents = doc.FindAll(x => x.FileType.StartsWith("PSA-BirthCertificateDependent/s"));
                documentDetails.PSA_Birth_Certificate_DependentsFilesList = PSA_Birth_Certificate_Dependents;

                List<CandidateDocuments> NBI_Clearance = doc.FindAll(x => x.FileType.StartsWith("NBI_Clearance"));
                documentDetails.NBI_ClearanceFilesList = NBI_Clearance;

                List<CandidateDocuments> Cedula = doc.FindAll(x => x.FileType.StartsWith("Cedula"));
                documentDetails.CedulaFilesList = Cedula;

                List<CandidateDocuments> BIR_1905_Form = doc.FindAll(x => x.FileType.StartsWith("BIR_1905_Form"));
                documentDetails.BIR_1905_FormFilesList = BIR_1905_Form;

                List<CandidateDocuments> RDO = doc.FindAll(x => x.FileType.StartsWith("RDO"));
                documentDetails.RDOFilesList = RDO;

                List<CandidateDocuments> Internet_Plan_Document = doc.FindAll(x => x.FileType.StartsWith("Internet_Plan_Document"));
                documentDetails.Internet_Plan_DocumentFilesList = Internet_Plan_Document;

                List<CandidateDocuments> AccomplishedBackgroundCheck = doc.FindAll(x => x.FileType.StartsWith("AccomplishedBackgroundCheck"));
                documentDetails.AccomplishedBackgroundCheckFilesList = AccomplishedBackgroundCheck;

                List<CandidateDocuments> Updated_CV = doc.FindAll(x => x.FileType.StartsWith("Updated_CV"));
                documentDetails.Updated_CVFilesList = Updated_CV;

                List<CandidateDocuments> TOR = doc.FindAll(x => x.FileType.StartsWith("TOR"));
                documentDetails.TORFilesList = TOR;

                List<CandidateDocuments> Graduation_Diploma = doc.FindAll(x => x.FileType.StartsWith("Graduation/Diploma"));
                documentDetails.Graduation_DiplomaFilesList = Graduation_Diploma;

                List<CandidateDocuments> BIR_2316 = doc.FindAll(x => x.FileType.StartsWith("BIR_2316"));
                documentDetails.BIR_2316FilesList = BIR_2316;

                List<CandidateDocuments> Certificate_Employment = doc.FindAll(x => x.FileType.StartsWith("EmploymentCertificate"));
                documentDetails.Certificate_EmploymentFilesList = Certificate_Employment;


                //personalInformationEntity.fileList = list;
                return View(documentDetails);
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                CandidateService.UpdateCandidateDocumentDetails(Convert.ToInt32(candidateId), modelv);
                Logger.Info("DocumentDetails Controller : Create method to post Files data ");
                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];


                    if (modelv.Photo != null)
                    {
                        foreach (HttpPostedFileBase file in modelv.Photo)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(rootFolderPath, file, "Photo_" + file.FileName);
                                filedetail = UpdateFileDetail(rootFolderPath, "Photo", file.FileName, 0);
                                dbList.Add(filedetail);
                            }
                        }
                    }

                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";
                        //foreach (HttpPostedFileBase file in modelv.PassportFiles)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.AdharFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.AdharFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Adhar_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Adhar", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PanFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PanFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Pan_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Pan", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.NationalIndentifieFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.NationalIndentifieFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NIF_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NIF", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.CVFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.CVFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "CV_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "CV", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.RAFileList != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.RAFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "RA_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "RA", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.EBFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.EBFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EB_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EB", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.WriteUpLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.WriteUpLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "WriteUpLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "WriteUpLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.LOA != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.LOA)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "LOA_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "LOA", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_94 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_94)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "I_94_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_94", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_797 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_797)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "I_797_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_797", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SsnCard != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SsnCard)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SsnCard_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SsnCard", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_9Supportingdocument != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_9Supportingdocument)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, " I_9Supportingdocument_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_9Supportingdocument", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.W_4 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.W_4)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "W_4_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "W_4", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Statetaxform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Statetaxform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Statetaxform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Statetaxform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DirectDepositform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DirectDepositform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DirectDepositform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DirectDepositform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Voidedcheque != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Voidedcheque)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Voidedcheque_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Voidedcheque", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.EmployeeAgreementFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.EmployeeAgreementFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EmployeeAgreement_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EmployeeAgreement", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SSSID_E1Form != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SSSID_E1Form)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SSSID/E1Form/SSS_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SSSID/E1Form/SSS", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.IndependentContractor != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.IndependentContractor)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Independentcontractor_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Independentcontractor", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.TINID_BIR != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.TINID_BIR)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "TINID/BIR_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "TINID/BIR", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PhilhealthID != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PhilhealthID)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PhilhealthID_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PhilhealthID", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Pag_IBIGID != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Pag_IBIGID)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Pag-IBIGID/RegistrationForm" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Pag-IBIGID/RegistrationForm", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Birth_Certificate != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Birth_Certificate)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-BirthCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-BirthCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Marriage_Certificate != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Marriage_Certificate)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-MarriageCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-MarriageCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Birth_Certificate_Dependents != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Birth_Certificate_Dependents)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-BirthCertificateDependent/s" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-BirthCertificateDependent/s", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.NBI_Clearance != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.NBI_Clearance)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NBI_Clearance" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NBI_Clearance", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Cedula != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Cedula)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Cedula" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Cedula", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.BIR_1905_Form != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BIR_1905_Form)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BIR_1905_Form" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BIR_1905_Form", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.RDO != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.RDO)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "RDO" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "RDO", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Internet_Plan_Document != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Internet_Plan_Document)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Internet_Plan_Document" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Internet_Plan_Document", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.AccomplishedBackgroundCheck != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.AccomplishedBackgroundCheck)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "AccomplishedBackgroundCheck" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "AccomplishedBackgroundCheck", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Updated_CV != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Updated_CV)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Updated_CV" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Updated_CV", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.TOR != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.TOR)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "TOR" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "TOR", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Graduation_Diploma != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Graduation_Diploma)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Graduation/Diploma" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Graduation/Diploma", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.BIR_2316 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BIR_2316)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BIR_2316" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BIR_2316", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Certificate_Employment != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Certificate_Employment)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EmploymentCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EmploymentCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion

                    #region Education Documents
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        filePath = rootFolderPath + "/" + "Education";
                        if (modelv.Tenth != null)
                        {
                            foreach (var file in modelv.Tenth)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Tenth_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Tenth", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Twelth != null)
                        {
                            foreach (var file in modelv.Twelth)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Twelth_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Twelth", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.BE != null)
                        {
                            foreach (var file in modelv.BE)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "BE_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "BE", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Diploma != null)
                        {
                            foreach (var file in modelv.Diploma)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Diploma_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Diploma", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Higher != null)
                        {
                            foreach (var file in modelv.Higher)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Higher_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Higher", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }

                        //foreach (HttpPostedFileBase file in modelv.OtherEducation)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "OtherEducation_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "OtherEducation", file.FileName, 0);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        filePath = rootFolderPath + "/" + "Employment";
                        //foreach (HttpPostedFileBase file in modelv.ApointmentLetter)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "ApointmentLetter_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "ApointmentLetter", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        //foreach (HttpPostedFileBase file in modelv.OfferLetter)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "OfferLetter_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "OfferLetter", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        //foreach (HttpPostedFileBase file in modelv.RelievingLetter)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "RelievingLetter_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "RelievingLetter", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        //foreach (HttpPostedFileBase file in modelv.ResignationAcceptanceLetter)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                        //foreach (HttpPostedFileBase file in modelv.ServiceLetter)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "ServiceLetter_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "ServiceLetter", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}

                        //foreach (HttpPostedFileBase file in modelv.SalarySlip)
                        //{
                        //    if (file != null)
                        //    {
                        //        _graphSharePointService.UploadDoc(filePath, file, "SalarySlip_" + file.FileName);
                        //        filedetail = UpdateFileDetail(filePath, "SalarySlip", file.FileName);
                        //        dbList.Add(filedetail);
                        //    }
                        //}
                    }
                    #endregion

                    if (documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Employment";
                        if (modelv.ContractLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.ContractLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "ContractLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "ContractLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.DeputationLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DeputationLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DeputationLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DeputationLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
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

        public ActionResult DeleteFile(string filename, string filepath)
        {
            try
            {

                var empEmidsId = Convert.ToString(Session["EmpEmidsId"]);
                int candidateAdminId = Convert.ToInt32(Session["CandidateAdminId"].ToString());
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                Logger.Info("DocumentDetails Controller : DeleteFile");              
                _graphSharePointService.DeleteFile(filename, filepath);
                TempData["ResponseMessage"] = Enums.ResponseMessages.Delete.GetDescription();
                 CandidateService.DeleteDocumentInfo(Convert.ToInt32(candidateAdminId), filepath, filename);
                if (data.Location == "India" || data.Location == "USA")
                {
                    if (filename.Contains("ResignationLetter"))
                    {
                        return RedirectToAction("Create", "PreviousEmployment");
                    }
                    else
                    {
                        return RedirectToAction("Create", "DocumentDetails");
                    }
                }
                else if (data.Location == "Canada")
                {
                    return RedirectToAction("Create1", "DocumentDetails");
                }
                else if (data.Location == "Armenia")
                {
                    return RedirectToAction("Create2", "DocumentDetails");
                }
                else if (data.Location == "Romania")
                {
                    return RedirectToAction("Create3", "DocumentDetails");
                }
                else if (data.Location == "Mexico")
                {
                    return RedirectToAction("Create4", "DocumentDetails");
                }
                else if (data.Location == "Philippines")
                {
                    return RedirectToAction("Create5", "DocumentDetails");
                }
                return View();
            }
            catch(Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public string[] UpdateFileDetail(string filePath, string fileType, string fileName, int? Id)
        {
            string[] fileDetail = new string[4];

            fileDetail[0] = filePath;
            fileDetail[1] = fileType;
            fileDetail[2] = fileType + "_" + fileName;
            fileDetail[3] = Id.ToString();
            return fileDetail;
        }
        public string[] UpdateFileDetail(string filePath, string fileType, string fileName)
        {
            string[] fileDetail = new string[3];

            fileDetail[0] = filePath;
            fileDetail[1] = fileType;
            fileDetail[2] = fileType + "_" + fileName;
            return fileDetail;
        }
        //
        // GET: /DocumentDetails/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /DocumentDetails/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /DocumentDetails/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /DocumentDetails/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // Create Writeup Form 

        [HttpGet]
        public ActionResult CreateWriteupForm(int candidateId)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            CandidateWriteupEntity writeUpForm = new CandidateWriteupEntity();
            var cadidatewriteUpFormDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
            var personalInformationEntity = CandidateService.GetCandidateViewData(Convert.ToInt32(candidateAdminId), out candidateId);
            var educationalDetailsEntity = CandidateService.GetEducationalDetailsEntity(Convert.ToInt32(candidateId));
            @ViewBag.ModalTitle = "Writeup Details";
            if (cadidatewriteUpFormDetails != null)
            {
                return View("~/Views/DocumentDetails/_CreateWriteUpForm.cshtml", cadidatewriteUpFormDetails);
            }
            else
            {
                writeUpForm.CandidateName = personalInformationEntity.FirstName + " " + personalInformationEntity.MiddleName + " " + personalInformationEntity.LastName;
                writeUpForm.DateOfBirth = personalInformationEntity.BirthDate;
                writeUpForm.EducationalQualification = personalInformationEntity.OtherQualification;
                if (educationalDetailsEntity.EducationEntities != null)
                {
                    writeUpForm.EducationalQualification = educationalDetailsEntity.EducationEntities.Select(x => x.Course).FirstOrDefault();
                }
                return View("~/Views/DocumentDetails/_CreateWriteUpForm.cshtml", writeUpForm);
            }
        }
        [HttpPost]
        public JsonResult CreateWriteupForm(CandidateWriteupEntity writeUpForm)
        {
            if (writeUpForm != null)
            {
                var candidateId = Session["CandidateId"];
                //writeUpForm.CandidateId = Convert.ToInt32(candidateId);
                if (writeUpForm.CandidateWriteUpFormId > 0)
                {
                    CandidateService.UpdateWriteUpFormDetails(Convert.ToInt32(candidateId), writeUpForm);
                }
                else
                {
                    CandidateService.InsertWriteUpFormDetails(writeUpForm);
                }
                //TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
            }
            //return RedirectToAction("Create", "DocumentDetails");
            return Json("", JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult UploadEmploymentDocuments(int CandidateEmploymentDetailsId)
        {
            var candidateAdminId = Session["CandidateAdminId"];
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty;
            if (documentDetails != null)
            {
                filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
            }
            List<CandidateDocuments> ApointmentLetter = doc.FindAll(x => x.FileType.StartsWith("ApointmentLetter"));
            documentDetails.ApointmentLetterFileList = ApointmentLetter.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();

            List<CandidateDocuments> OfferLetter = doc.FindAll(x => x.FileType.StartsWith("OfferLetter"));
            documentDetails.OfferLetterFileList = OfferLetter.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();

            List<CandidateDocuments> RelievingLetter = doc.FindAll(x => x.FileType.StartsWith("RelievingLetter"));
            documentDetails.RelievingLetterFileList = RelievingLetter.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();

            List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter"));
            documentDetails.ResignationAcceptanceFileList = ResignationLetter.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();

            List<CandidateDocuments> ServiceLetter = doc.FindAll(x => x.FileType.StartsWith("ServiceLetter"));
            documentDetails.ServiceLetterFileList = ServiceLetter.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();

            List<CandidateDocuments> SalarySlip = doc.FindAll(x => x.FileType.StartsWith("SalarySlip"));
            documentDetails.SalarySlipFileList = SalarySlip.Where(m => m.MidwayDocumentDetailsId == CandidateEmploymentDetailsId).ToList();
            Session["CandidateEmploymentDetailsId"] = CandidateEmploymentDetailsId;
            return View("~/Views/DocumentDetails/_EmploymentDocumentUpload.cshtml", documentDetails);
        }
        public JsonResult UploadEmploymentDocuments(CandidateDocumentsEntity EmploymentDocument)
        {
            if (Session["CandidateEmploymentDetailsId"] != null)
                AddPreviousEmploymentDocument(EmploymentDocument, Convert.ToInt32(Session["CandidateEmploymentDetailsId"]));
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddPreviousEmploymentDocument(CandidateDocumentsEntity model, int MidwayDocumentDetailsId)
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
                    foreach (HttpPostedFileBase file in model.ApointmentLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "ApointmentLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "ApointmentLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                    foreach (HttpPostedFileBase file in model.OfferLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "OfferLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "OfferLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                    foreach (HttpPostedFileBase file in model.RelievingLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "RelievingLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "RelievingLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                    if (model.ResignationAcceptanceLetter != null)
                    {
                        foreach (HttpPostedFileBase file in model.ResignationAcceptanceLetter)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(filePath, file, "ResignationLetter_" + file.FileName);
                                filedetail = UpdateFileDetail(filePath, "ResignationLetter", file.FileName);
                                dbList.Add(filedetail);
                            }
                        }
                    }
                    foreach (HttpPostedFileBase file in model.ServiceLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "ServiceLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "ServiceLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }

                    foreach (HttpPostedFileBase file in model.SalarySlip)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "SalarySlip_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "SalarySlip", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }
                }
                if (documentDetails.EmployeeTypeId == 2)
                {
                    filePath = rootFolderPath + "/" + "Employment";
                    foreach (HttpPostedFileBase file in model.ContractLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "ContractLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "ContractLetter", file.FileName);
                            dbList.Add(filedetail);
                        }
                    }


                    foreach (HttpPostedFileBase file in model.DeputationLetter)
                    {
                        if (file != null)
                        {
                            _graphSharePointService.UploadDoc(filePath, file, "DeputationLetter_" + file.FileName);
                            filedetail = UpdateFileDetail(filePath, "DeputationLetter", file.FileName);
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
            return null;
        }
        public ActionResult GetEmploymentDocuments()
        {
            var candidateId = Session["CandidateId"];
            var candidateAdminId = Session["CandidateAdminId"];
            var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
            documentDetails.PreviousEmploymentDetails = CandidateService.GetPreviousEmploymentEntity(Convert.ToInt32(candidateId));
            List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
            string filePath = string.Empty;
            if (documentDetails != null)
            {
                filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
            }
            List<CandidateDocuments> ApointmentLetter = doc.FindAll(x => x.FileType.StartsWith("ApointmentLetter"));
            documentDetails.ApointmentLetterFileList = ApointmentLetter;

            List<CandidateDocuments> OfferLetter = doc.FindAll(x => x.FileType.StartsWith("OfferLetter"));
            documentDetails.OfferLetterFileList = OfferLetter;

            List<CandidateDocuments> RelievingLetter = doc.FindAll(x => x.FileType.StartsWith("RelievingLetter"));
            documentDetails.RelievingLetterFileList = RelievingLetter;

            List<CandidateDocuments> ResignationLetter = doc.FindAll(x => x.FileType.StartsWith("ResignationLetter"));
            documentDetails.ResignationAcceptanceFileList = ResignationLetter;

            List<CandidateDocuments> ServiceLetter = doc.FindAll(x => x.FileType.StartsWith("ServiceLetter"));
            documentDetails.ServiceLetterFileList = ServiceLetter;

            List<CandidateDocuments> SalarySlip = doc.FindAll(x => x.FileType.StartsWith("SalarySlip"));
            documentDetails.SalarySlipFileList = SalarySlip;

            List<CandidateDocuments> ContractLetter = doc.FindAll(x => x.FileType.StartsWith("ContractLetter"));
            documentDetails.ContractFileList = ContractLetter;

            List<CandidateDocuments> DeputationLetter = doc.FindAll(x => x.FileType.StartsWith("DeputationLetter"));
            return View("~/Views/DocumentDetails/_EmploymentDocumentView.cshtml", documentDetails);
        }

        //CANADA View/DocumentDetails/Create1
        public ActionResult Create1()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateIdForWUF = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                documentDetails.CandidateWriteUpDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
                var isBGV = CandidateService.IsBGV(Convert.ToInt32(candidateAdminId));
                documentDetails.IsBGV = isBGV;
                documentDetails.pifSectionsApproveRejectState = CandidateService.GetPifSectionsApproveRejectState(Convert.ToInt32(candidateAdminId), isBGV);
                Logger.Info("DocumentDetails Controller : Create1 method to get document data");
                if (documentDetails.CandidateWriteUpDetails == null)
                {
                    CandidateWriteupEntity CandidateWriteUpDetails = new CandidateWriteupEntity();
                    documentDetails.CandidateWriteUpDetails = CandidateWriteUpDetails;
                }
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty;
                if (documentDetails != null)
                {
                    filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
                }
                SharepointOps Ops = new SharepointOps();

             
                List<CandidateDocuments> Visa = doc.FindAll(x => x.FileType.StartsWith("Visa"));
                documentDetails.VisaList = Visa;

                List<CandidateDocuments> passportlist = doc.FindAll(x => x.FileType.StartsWith("Passport"));
                documentDetails.PassportFileList = passportlist;

                List<CandidateDocuments> Lincense = doc.FindAll(x => x.FileType.StartsWith("DriverLicense"));
                documentDetails.DriverLicenseFilesList = Lincense;
                return View(documentDetails);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create1(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                Logger.Info("DocumentDetails Controller : Create1 method to post document data");

                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];
                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";

                        if (modelv.WriteUpLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.WriteUpLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "WriteUpLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "WriteUpLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DriverLicenseFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DriverLicenseFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DriverLicense_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DriverLicense", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Statetaxform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Statetaxform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Statetaxform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Statetaxform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DirectDepositform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DirectDepositform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DirectDepositform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DirectDepositform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Voidedcheque != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Voidedcheque)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Voidedcheque_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Voidedcheque", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SocialInsuranceFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SocialInsuranceFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SocialInsurance_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SocialInsurance", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion
                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create1");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }



        // Armenia View/DocumentDetails/Create2
        public ActionResult Create2()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateIdForWUF = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                documentDetails.CandidateWriteUpDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
                var isBGV = CandidateService.IsBGV(Convert.ToInt32(candidateAdminId));
                documentDetails.IsBGV = isBGV;
                documentDetails.pifSectionsApproveRejectState = CandidateService.GetPifSectionsApproveRejectState(Convert.ToInt32(candidateAdminId), isBGV);
                Logger.Info("DocumentDetails Controller : Create2 method to get document data");
                if (documentDetails.CandidateWriteUpDetails == null)
                {
                    CandidateWriteupEntity CandidateWriteUpDetails = new CandidateWriteupEntity();
                    documentDetails.CandidateWriteUpDetails = CandidateWriteUpDetails;
                }
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty;
                if (documentDetails != null)
                {
                    filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
                }
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> WriteUpLetter = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter"));
                documentDetails.WriteUpFileList = WriteUpLetter;

                List<CandidateDocuments> Visa = doc.FindAll(x => x.FileType.StartsWith("Visa"));
                documentDetails.VisaList = Visa;

                List<CandidateDocuments> SsnCard = doc.FindAll(x => x.FileType.StartsWith("SsnCard"));
                documentDetails.SsnCardList = SsnCard;

                List<CandidateDocuments> SignedOfferletter = doc.FindAll(x => x.FileType.StartsWith("SignedOfferletter"));
                documentDetails.SignedOfferletterList = SignedOfferletter;

                List<CandidateDocuments> DirectDepositform = doc.FindAll(x => x.FileType.StartsWith("DirectDepositform"));
                documentDetails.DirectDepositformList = DirectDepositform;

                List<CandidateDocuments> privateEntrepreneur = doc.FindAll(x => x.FileType.StartsWith("privateEntrepreneur"));
                documentDetails.privateEntrepreneurFilesList = privateEntrepreneur;

                List<CandidateDocuments> WriteUpLetters = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter"));
                documentDetails.WriteUpFileList = WriteUpLetters;

                List<CandidateDocuments> passportlist = doc.FindAll(x => x.FileType.StartsWith("Passport"));
                documentDetails.PassportFileList = passportlist;

                List<CandidateDocuments> residentcard = doc.FindAll(x => x.FileType.StartsWith("Residentcard"));
                documentDetails.ResidentcardFilesList = residentcard;

                return View(documentDetails);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create2(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                Logger.Info("DocumentDetails Controller : Create2 method to post document data");
                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];
                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";

                        if (modelv.WriteUpLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.WriteUpLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "WriteUpLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "WriteUpLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SsnCard != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SsnCard)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SsnCard_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SsnCard", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.DirectDepositform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DirectDepositform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DirectDepositform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DirectDepositform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.privateEntrepreneurFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.privateEntrepreneurFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "privateEntrepreneur_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "privateEntrepreneur", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.ResidentcardFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.ResidentcardFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Residentcard_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Residentcard", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion
                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create2");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }


        //Romania view/DocumentDetails/Create3
        public ActionResult Create3()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateIdForWUF = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                documentDetails.CandidateWriteUpDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
                var isBGV = CandidateService.IsBGV(Convert.ToInt32(candidateAdminId));
                documentDetails.IsBGV = isBGV;
                documentDetails.pifSectionsApproveRejectState = CandidateService.GetPifSectionsApproveRejectState(Convert.ToInt32(candidateAdminId), isBGV);
                Logger.Info("DocumentDetails Controller : Create3 method to get document data");
                if (documentDetails.CandidateWriteUpDetails == null)
                {
                    CandidateWriteupEntity CandidateWriteUpDetails = new CandidateWriteupEntity();
                    documentDetails.CandidateWriteUpDetails = CandidateWriteUpDetails;
                }
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty;
                if (documentDetails != null)
                {
                    filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
                }
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> NIFList = doc.FindAll(x => x.FileType.StartsWith("NIF"));
                documentDetails.NationalIndentifiesList = NIFList;

                List<CandidateDocuments> cvList = doc.FindAll(x => x.FileType.StartsWith("CV"));
                documentDetails.CVFileList = cvList;

                List<CandidateDocuments> WriteUpLetter = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter"));
                documentDetails.WriteUpFileList = WriteUpLetter;

                List<CandidateDocuments> Visa = doc.FindAll(x => x.FileType.StartsWith("Visa"));
                documentDetails.VisaList = Visa;

                List<CandidateDocuments> SsnCard = doc.FindAll(x => x.FileType.StartsWith("SsnCard"));
                documentDetails.SsnCardList = SsnCard;

                List<CandidateDocuments> SignedOfferletter = doc.FindAll(x => x.FileType.StartsWith("SignedOfferletter"));
                documentDetails.SignedOfferletterList = SignedOfferletter;

                List<CandidateDocuments> HealthCheckup = doc.FindAll(x => x.FileType.StartsWith("HealthCheckup"));
                documentDetails.HealthCheckupFilesList = HealthCheckup;

                List<CandidateDocuments> Retirement = doc.FindAll(x => x.FileType.StartsWith("Retirement"));
                documentDetails.RetirementFilesList = Retirement;

                List<CandidateDocuments> BankAccount = doc.FindAll(x => x.FileType.StartsWith("BankAccount"));
                documentDetails.BankAccountFilesList = BankAccount;

                List<CandidateDocuments> WriteUpLette = doc.FindAll(x => x.FileType.StartsWith("WriteUpLetter"));
                documentDetails.WriteUpFileList = WriteUpLette;

                List<CandidateDocuments> passportlist = doc.FindAll(x => x.FileType.StartsWith("Passport"));
                documentDetails.PassportFileList = passportlist;

                List<CandidateDocuments> fiscalcode = doc.FindAll(x => x.FileType.StartsWith("Fiscalcode"));
                documentDetails.FiscalcodeFilesList = fiscalcode;

                List<CandidateDocuments> contractDocuments = doc.FindAll(x => x.FileType.StartsWith("Contractordocuments"));
                documentDetails.ContractordocumentFilesList = contractDocuments;

                return View(documentDetails);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create3(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                Logger.Info("DocumentDetails Controller : Create3 method to post document data");
                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];
                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";
                        if (modelv.NationalIndentifieFiles != null)
                        {

                            foreach (HttpPostedFileBase file in modelv.NationalIndentifieFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NIF_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NIF", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.CVFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.CVFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "CV_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "CV", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.WriteUpLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.WriteUpLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "WriteUpLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "WriteUpLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SsnCard != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SsnCard)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SsnCard_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SsnCard", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.HealthCheckupFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.HealthCheckupFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "HealthCheckup_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "HealthCheckup", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.RetirementFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.RetirementFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Retirement_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Retirement", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.BankAccountFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BankAccountFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BankAccount_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BankAccount", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.FiscalcodeFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.FiscalcodeFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Fiscalcode_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Fiscalcode", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.ContractordocumentFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.ContractordocumentFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Contractordocuments_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Contractordocuments", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion
                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create3");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public ActionResult Create4()
        {
            try
            {
                var candidateId = Session["CandidateId"];
                ViewBag.CandidateIdForWUF = candidateId;
                var candidateAdminId = Session["CandidateAdminId"];
                var id = (int)Session["CandidateAdminId"];
                var data = CandidateService.GetCandidateLocation(id);
                ViewBag.Location = data.Location;
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                documentDetails.CandidateWriteUpDetails = CandidateService.GetWriteUpFormDetails(Convert.ToInt32(candidateId));
                var isBGV = CandidateService.IsBGV(Convert.ToInt32(candidateAdminId));
                documentDetails.IsBGV = isBGV;
                documentDetails.pifSectionsApproveRejectState = CandidateService.GetPifSectionsApproveRejectState(Convert.ToInt32(candidateAdminId), isBGV);
                Logger.Info("DocumentDetails Controller : Create4 method to get document data");
                if (documentDetails.CandidateWriteUpDetails == null)
                {
                    CandidateWriteupEntity CandidateWriteUpDetails = new CandidateWriteupEntity();
                    documentDetails.CandidateWriteUpDetails = CandidateWriteUpDetails;
                }
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty;
                if (documentDetails != null)
                {
                    filePath = "/sites/integration/HR Docs/" + "NewJoinerPIF" + "/" + Session["CandidateAdminId"] + "/" + "Personal";
                }
                SharepointOps Ops = new SharepointOps();

                List<CandidateDocuments> Visa = doc.FindAll(x => x.FileType.StartsWith("Visa"));
                documentDetails.VisaList = Visa;

                List<CandidateDocuments> SignedOfferletter = doc.FindAll(x => x.FileType.StartsWith("SignedOfferletter"));
                documentDetails.SignedOfferletterList = SignedOfferletter;

                List<CandidateDocuments> BankAccount = doc.FindAll(x => x.FileType.StartsWith("BankAccount"));
                documentDetails.BankAccountFilesList = BankAccount;

                List<CandidateDocuments> LocalId = doc.FindAll(x => x.FileType.StartsWith("LocalIdProof"));
                documentDetails.LocalIdFilesList = LocalId;

                List<CandidateDocuments> Insurance = doc.FindAll(x => x.FileType.StartsWith("InsuranceDocument"));
                documentDetails.InsuranceFilesList = Insurance;

                List<CandidateDocuments> SocialSecurity = doc.FindAll(x => x.FileType.StartsWith("SocialSecurityNumber"));
                documentDetails.SocialSecurityFilesList = SocialSecurity;

                List<CandidateDocuments> Discolsure = doc.FindAll(x => x.FileType.StartsWith("NonDisclosureAgreement"));
                documentDetails.DisclosueFilesList = Discolsure;

                List<CandidateDocuments> TaxId = doc.FindAll(x => x.FileType.StartsWith("TaxIdFile"));
                documentDetails.TaxIdFilesList = TaxId;

                List<CandidateDocuments> Alta = doc.FindAll(x => x.FileType.StartsWith("AltaDocument"));
                documentDetails.AltaFilesList = Alta;

                List<CandidateDocuments> CURP = doc.FindAll(x => x.FileType.StartsWith("CURP"));
                documentDetails.CURPFilesList = CURP;

                List<CandidateDocuments> Passport = doc.FindAll(x => x.FileType.StartsWith("Passport"));
                documentDetails.PassportFileList = Passport;

                List<CandidateDocuments> Lincense = doc.FindAll(x => x.FileType.StartsWith("DriverLicense"));
                documentDetails.DriverLicenseFilesList = Lincense;

                List<CandidateDocuments> VoterId = doc.FindAll(x => x.FileType.StartsWith("VoterId"));
                documentDetails.VoterIdFilesList = VoterId;

                List<CandidateDocuments> Infonavit = doc.FindAll(x => x.FileType.StartsWith("Infonavit"));
                documentDetails.InfonavitFilesList = Infonavit;

                return View(documentDetails);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        [HttpPost]
        public ActionResult Create4(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                CandidateService.UpdateCandidateDocumentDetails(Convert.ToInt32(candidateId), modelv);
                Logger.Info("DocumentDetails Controller : Create4 method to post document data");
                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];
                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.LocalIdFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.LocalIdFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "LocalIdProof_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "LocalIdProof", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.BankAccountFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BankAccountFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BankAccount_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BankAccount", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.InsuranceFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.InsuranceFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "InsuranceDocument_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "InsuranceDocument", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DisclosureFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DisclosureFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NonDisclosureAgreement_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NonDisclosureAgreement", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SociaLSecurityFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SociaLSecurityFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SocialSecurityNumber_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SocialSecurityNumber", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.TaxIdFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.TaxIdFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "TaxIdFile_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "TaxIdFile", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.AltaFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.AltaFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "AltaDocument_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "AltaDocument", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.CURPFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.CURPFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "CURP_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "CURP", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DriverLicenseFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DriverLicenseFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DriverLicense_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DriverLicense", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.VoterIdFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.VoterIdFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "VoterId_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "VoterId", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.InfonavitFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.InfonavitFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Infonavit_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Infonavit", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion
                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create4");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }
        [HttpPost]
        public ActionResult Create5(CandidateDocumentsEntity modelv, string nagvigateUrl)
        {
            try
            {
                var candidateAdminId = Session["CandidateAdminId"];
                List<CandidateDocuments> doc = CandidateService.GetDocumentInfo(Convert.ToInt32(candidateAdminId));
                string filePath = string.Empty, rootFolderPath = string.Empty;

                var candidateId = Session["CandidateAdminId"];
                var documentDetails = CandidateService.GetCandidateDocumentEntity(Convert.ToInt32(candidateAdminId));
                CandidateService.UpdateCandidateDocumentDetails(Convert.ToInt32(candidateId), modelv);
                Logger.Info("DocumentDetails Controller : Create method to post Files data ");
                if (candidateId == null)
                    return View();
                else
                {

                    SharepointOps Ops = new SharepointOps();
                    rootFolderPath = "NewJoinerPIF" + "/" + candidateId;
                    List<string[]> dbList = new List<string[]>();
                    string[] filedetail = new string[3];


                    if (modelv.Photo != null)
                    {
                        foreach (HttpPostedFileBase file in modelv.Photo)
                        {
                            if (file != null)
                            {
                                _graphSharePointService.UploadDoc(rootFolderPath, file, "Photo_" + file.FileName);
                                filedetail = UpdateFileDetail(rootFolderPath, "Photo", file.FileName, 0);
                                dbList.Add(filedetail);
                            }
                        }
                    }

                    #region Personal Documents
                    if (documentDetails.EmployeeTypeId == 1 || documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Personal";
                        if (modelv.PassportFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PassportFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Passport_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Passport", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.AdharFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.AdharFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Adhar_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Adhar", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PanFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PanFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Pan_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Pan", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.NationalIndentifieFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.NationalIndentifieFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NIF_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NIF", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.CVFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.CVFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "CV_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "CV", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.RAFileList != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.RAFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "RA_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "RA", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.EBFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.EBFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EB_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EB", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.WriteUpLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.WriteUpLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "WriteUpLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "WriteUpLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.LOA != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.LOA)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "LOA_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "LOA", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Visa != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Visa)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Visa_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Visa", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_94 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_94)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "I_94_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_94", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_797 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_797)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "I_797_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_797", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SsnCard != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SsnCard)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SsnCard_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SsnCard", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SignedOfferletter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SignedOfferletter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SignedOfferletter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SignedOfferletter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.I_9Supportingdocument != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.I_9Supportingdocument)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, " I_9Supportingdocument_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "I_9Supportingdocument", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.W_4 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.W_4)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "W_4_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "W_4", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Statetaxform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Statetaxform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Statetaxform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Statetaxform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.DirectDepositform != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DirectDepositform)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DirectDepositform_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DirectDepositform", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Voidedcheque != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Voidedcheque)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Voidedcheque_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Voidedcheque", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.EmployeeAgreementFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.EmployeeAgreementFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EmployeeAgreement_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EmployeeAgreement", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.SSSID_E1Form != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.SSSID_E1Form)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "SSSID/E1Form/SSS_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "SSSID/E1Form/SSS", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.IndependentContractor != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.IndependentContractor)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Independentcontractor_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Independentcontractor", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.TINID_BIR != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.TINID_BIR)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "TINID/BIR_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "TINID/BIR", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PhilhealthID != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PhilhealthID)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PhilhealthID_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PhilhealthID", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Pag_IBIGID != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Pag_IBIGID)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Pag-IBIGID/RegistrationForm" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Pag-IBIGID/RegistrationForm", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Birth_Certificate != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Birth_Certificate)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-BirthCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-BirthCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Marriage_Certificate != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Marriage_Certificate)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-MarriageCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-MarriageCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.PSA_Birth_Certificate_Dependents != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PSA_Birth_Certificate_Dependents)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PSA-BirthCertificateDependent/s" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PSA-BirthCertificateDependent/s", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.NBI_Clearance != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.NBI_Clearance)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "NBI_Clearance" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "NBI_Clearance", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Cedula != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Cedula)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Cedula" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Cedula", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.BIR_1905_Form != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BIR_1905_Form)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BIR_1905_Form" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BIR_1905_Form", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.RDO != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.RDO)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "RDO" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "RDO", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Internet_Plan_Document != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Internet_Plan_Document)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Internet_Plan_Document" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Internet_Plan_Document", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.AccomplishedBackgroundCheck != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.AccomplishedBackgroundCheck)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "AccomplishedBackgroundCheck" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "AccomplishedBackgroundCheck", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Updated_CV != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Updated_CV)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Updated_CV" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Updated_CV", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.TOR != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.TOR)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "TOR" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "TOR", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Graduation_Diploma != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Graduation_Diploma)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "Graduation/Diploma" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "Graduation/Diploma", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.BIR_2316 != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.BIR_2316)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "BIR_2316" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "BIR_2316", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                        if (modelv.Certificate_Employment != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.Certificate_Employment)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "EmploymentCertificate" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "EmploymentCertificate", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }
                    }
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        if (modelv.PermanentAddressFiles != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.PermanentAddressFiles)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "PermanentAddress_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "PermanentAddress", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    #endregion

                    #region Education Documents
                    if (documentDetails.EmployeeTypeId == 1)
                    {
                        filePath = rootFolderPath + "/" + "Education";
                        if (modelv.Tenth != null)
                        {
                            foreach (var file in modelv.Tenth)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Tenth_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Tenth", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Twelth != null)
                        {
                            foreach (var file in modelv.Twelth)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Twelth_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Twelth", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.BE != null)
                        {
                            foreach (var file in modelv.BE)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "BE_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "BE", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Diploma != null)
                        {
                            foreach (var file in modelv.Diploma)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Diploma_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Diploma", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        if (modelv.Higher != null)
                        {
                            foreach (var file in modelv.Higher)
                            {
                                if (file != null && file.Files != null)
                                {
                                    foreach (var item in file.Files)
                                    {
                                        if (item != null)
                                        {
                                            _graphSharePointService.UploadDoc(filePath, item, "Higher_" + item.FileName);
                                            filedetail = UpdateFileDetail(filePath, "Higher", item.FileName, file.ID);
                                            dbList.Add(filedetail);
                                        }
                                    }
                                }
                            }
                        }
                        filePath = rootFolderPath + "/" + "Employment";
                    }
                    #endregion

                    if (documentDetails.EmployeeTypeId == 2)
                    {
                        filePath = rootFolderPath + "/" + "Employment";
                        if (modelv.ContractLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.ContractLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "ContractLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "ContractLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                        if (modelv.DeputationLetter != null)
                        {
                            foreach (HttpPostedFileBase file in modelv.DeputationLetter)
                            {
                                if (file != null)
                                {
                                    _graphSharePointService.UploadDoc(filePath, file, "DeputationLetter_" + file.FileName);
                                    filedetail = UpdateFileDetail(filePath, "DeputationLetter", file.FileName, 0);
                                    dbList.Add(filedetail);
                                }
                            }
                        }

                    }

                    foreach (string[] item in dbList)
                    {
                        CandidateService.SaveDocumentInfo(Convert.ToInt32(candidateId), documentDetails.Name, item, 0);
                    }
                    if (string.IsNullOrWhiteSpace(nagvigateUrl))
                    {
                        if (dbList.Count > 0)
                        {
                            TempData["ResponseMessage"] = Enums.ResponseMessages.Success.GetDescription();
                        }
                        return RedirectToAction("Create5");
                    }
                    else
                    {
                        return Redirect(nagvigateUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

    }

}
