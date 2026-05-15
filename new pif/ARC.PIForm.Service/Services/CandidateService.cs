using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using ARC.PIForm.Data.Repository;
using ARC.PIForm.Model;
using ARC.PIForm.Model.Entities;
using ARC.PIForm.Service.Interfaces;
using ARC.PIForm.Model.Helpers;
using log4net;

namespace ARC.PIForm.Service.Services
{
    public class CandidateService : ICandidateService
    {
        private CandidateRepository _candidateRepository;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private CandidateRepository CandidateRepository
        {
            get { return _candidateRepository ?? new CandidateRepository(); }
            set { _candidateRepository = value; }
        }

        public CandidateViewModel GetCandidateDetails(int candidateId)
        {
            try
            {
                var data = CandidateRepository.GetCandidateLocation(candidateId);
                var Location = data.Location;
                if (Location == "India")
                {
                    var candidateEducations = CandidateRepository.GetCandidateEducationDetails(candidateId);
                    var candidate = CandidateRepository.GetCandidate(candidateId);
                    var candidateVisa = CandidateRepository.GetCandidateVisaDetails(candidateId);
                    var candidateDependents = CandidateRepository.GetCandidateDependents(candidateId);
                    var candidateTrainings = CandidateRepository.GetCandidateTrainings(candidateId);
                    var candidateContact = CandidateRepository.GetCandidateContact(candidateId);
                    var candidateAddress = CandidateRepository.GetCandidateAddress(candidateId);
                    var candidateReferences = CandidateRepository.GetCandidateReferenceses(candidateId);
                    var candidateEmploymentDetails = CandidateRepository.GetCandidateEmploymentDetails(candidateId);
                    var candidateAdditionalDetails = CandidateRepository.GetCandidateAdditionalDetails(candidateId);
                    var candidatePifComments = CandidateRepository.GetComments(candidateId);
                    Logger.Info("CandidateService :   GetCandidateDetails method get");
                    return ConvertToCandidateViewData(candidate, candidateVisa, candidateDependents, candidateEducations, candidateContact, candidateAddress, candidateReferences, candidateEmploymentDetails, candidateAdditionalDetails, candidateTrainings);

                }
                else
                {
                    var candidateEducations = CandidateRepository.GetCandidateEducationDetail(candidateId);
                    var candidate = CandidateRepository.GetCandidate(candidateId);
                    var candidateVisa = CandidateRepository.GetCandidateVisaDetails(candidateId);
                    var candidateDependents = CandidateRepository.GetCandidateDependents(candidateId);
                    var candidateTrainings = CandidateRepository.GetCandidateTrainings(candidateId);
                    var candidateContact = CandidateRepository.GetCandidateContact(candidateId);
                    var candidateAddress = CandidateRepository.GetCandidateAddress(candidateId);
                    var candidateReferences = CandidateRepository.GetCandidateReferenceses(candidateId);
                    var candidateEmploymentDetails = CandidateRepository.GetCandidateEmploymentDetails(candidateId);
                    var candidateAdditionalDetails = CandidateRepository.GetCandidateAdditionalDetails(candidateId);
                    var candidatePifComments = CandidateRepository.GetComments(candidateId);
                    Logger.Info("CandidateService :   GetCandidateDetails method get");
                    return ConvertToCandidateViewData(candidate, candidateVisa, candidateDependents, candidateEducations, candidateContact, candidateAddress, candidateReferences, candidateEmploymentDetails, candidateAdditionalDetails, candidateTrainings);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("CandidateService : GetCandidateDetails method" + ex.Message);
                return null;
            }
        }

        public Candidate GetCandidateDetailsFromAdminId(int candidateAdminId)
        {
            var candidate = CandidateRepository.GetCandidateByCandidateAdmin(candidateAdminId);

            return candidate;
        }

        public CandidateAdmin GetCandidateAdminByCandidateAdmin(int candidateAdminId)
        {
            var candidateAdmin = CandidateRepository.GetCandidateAdminByCandidateAdmin(candidateAdminId);

            return candidateAdmin;
        }

        public SPCPersonalInformationEntity GetINSPCCandidateDetails(int candidateId)
        {
            var candidate = CandidateRepository.GetCandidate(candidateId);
            var candidateContact = CandidateRepository.GetCandidateContact(candidateId);
            var candidateAddress = CandidateRepository.GetCandidateAddress(candidateId).FirstOrDefault();

            if (candidate.IsNull()) return new SPCPersonalInformationEntity();

            if (candidateContact.IsNull())
                candidateContact = new CandidateContact();

            return new SPCPersonalInformationEntity()
            {
                Prefix = candidate.Prefix,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                LastName = candidate.LastName,
                BirthDate = candidate.BirthDate,
                Gender = candidate.Gender,
                BloodGroup = candidate.BloodGroup,
                PassportNumber = candidate.PassportNumber,
                PanCardNumber = candidate.PanCardNumber,
                AadharCardNumber = candidate.AadharCardNumber,
                WorkExperience = candidate.WorkExperience,
                Qualification = candidate.Qualification,
                EmailAddress = candidateContact.EmailAddress,
                EmergencyContact = candidateContact.EmergencyContactNumber,
                MobileNumberPrefix = candidateContact.MobileNumberPrefix,
                EmergencyNumberPrefix = candidateContact.EmergencyNumberPrefix,
                MobileNumber = candidateContact.MobileNumber,
                CandidateId = candidateId,
                //Address
                CurrentAddress = candidateAddress.IsNotNull() ? new CandidateAddressEntity()
                {
                    Address = candidateAddress.Address,
                    Landmark = candidateAddress.Landmark,
                    City = candidateAddress.City,
                    PinCode = candidateAddress.PinCode,
                    State = candidateAddress.State,
                    Country = candidateAddress.Country
                } : new CandidateAddressEntity()
            };
        }

        public PersonalInformationEntity GetCandidateViewData(int candidateAdminId, out int candidateId)
        {
           
               UpdateCandidateAdminStatus(candidateAdminId, null);

                var candidate = CandidateRepository.GetCandidateByCandidateAdmin(candidateAdminId);
                candidateId = 0;
                Logger.Info("CandidateService :   GetCandidateViewData method get CandidateRepository.GetCandidateByCandidateAdmin");
                // insert dummy record
                if (candidate.IsNull())
                {
                    var candidateAdminDetails = CandidateRepository.GetCandidateAdminByAdminId(candidateAdminId);
                    var candidateTemp = new PersonalInformationEntity()
                    {
                        FirstName = candidateAdminDetails.FirstName,
                        LastName = candidateAdminDetails.LastName,
                        MiddleName = candidateAdminDetails.MiddleName
                    };
                    candidateId = CandidateRepository.InsertCandidate(ConvertToServiceEntity(candidateTemp, candidateAdminId));
                    Logger.Info("CandidateService :   GetCandidateViewData method post CandidateRepository.InsertCandidate");
                    //dependents
                    InsertDependents(candidateTemp, candidateId);

                    // contact info
                    var contactInfo = new ContactInfoEntity()
                    {
                        EmailAddress = candidateAdminDetails.CandidateEmail
                    };
                    InsertContact(contactInfo, candidateId);

                    candidate = CandidateRepository.GetCandidateByCandidateAdmin(candidateAdminId);
                }

                if (candidate != null)
                {
                    candidateId = candidate.CandidateId;
                    var candidateDependents = CandidateRepository.GetCandidateDependents(candidateId);
                    var candidateVisaDetails = CandidateRepository.GetCandidateVisaDetails(candidateId);
                    var IsBGV = CandidateRepository.IsBGV(candidateAdminId);
                    var pifSectionsApproveRejectState = CandidateRepository.GetPifSectionsApproveRejectState(candidateAdminId, IsBGV);
                    return ConvertToPersonalInformationEntity(candidate, candidateDependents, candidateVisaDetails, pifSectionsApproveRejectState, IsBGV);
                }
                return new PersonalInformationEntity();
           
        }

        public SPCPersonalInformationEntity GetSPCCandidateViewData(int candidateAdminId, out int candidateId)
        {
            UpdateCandidateAdminStatus(candidateAdminId, null);
            CandidateSPC candidate = CandidateRepository.GetSPCCandidateByCandidateAdmin(candidateAdminId);

            candidateId = 0;

            // insert dummy record
            if (candidate.IsNull())
            {
                var candidateAdminDetails = CandidateRepository.GetCandidateAdminByAdminId(candidateAdminId);
                var candidateTemp = new SPCPersonalInformationEntity()
                {
                    FirstName = candidateAdminDetails.FirstName,
                    LastName = candidateAdminDetails.LastName,
                    MiddleName = candidateAdminDetails.MiddleName,
                    EmailAddress = candidateAdminDetails.CandidateEmail
                };
                candidateId = CandidateRepository.InsertCandidate(ConvertToServiceEntity(candidateTemp, candidateAdminId));
                candidate = CandidateRepository.GetSPCCandidateByCandidateAdmin(candidateAdminId);
            }

            if (candidate != null)
            {
                candidateId = candidate.CandidateId;
                var IsBGV = CandidateRepository.IsBGV(candidateAdminId);
                var pifSectionsApproveRejectState = CandidateRepository.GetPifSectionsApproveRejectState(candidateAdminId, IsBGV);
                return ConvertToPersonalInformationEntity(candidate, pifSectionsApproveRejectState, IsBGV);
            }
            return new SPCPersonalInformationEntity();
        }

        public IEnumerable<CanidatePIFCommentsEntity> GetPifComments(int candidateId)
        {
            var comments = CandidateRepository.GetComments(candidateId);

            if (comments.IsNull()) return null;

            return comments.Select(s => new CanidatePIFCommentsEntity
            {
                ID = s.ID,
                CandidateAdminId = s.CandidateAdminId,
                Comments = s.Comments,
                CandidateStatus = s.CandidateStatus,
                IsActive = s.IsActive,
                ApprovedDate = s.ApprovedDate,
                EditedBy = s.EditedBy
            }).ToList();
        }

        public bool UpdateCandidateAdminStatus(int candidateAdminId, string submittedLocation)
        {
            if (string.IsNullOrEmpty(submittedLocation))
                return CandidateRepository.UpdateCandidateAdminStatus(candidateAdminId, Enums.Statuses.InProgress.ToString(), null, null);


            return CandidateRepository.UpdateCandidateAdminStatus(candidateAdminId, Enums.Statuses.Submitted.ToString(),
                submittedLocation, DateTime.Now);
        }

        public void CandidatePIFStatusUpdateAlert(string candidateName)
        {
            CandidateRepository.CandidatePIFStatusUpdateAlert(candidateName);
        }

        public void InsertCandidateSubmittedHistory(CandidateSubmittedHistory candidateSubmittedHistory)
        {
            CandidateRepository.InsertCandidateSubmittedHistory(candidateSubmittedHistory);
        }

        public bool UpdateCandidateAdminEmpCreatedStatus(int candidateAdminId, string status)
        {
            return CandidateRepository.UpdateCandidateAdminEmpCreatedStatus(candidateAdminId, status);
        }

        public ContactInfoEntity GetCandidateContactInfoEntity(int candidateId, int candidateAdminId)
        {
            try
            {
                var candidateAddress = CandidateRepository.GetCandidateAddress(candidateId);

                var candidateContact = CandidateRepository.GetCandidateContact(candidateId);

                var candidateCurrentAddress =
                    candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Current.ToString());
                var candidatePermanentAddress =
                   candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Permanent.ToString());
                var otherAddresses =
                    candidateAddress.Where(x => x.AddressType == Enums.AddressTypes.Other.ToString()).ToList();
                var candidateShipmentAddress =
                   candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Shipment.ToString());

                var IsBGV = CandidateRepository.IsBGV(candidateAdminId);
                var pifSectionsApproveRejectState = CandidateRepository.GetPifSectionsApproveRejectState(candidateAdminId, IsBGV);

                Logger.Info("CandidateService : GetCandidateContactInfoEntity method get CandidateRepository.GetCandidateAddress and CandidateRepository.GetCandidateContact");
                if (candidateContact.IsNull())
                    candidateContact = new CandidateContact();

                return new ContactInfoEntity()
                {
                    CurrentAddress = candidateCurrentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        CandidateAddressId = candidateCurrentAddress.CandidateAddressId,
                        Address = candidateCurrentAddress.Address,
                        City = candidateCurrentAddress.City,
                        State = candidateCurrentAddress.State,
                        Country = candidateCurrentAddress.Country,
                        PinCode = candidateCurrentAddress.PinCode,
                        Landmark = candidateCurrentAddress.Landmark,
                        FromDate = candidateCurrentAddress.FromDate,
                        ToDate = candidateCurrentAddress.ToDate,
                        County = candidateCurrentAddress.County
                    } : null,
                    PermanentAddress = candidatePermanentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        CandidateAddressId = candidatePermanentAddress.CandidateAddressId,
                        Address = candidatePermanentAddress.Address,
                        City = candidatePermanentAddress.City,
                        State = candidatePermanentAddress.State,
                        Country = candidatePermanentAddress.Country,
                        PinCode = candidatePermanentAddress.PinCode,
                        Landmark = candidatePermanentAddress.Landmark,
                        FromDate = candidatePermanentAddress.FromDate,
                        ToDate = candidatePermanentAddress.ToDate,
                        County = candidatePermanentAddress.County
                    } : null,
                    ShipmentAddress = candidateShipmentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        CandidateAddressId = candidateShipmentAddress.CandidateAddressId,
                        Address = candidateShipmentAddress.Address,
                        City = candidateShipmentAddress.City,
                        State = candidateShipmentAddress.State,
                        Country = candidateShipmentAddress.Country,
                        PinCode = candidateShipmentAddress.PinCode,
                        Landmark = candidateShipmentAddress.Landmark,
                        FromDate = candidateShipmentAddress.FromDate,
                        ToDate = candidateShipmentAddress.ToDate,
                        County = candidateShipmentAddress.County
                    } : null,
                    EmailAddress = candidateContact.EmailAddress,
                    EmergencyContact = candidateContact.EmergencyContactNumber,
                    LandlineContact = candidateContact.LandlineContactNumber,
                    Shipment = candidateContact.Shipment,
                    EmergencyName = candidateContact.EmergencyName,
                    Relationship = candidateContact.Relationship,
                    MobileNumberPrefix = candidateContact.MobileNumberPrefix,
                    EmergencyNumberPrefix = candidateContact.EmergencyNumberPrefix,
                    MobileNumber = candidateContact.MobileNumber,
                    Fiscalcode = candidateContact.Fiscalcode,
                    EmergencyContactAddress = candidateContact.EmergencyContactAddress,
                    CandidateContactId = candidateContact.CandidateContactId,
                    ContactInformation = pifSectionsApproveRejectState.ContactInformation,
                    CurrentAddresss = pifSectionsApproveRejectState.CurrentAddress,
                    PermanentAddresss = pifSectionsApproveRejectState.PermanentAddress,
                    OtherAddresss = pifSectionsApproveRejectState.OtherAddress,
                    ShipmentAddresss = pifSectionsApproveRejectState.ShipmentAddress,

                    IsBGV = IsBGV,
                    IsDisabled = candidateContact.IsDisabled,

                    OtherAddresses = otherAddresses.IsNotNull() ? otherAddresses.Select(address => new CandidateOtherAddressEntity
                    {
                        Address = address.Address,
                        City = address.City,
                        State = address.State,
                        Country = address.Country,
                        PinCode = address.PinCode,
                        Landmark = address.Landmark,
                        FromDate = address.FromDate,
                        ToDate = address.ToDate
                    }).ToList() : null
                };
            }
            catch (Exception ex)
            {
                Logger.Error("CandidateService : GetCandidateContactInfoEntity method" + ex.Message);
                return null;
            }

        }

        public int SavePrevExpinMonths(string expInMonths,int candidateId)
        {
            return CandidateRepository.SavePrevExpinMonths(expInMonths,candidateId);
        }

        public EducationalDetailsEntity GetEducationalDetailsEntity(int candidateId)
        {
            try
            {
                var educationalDetails = CandidateRepository.GetCandidateEducationDetails(candidateId);
                var trainings = CandidateRepository.GetCandidateTrainings(candidateId);
                Logger.Info("CandidateService : GetEducationalDetailsEntity method get CandidateRepository.GetCandidateEducationDetailss and CandidateRepository.GetCandidateTrainings");
                var educationalDetailsEntity = new EducationalDetailsEntity();
                if (educationalDetails != null && educationalDetails.Count > 0)
                {
                    var educationalDetailsEnumeratedList = ConvertToEducationEntity(educationalDetails);
                    educationalDetailsEntity.EducationEntities = educationalDetailsEnumeratedList.ToList();
                }

                if (trainings != null && trainings.Count > 0)
                {
                    educationalDetailsEntity.Trainings = trainings.Select(ConvertToTrainingEntity).ToList();
                }
                return educationalDetailsEntity;
            }
            catch (Exception ex)
            {
                Logger.Error("CandidateService :GetEducationalDetailsEntity method" + ex.Message);
                return null;
            }
        }
        public EducationalDetailsEntity GetEducationalDetailsEntityUSA(int candidateId)
        {
            var educationalDetails = CandidateRepository.GetCandidateEducationDetail(candidateId);
            Console.WriteLine(educationalDetails);
            var trainings = CandidateRepository.GetCandidateTrainings(candidateId);
            var educationalDetailsEntity = new EducationalDetailsEntity();
            if (educationalDetails != null && educationalDetails.Count > 0)
            {
                var educationalDetailsEnumeratedList = ConvertToEducationEntity(educationalDetails);
                educationalDetailsEntity.EducationEntities = educationalDetailsEnumeratedList.ToList();
            }

            if (trainings != null && trainings.Count > 0)
            {
                educationalDetailsEntity.Trainings = trainings.Select(ConvertToTrainingEntity).ToList();
            }
            return educationalDetailsEntity;
        }
        public EducationEntity GetEducationalDetailsById(int candidateId, int candidateEductionId)
        {
            var educationalDetails = CandidateRepository.GetCandidateEducationDetails(candidateId, candidateEductionId);
            return ConvertToEducationEntity(educationalDetails);
        }

        public TrainingsEntity GetTrainingDetailsById(int candidateId, int CandidateTrainingsId)
        {
            var trainingDetails = CandidateRepository.GetCandidateTrainings(candidateId, CandidateTrainingsId);
            return ConvertToTrainingEntity(trainingDetails);
        }

        public PreviousEmploymentDetails GetPreviousEmploymentEntity(int candidateId)
        {
            var employeementDetails = CandidateRepository.GetCandidateEmploymentDetails(candidateId);
            if (employeementDetails.IsNotNull() && employeementDetails.Count > 0)
            {
                var employmentDetails = new PreviousEmploymentDetails();
                employmentDetails.PreviousEmployments = ConvertToPreviousEmploymentEntity(employeementDetails).ToList();
               // if(employmentDetails.PreviousEmployments.ToList()[0])
                return employmentDetails;
            }
            return null;
        }

        public PreviousEmploymentEntity GetPreviousEmploymentEntity(int candidateId, int previousEmployementId)
        {
            var employeementDetails = CandidateRepository.GetCandidateEmploymentDetails(candidateId, previousEmployementId);
            if (employeementDetails.IsNotNull())
            {
                var employmentDetails = new PreviousEmploymentEntity();
                employmentDetails = ConvertToPreviousEmploymentEntity(employeementDetails);
                return employmentDetails;
            }
            return null;
        }

        private static PersonalInformationEntity ConvertToPersonalInformationEntity(Candidate candidate, CandidateDependents candidateDependents, List<CandidateVisa> candidateVisaDetails, PifSectionsApproveRejectState pifSectionsApproveRejectState,bool isBGV)
        {
            candidateDependents = candidateDependents.IsNull() ? new CandidateDependents() : candidateDependents;
            
            return new PersonalInformationEntity()
            {
                Prefix = candidate.Prefix,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                LastName = candidate.LastName,
                Gender = candidate.Gender,
                MaritalStatus = candidate.MaritalStatus,
                PlaceOfBirth = candidate.PlaceOfBirth,
                AadharCardNumber = candidate.AadharCardNumber,
                AnniversaryDate = candidate.Anniversary,
                BirthDate = candidate.BirthDate,
                BloodGroup = candidate.BloodGroup,
                PassportNumber = candidate.PassportNumber,
                PassportIssuePlace = candidate.PassportIssuePlace,
                PassportExpiry = candidate.PassportExpiry,
                PanCardNumber = candidate.PanCardNumber,
                UanNumber = candidate.UanNumber,
                Qualification = candidate.Qualification,
                OtherQualification = candidate.Qualification,
                WorkExperience = candidate.WorkExperience,
                PreferredName = candidate.PreferredName,
                HighestQualification = candidate.HighestQualification,
                Certifications = candidate.Certifications,
                PreviousExperience = candidate.PreviousExperience,
                Pronouns = candidate.Pronouns,
                StatusinCanada = candidate.StatusinCanada,
                Ethinicity = candidate.Ethinicity,
                National_identifier_Type = candidate.National_identifier_Type,
                NationalIdentifierNumber = candidate.NationalIdentifierNumber,
                WorkerPermit = candidate.WorkerPermit,
                Citizenship = candidate.Citizenship,
                BankAccountName = candidate.BankAccountName,
                BankAccountNumber = candidate.BankAccountNumber,
                FatherName = candidateDependents.FatherName,
                FatherBirthDate = candidateDependents.FatherBirthDate,
                MotherName = candidateDependents.MotherName,
                MotherBirthDate = candidateDependents.MotherBirthDate,
                SpouseBirthDate = candidateDependents.SpouseBirthDate,
                SpouseName = candidateDependents.SpouseName,
                SpouseGender = candidateDependents.SpouseGender,
                FirstChildName = candidateDependents.FirstChildName,
                FirstChildGender = candidateDependents.FirstChildGender,
                FirstChildBirthDate = candidateDependents.FirstChildBirthDate,
                SecondChildBirthDate = candidateDependents.SecondChildBirthDate,
                SecondChildGender = candidateDependents.SecondChildGender,
                SecondChildName = candidateDependents.SecondChildName,
                VisaDetails = (candidateVisaDetails.IsNull() || candidateVisaDetails.Count <= 0) ? null : ConvertToCandidateVisaEntity(candidateVisaDetails),

                
                PersonalInformation = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.PersonalInformation,
                FamilyDetails       = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.FamilyDetails,
                PassportDetails     = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.PassportDetails,
                VisaDetailss        = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.VisaDetails,
                IsBGV               = isBGV,
                IsDisabled = candidate.IsDisabled,
                Nationality_Phi = candidate.Nationality_Phi,
                SSN_Phi = candidate.SSN_Phi,
                SocialSecuritySystem = candidate.SocialSecuritySystem,
                PhilhealthNumber = candidate.PhilhealthNumber,
                Pag_ibigNumber = candidate.Pag_ibigNumber,
                TaxIdentificationNumber = candidate.TaxIdentificationNumber
            };
        }

        private SPCPersonalInformationEntity ConvertToPersonalInformationEntity(CandidateSPC candidate,PifSectionsApproveRejectState pifSectionsApproveRejectState,bool isBGV)
        {
            if (candidate == null)
                return new SPCPersonalInformationEntity();

            if (candidate.ContactInfo.IsNull())
                candidate.ContactInfo = new CandidateContact();

            return new SPCPersonalInformationEntity()
            {
                Prefix = candidate.Prefix,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                LastName = candidate.LastName,
                BloodGroup = candidate.BloodGroup,
                Gender = candidate.Gender,
                AadharCardNumber = candidate.AadharCardNumber,
                BirthDate = candidate.BirthDate,
                PassportNumber = candidate.PassportNumber,
                PanCardNumber = candidate.PanCardNumber,
                Qualification = candidate.Qualification,
                OtherQualification = candidate.Qualification,
                WorkExperience = candidate.WorkExperience,

                EmailAddress = candidate.ContactInfo.EmailAddress,
                MobileNumberPrefix = candidate.ContactInfo.MobileNumberPrefix,
                EmergencyNumberPrefix = candidate.ContactInfo.EmergencyNumberPrefix,
                MobileNumber = candidate.ContactInfo.MobileNumber,
                EmergencyContact = candidate.ContactInfo.EmergencyContactNumber,
                CurrentAddress = candidate.AddressInfo.IsNotNull() ? new CandidateAddressEntity()
                {
                    Address = candidate.AddressInfo.Address,
                    Landmark = candidate.AddressInfo.Landmark,
                    City = candidate.AddressInfo.City,
                    PinCode = candidate.AddressInfo.PinCode,
                    State = candidate.AddressInfo.State,
                    Country = candidate.AddressInfo.Country
                } : null,

                PersonalInformation = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.PersonalInformation,
                ContactInformation  = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.ContactInformation,
                CurrentAddresss     = pifSectionsApproveRejectState == null ? false : pifSectionsApproveRejectState.CurrentAddress,
                IsBGV               = isBGV,
            };
        }

        private static CandidateViewModel ConvertToCandidateViewData(Candidate candidate, List<CandidateVisa> visadetails, CandidateDependents candidateDependents, List<CandidateEducationDetails> candidateEducations, CandidateContact candidateContact, List<CandidateAddress> candidateAddress, List<CandidateReferences> candidateReferences, List<CandidateEmploymentDetails> candidateEmploymentDetails, CandidateAdditionalDetails candidateAdditionalDetails, List<CandidateTrainings> candidateTrainings)
        {
            var currentAddress = candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Current.ToString());
            var permanentAddress = candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Permanent.ToString());
            var otherAddresses = candidateAddress.Where(x => x.AddressType == Enums.AddressTypes.Other.ToString()).ToList();
            var shipmentAddress = candidateAddress.FirstOrDefault(x => x.AddressType == Enums.AddressTypes.Shipment.ToString());
            candidateDependents = candidateDependents.IsNull() ? new CandidateDependents() : candidateDependents;
            candidateContact = candidateContact.IsNull() ? new CandidateContact() : candidateContact;


            return new CandidateViewModel()
            {
                PersonalInformationEntity = candidate.IsNotNull() ? new PersonalInformationEntity()
                {
                    Prefix = candidate.Prefix,
                    FirstName = candidate.FirstName,
                    MiddleName = candidate.MiddleName,
                    LastName = candidate.LastName,
                    BirthDate = candidate.BirthDate,
                    PlaceOfBirth = candidate.PlaceOfBirth,
                    AnniversaryDate = candidate.Anniversary,
                    Gender = candidate.Gender,
                    MaritalStatus = candidate.MaritalStatus,
                    PassportNumber = candidate.PassportNumber,
                    PanCardNumber = candidate.PanCardNumber,
                    PassportIssuePlace = candidate.PassportIssuePlace,
                    PassportExpiry = candidate.PassportExpiry,
                    AadharCardNumber = candidate.AadharCardNumber,
                    UanNumber = candidate.UanNumber,
                    WorkExperience = candidate.WorkExperience,
                    Qualification = candidate.Qualification,
                    BloodGroup = candidate.BloodGroup,
                    PreferredName = candidate.PreferredName,
                    HighestQualification = candidate.HighestQualification,
                    Certifications = candidate.Certifications,
                    PreviousExperience = candidate.PreviousExperience,
                    Pronouns = candidate.Pronouns,
                    StatusinCanada = candidate.StatusinCanada,
                    Ethinicity = candidate.Ethinicity,
                    National_identifier_Type = candidate.National_identifier_Type,
                    NationalIdentifierNumber = candidate.NationalIdentifierNumber,
                    WorkerPermit = candidate.WorkerPermit,
                    Citizenship = candidate.Citizenship,
                    BankAccountName = candidate.BankAccountName,
                    BankAccountNumber = candidate.BankAccountNumber,
                    Nationality_Phi = candidate.Nationality_Phi,
                    SSN_Phi = candidate.SSN_Phi,
                    SocialSecuritySystem = candidate.SocialSecuritySystem,
                    PhilhealthNumber = candidate.PhilhealthNumber,
                    Pag_ibigNumber = candidate.Pag_ibigNumber,
                    TaxIdentificationNumber = candidate.TaxIdentificationNumber,
                    //VisaExpiry = candidate.VisaExpiry,
                    //Visa = candidate.Visa,                     
                    FatherName = candidateDependents.FatherName,
                    FatherBirthDate = candidateDependents.FatherBirthDate,
                    MotherName = candidateDependents.MotherName,
                    MotherBirthDate = candidateDependents.MotherBirthDate,
                    SpouseName = candidateDependents.SpouseName,
                    SpouseGender = candidateDependents.SpouseGender,
                    SpouseBirthDate = candidateDependents.SpouseBirthDate,
                    FirstChildName = candidateDependents.FirstChildName,
                    FirstChildGender = candidateDependents.FirstChildGender,
                    FirstChildBirthDate = candidateDependents.FirstChildBirthDate,
                    SecondChildName = candidateDependents.SecondChildName,
                    SecondChildGender = candidateDependents.SecondChildGender,
                    SecondChildBirthDate = candidateDependents.SecondChildBirthDate,

                    VisaDetails = ConvertToCandidateVisaEntity(visadetails)
                } : new PersonalInformationEntity(),
                ContactInfoEntity = new ContactInfoEntity()
                {
                    CurrentAddress = currentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        Address = currentAddress.Address,
                        City = currentAddress.City,
                        State = currentAddress.State,
                        Country = currentAddress.Country,
                        PinCode = currentAddress.PinCode,
                        Landmark = currentAddress.Landmark,
                        FromDate = currentAddress.FromDate,
                        ToDate = currentAddress.ToDate,
                        County = currentAddress.County
                    } : new CandidateAddressEntity(),
                    PermanentAddress = permanentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        Address = permanentAddress.Address,
                        City = permanentAddress.City,
                        State = permanentAddress.State,
                        Country = permanentAddress.Country,
                        PinCode = permanentAddress.PinCode,
                        Landmark = permanentAddress.Landmark,
                        FromDate = permanentAddress.FromDate,
                        ToDate = permanentAddress.ToDate,
                        County = permanentAddress.County
                    } : new CandidateAddressEntity(),
                    ShipmentAddress = shipmentAddress.IsNotNull() ? new CandidateAddressEntity()
                    {
                        Address = shipmentAddress.Address,
                        City = shipmentAddress.City,
                        State = shipmentAddress.State,
                        Country = shipmentAddress.Country,
                        PinCode = shipmentAddress.PinCode,
                        Landmark = shipmentAddress.Landmark,
                        FromDate = shipmentAddress.FromDate,
                        ToDate = shipmentAddress.ToDate,
                        County = shipmentAddress.County
                    } : new CandidateAddressEntity(),
                    EmailAddress = candidateContact.EmailAddress,
                    EmergencyContact = candidateContact.EmergencyContactNumber,
                    LandlineContact = candidateContact.LandlineContactNumber,
                    Shipment = candidateContact.Shipment,
                    EmergencyName = candidateContact.EmergencyName,
                    Relationship = candidateContact.Relationship,
                    MobileNumberPrefix = candidateContact.MobileNumberPrefix,
                    EmergencyNumberPrefix = candidateContact.EmergencyNumberPrefix,
                    MobileNumber = candidateContact.MobileNumber,
                    Fiscalcode = candidateContact.Fiscalcode,
                    EmergencyContactAddress = candidateContact.EmergencyContactAddress,
                    OtherAddresses = otherAddresses.IsNotNull() ? otherAddresses.Select(address => new CandidateOtherAddressEntity
                    {
                        Address = address.Address,
                        City = address.City,
                        State = address.State,
                        Country = address.Country,
                        PinCode = address.PinCode,
                        Landmark = address.Landmark,
                        FromDate = address.FromDate,
                        ToDate = address.ToDate
                    }).ToList() : null
                },
                
                EducationEntities = ConvertToEducationEntity(candidateEducations),
                TrainingsEntities = candidateTrainings.Select(ConvertToTrainingEntity).ToList(),
                PreviousEmploymentEntities = ConvertToPreviousEmploymentEntity(candidateEmploymentDetails),
                Referenceses = ConvertToReferencesEntity(candidateReferences),
                Referencesess = ConvertToEntityToReferenceDetails(ConvertToReferencesEntity(candidateReferences)),
                AdditionalDetailsEntity = ConvertToAdditionalDetailEntity(candidateAdditionalDetails)

            };
        }

        private static TrainingsEntity ConvertToTrainingEntity(CandidateTrainings candidateTrainings)
        {
            if (candidateTrainings == null)
                return new TrainingsEntity();

            return new TrainingsEntity()
            {
                CandidateTrainingId = candidateTrainings.CandidateTrainingsId,
                Certifications = candidateTrainings.Certifications,
                InstituteName = candidateTrainings.InstituteName,
                Institute = candidateTrainings.Institute,
                TrainingsAttended = candidateTrainings.Trainings,
                TrainingFromDate = candidateTrainings.TrainingStartDate,
                TrainingToDate = candidateTrainings.TrainingEndDate,
                IsDisabled=candidateTrainings.IsDisabled
            };
        }

        private static CandidateTrainings ConvertToCandidateTrainings(TrainingsEntity trainingsEntity, int candidateId)
        {
            return new CandidateTrainings()
            {
                CandidateId = candidateId,
                CandidateTrainingsId = trainingsEntity.CandidateTrainingId,
                InstituteName = trainingsEntity.InstituteName,
                Certifications = trainingsEntity.Certifications,
                Trainings = trainingsEntity.TrainingsAttended,
                TrainingStartDate = trainingsEntity.TrainingFromDate,
                TrainingEndDate = trainingsEntity.TrainingToDate,
                Institute = trainingsEntity.Institute
            };
        }



        private static AdditionalDetailsEntity ConvertToAdditionalDetailEntity(CandidateAdditionalDetails candidateAdditionalDetails)
        {
            if (candidateAdditionalDetails == null)
                return new AdditionalDetailsEntity();
            return new AdditionalDetailsEntity()
            {
                VisaDenial = candidateAdditionalDetails.VisaDenial,
                VisaDenialDetails = candidateAdditionalDetails.VisaDenialDetails,
                OtherEmployerCommittment = candidateAdditionalDetails.OtherEmployerCommittment,
                OtherEmployerCommittmentDetails = candidateAdditionalDetails.OtherEmployerCommittmentDetails,
                OverseasAssignment = candidateAdditionalDetails.OverseasAssignment,
                OverseasAssignmentDetails = candidateAdditionalDetails.OverseasAssignmentDetails,
                EmidsFriendsRelatives = candidateAdditionalDetails.EmidsFriendsRelatives,
                EmidsFriendsRelativesDetails = candidateAdditionalDetails.EmidsFriendsRelativesDetails,
                Illness = candidateAdditionalDetails.Illness,
                IllnessDetails = candidateAdditionalDetails.IllnessDetails,
                Prosecution = candidateAdditionalDetails.Prosecution,
                ProsecutionDetails = candidateAdditionalDetails.ProsecutionDetails,
                TravelAbroad = candidateAdditionalDetails.TravelAbroad,
                TravelAbroadDetails = candidateAdditionalDetails.TravelAbroadDetails,
                TravelAbroadDuration = candidateAdditionalDetails.TravelAbroadDuration
            };
        }

        public AdditionalDetailsEntity GetCandidateAdditionalDetails(int candidateId)
        {
            if (candidateId == 0)
            {
                return new AdditionalDetailsEntity();
            }
            else
            {
                CandidateAdditionalDetails CAD = CandidateRepository.GetCandidateAdditionalDetails(candidateId);
                if (CAD == null)
                {
                    return new AdditionalDetailsEntity() { TravelAbroad = 1 };
                }
                else
                {
                    return new AdditionalDetailsEntity()
                    {
                        AdditionalDetailsEntityId = CAD.CandidateAddtionalDetailsId,
                        VisaDenial = CAD.VisaDenial,
                        VisaDenialDetails = CAD.VisaDenialDetails,
                        OverseasAssignment = CAD.OverseasAssignment,
                        OverseasAssignmentDetails = CAD.OverseasAssignmentDetails,
                        EmidsFriendsRelatives = CAD.EmidsFriendsRelatives,
                        EmidsFriendsRelativesDetails = CAD.EmidsFriendsRelativesDetails,
                        Illness = CAD.Illness,
                        IllnessDetails = CAD.IllnessDetails,
                        Prosecution = CAD.Prosecution,
                        ProsecutionDetails = CAD.ProsecutionDetails,
                        OtherEmployerCommittment = CAD.OtherEmployerCommittment,
                        OtherEmployerCommittmentDetails = CAD.OtherEmployerCommittmentDetails,
                        TravelAbroad = CAD.TravelAbroad,
                        TravelAbroadDetails = CAD.TravelAbroadDetails,
                        TravelAbroadDuration = CAD.TravelAbroadDuration
                    };
                }
            }
        }

        public bool UpdateCandidateDocumentDetails(int candidateAdminId, CandidateDocumentsEntity documentDetailsEntity)
        {
            //candidate.CandidateId = candidateId;
            Candidate candidate = new Candidate()
            {
                CandidateAdminId = candidateAdminId,
                Infonavit = documentDetailsEntity.Infonavit,
                Visa = documentDetailsEntity.VisaForm,
                StateTaxForm = documentDetailsEntity.StateTax,
                W_4 = documentDetailsEntity.W4,
                DirectDepositForm = documentDetailsEntity.Directdeposit,
                I_94 = documentDetailsEntity.I94,
                VoidedCheque = documentDetailsEntity.Voided,
                CandidateType = documentDetailsEntity.CandidateType,
                ssn = documentDetailsEntity.ssn
            };
            CandidateDocuments candidateDocumentDetails = new CandidateDocuments()
            {
                Infonavit = documentDetailsEntity.Infonavit,
                Visa = documentDetailsEntity.VisaForm,
                StateTaxForm = documentDetailsEntity.StateTax,
                W_4 = documentDetailsEntity.W4,
                I_94 = documentDetailsEntity.I94,
                DirectDepositForm = documentDetailsEntity.Directdeposit,
                VoidedCheque = documentDetailsEntity.Voided,
                CandidateType = documentDetailsEntity.CandidateType,
                ssn = documentDetailsEntity.ssn
            };

            return CandidateRepository.UpdateCandidateDocumentDetails(candidateDocumentDetails, candidate);

        }

        public bool UpdateCandidateAdminEmail(int candidateAdminId, ContactInfoEntity contactInfoEntity)
        {
            CandidateContact candidateContact = new CandidateContact()
            {                      
              EmailAddress = contactInfoEntity.EmailAddress
            };

            return CandidateRepository.UpdateCandiadateEmail( candidateAdminId, contactInfoEntity);

        }
        public bool UpdateCandidateAdditionalDetails(int candidateId, AdditionalDetailsEntity additionalDetailsEntity)
        {
            CandidateAdditionalDetails candidateAdditionalDetails = new CandidateAdditionalDetails()
            {
                CandidateAddtionalDetailsId = additionalDetailsEntity.AdditionalDetailsEntityId,
                CandidateId = candidateId,
                VisaDenial = additionalDetailsEntity.VisaDenial,
                VisaDenialDetails = Convert.ToBoolean(additionalDetailsEntity.VisaDenial)? additionalDetailsEntity.VisaDenialDetails : null,
                OverseasAssignment = additionalDetailsEntity.OverseasAssignment,
                OverseasAssignmentDetails = Convert.ToBoolean(additionalDetailsEntity.OverseasAssignment) ? additionalDetailsEntity.OverseasAssignmentDetails : null,
                EmidsFriendsRelatives = additionalDetailsEntity.EmidsFriendsRelatives,
                EmidsFriendsRelativesDetails = Convert.ToBoolean(additionalDetailsEntity.EmidsFriendsRelatives) ? additionalDetailsEntity.EmidsFriendsRelativesDetails : null,
                Illness = additionalDetailsEntity.Illness,
                IllnessDetails = Convert.ToBoolean(additionalDetailsEntity.Illness) ? additionalDetailsEntity.IllnessDetails : null,
                Prosecution = additionalDetailsEntity.Prosecution,
                ProsecutionDetails = Convert.ToBoolean(additionalDetailsEntity.Prosecution) ? additionalDetailsEntity.ProsecutionDetails : null,
                OtherEmployerCommittment = additionalDetailsEntity.OtherEmployerCommittment,
                OtherEmployerCommittmentDetails = additionalDetailsEntity.OtherEmployerCommittment ? additionalDetailsEntity.OtherEmployerCommittmentDetails : null,
                TravelAbroad = additionalDetailsEntity.TravelAbroad,
                TravelAbroadDetails = additionalDetailsEntity.TravelAbroadDetails, //? additionalDetailsEntity.TravelAbroadDetails : null,
                TravelAbroadDuration = additionalDetailsEntity.TravelAbroadDuration //? additionalDetailsEntity.TravelAbroadDuration: null 
            };

            return CandidateRepository.UpdateCandidateAdditionalDetails(candidateAdditionalDetails);

        }

        private static IEnumerable<References> ConvertToReferencesEntity(List<CandidateReferences> candidateReferences)
        {
            if (candidateReferences == null)
            {
                return new List<References>();
            }
            else
            {
                return candidateReferences.Select(candidateReference => new References()
                {
                    Guid = candidateReference.Guid,
                    Organization = candidateReference.Organization,
                    Name = candidateReference.Name,
                    Designation = candidateReference.Designation,
                    FromDate = candidateReference.FromDate,
                    ToDate = candidateReference.ToDate,
                    Email = candidateReference.Email,
                    AlternateNumber = candidateReference.AlternateNumber,
                    ReferenceTypeId = candidateReference.ReferenceTypeId,
                    Mobile = candidateReference.Mobile,
                    ReferenceId = candidateReference.CandidateReferencesId == 0 ? null : candidateReference.CandidateReferencesId
                }).ToList();
            }
        }


        private static IEnumerable<PreviousEmploymentEntity> ConvertToPreviousEmploymentEntity(List<CandidateEmploymentDetails> candidateEmploymentDetails)
        {
            if (candidateEmploymentDetails == null || candidateEmploymentDetails.Count < 1)
                return new List<PreviousEmploymentEntity>();

            return candidateEmploymentDetails.Select(candidateEmploymentDetail => new PreviousEmploymentEntity()
            {
                CandidateEmploymentDetailsId = candidateEmploymentDetail.CandidateEmploymentDetailsId,
                OrganizationName = candidateEmploymentDetail.OrganizationName,
                OrganizationLocation = candidateEmploymentDetail.OrganizationLocation,
                Designation = candidateEmploymentDetail.Designation,
                EmployeeCode = candidateEmploymentDetail.EmployeeCode,
                HumanResourceDesignation = candidateEmploymentDetail.HumanResourceDesignation,
                HumanResourceName = candidateEmploymentDetail.HumanResourceName,
                HumanResourceContact = candidateEmploymentDetail.HumanResourceContact,
                HumanResourceMail = candidateEmploymentDetail.HumanResourceMail,
                EmploymentStartDate = candidateEmploymentDetail.EmploymentStartDate,
                EmploymentEndDate = candidateEmploymentDetail.EmploymentEndDate,
                AnnualCompensation = candidateEmploymentDetail.AnnualCompensation,
                ReasonForLeaving = candidateEmploymentDetail.ReasonToLeave,
                WorkExperience = candidateEmploymentDetail.WorkExperience.ToString(),
                IsDisabled=candidateEmploymentDetail.IsDisabled,
                AgencyName = candidateEmploymentDetail.AgencyName,
                SeparationType = candidateEmploymentDetail.SeparationType,
                MobileNumberPrefix = candidateEmploymentDetail.MobileNumberPrefix,
                MobileNumber = candidateEmploymentDetail.MobileNumber,
                Manager = candidateEmploymentDetail.Manager
            }).ToList();
        }

        private static PreviousEmploymentEntity ConvertToPreviousEmploymentEntity(CandidateEmploymentDetails candidateEmploymentDetails)
        {
            if (candidateEmploymentDetails.IsNull())
                return new PreviousEmploymentEntity();

            return new PreviousEmploymentEntity()
            {
                CandidateEmploymentDetailsId = candidateEmploymentDetails.CandidateEmploymentDetailsId,
                OrganizationName = candidateEmploymentDetails.OrganizationName,
                OrganizationLocation = candidateEmploymentDetails.OrganizationLocation,
                Designation = candidateEmploymentDetails.Designation,
                EmployeeCode = candidateEmploymentDetails.EmployeeCode,
                HumanResourceDesignation = candidateEmploymentDetails.HumanResourceDesignation,
                HumanResourceName = candidateEmploymentDetails.HumanResourceName,
                HumanResourceContact = candidateEmploymentDetails.HumanResourceContact,
                HumanResourceMail = candidateEmploymentDetails.HumanResourceMail,
                EmploymentStartDate = candidateEmploymentDetails.EmploymentStartDate,
                EmploymentEndDate = candidateEmploymentDetails.EmploymentEndDate,
                AnnualCompensation = candidateEmploymentDetails.AnnualCompensation,
                ReasonForLeaving = candidateEmploymentDetails.ReasonToLeave,
                AgencyName = candidateEmploymentDetails.AgencyName,
                SeparationType = candidateEmploymentDetails.SeparationType,
                MobileNumberPrefix = candidateEmploymentDetails.MobileNumberPrefix,
                MobileNumber = candidateEmploymentDetails.MobileNumber,
                Manager = candidateEmploymentDetails.Manager
            };
        }


        private static IEnumerable<EducationEntity> ConvertToEducationEntity(List<CandidateEducationDetails> candidateEducations)
        {
            if (candidateEducations == null || candidateEducations.Count < 1)
                return new List<EducationEntity>();

            return candidateEducations.Select(candidateEducationDetails => new EducationEntity
            {
                CandidateEducationDetailsId = candidateEducationDetails.CandidateEducationDetailsId,
                UniversityName = candidateEducationDetails.UniversityName,
                UniversityAddress = candidateEducationDetails.UniversityAddress,
                UniversityContactNumber = candidateEducationDetails.UniversityContactNumber,
                RegistrationNumber = candidateEducationDetails.RegistrationNumber,
                Course = candidateEducationDetails.Course,
                Specialization = candidateEducationDetails.Specialization,
                CollegeAddress = candidateEducationDetails.CollegeAddress,
                CollegeContact = candidateEducationDetails.CollegeContact,
                CollegeName = candidateEducationDetails.CollegeName,
                CourseStartDate = candidateEducationDetails.CourseStartDate,
                CourseEndDate = candidateEducationDetails.CourseEndDate,
                EducationCategory = candidateEducationDetails.EducationCategory,
                IsDisabled=candidateEducationDetails.IsDisabled
                
            }).ToList();
        }

        private static EducationEntity ConvertToEducationEntity(CandidateEducationDetails candidateEducation)
        {
            if (candidateEducation.IsNull())
                return new EducationEntity();

            return new EducationEntity()
            {
                CandidateEducationDetailsId = candidateEducation.CandidateEducationDetailsId,
                UniversityName = candidateEducation.UniversityName,
                UniversityAddress = candidateEducation.UniversityAddress,
                UniversityContactNumber = candidateEducation.UniversityContactNumber,
                RegistrationNumber = candidateEducation.RegistrationNumber,
                Course = candidateEducation.Course,
                OtherCourse = candidateEducation.Course,
                Specialization = candidateEducation.Specialization,
                CollegeAddress = candidateEducation.CollegeAddress,
                CollegeContact = candidateEducation.CollegeContact,
                CollegeName = candidateEducation.CollegeName,
                CourseStartDate = candidateEducation.CourseStartDate,
                CourseEndDate = candidateEducation.CourseEndDate
            };
        }

        public CandidateAdmin IsUniqeIdentifierValid(string guid)
        {
            return CandidateRepository.GetCandidateAdmin(guid);
        }

        public PersonalInformationEntity InsertCandidate(PersonalInformationEntity personalInformation, int candidateAdminId, int candidateId)
        {
            try
            {
                var candidate = ConvertToServiceEntity(personalInformation, candidateAdminId);

                if (candidateId > 0)
                {
                    UpdateCandidate(candidate, candidateId);
                    UpdateDependents(personalInformation, candidateId);
                    Logger.Info("CandidateService : InsertCandidate method UpdateCandidate UpdateDependents");
                }
                else
                {
                    candidateId = CandidateRepository.InsertCandidate(candidate);
                    InsertDependents(personalInformation, candidateId);
                    Logger.Info("CandidateService : InsertCandidate method InsertCandidate InsertDependents");
                }

                DeleteCandidateVisa(candidateId);
                if (personalInformation.VisaDetails.IsNotNull())
                    InsertVisaDetails(personalInformation.VisaDetails, candidateId);

                personalInformation.CandidateId = candidateId;
                return personalInformation;
            }
            catch (Exception ex)
            {
                Logger.Error("CandidateService :InsertCandidate method" + ex.Message);
                return null;
            }
        }

        public SPCPersonalInformationEntity InsertCandidate(SPCPersonalInformationEntity personalInformation, int candidateAdminId, int candidateId)
        {
            var candidate = ConvertToServiceEntity(personalInformation, candidateAdminId);
            if (candidateId > 0)
                UpdateCandidate(candidate, candidateId);
            else
                candidateId = CandidateRepository.InsertCandidate(candidate);

            personalInformation.CandidateId = candidateId;
            return personalInformation;
        }
        public ContactInfoEntity InsertContactDetails(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            try
            {
                if (contactInfoEntity.CandidateContactId > 0)
                    UpdateContact(contactInfoEntity, candidateId);
                else
                    InsertContact(contactInfoEntity, candidateId);
                Logger.Info("CandidateService : InsertContactDetails method UpdateContact InsertContact");
                
                if (contactInfoEntity.PermanentAddress.IsNotNull() && contactInfoEntity.PermanentAddress.CandidateAddressId > 0)
                    UpdateAddress(contactInfoEntity, candidateId);
                else
                    InsertAddress(contactInfoEntity, candidateId);
                Logger.Info("CandidateService : InsertContactDetails method UpdateAddress InsertAddress");
                return contactInfoEntity;
            }
            catch (Exception ex)
            {
                Logger.Error("CandidateService :InsertContactDetails method" + ex.Message);
                return null;
            }
        }

        public EducationalDetailsEntity InsertEducationalDetails(List<TrainingsEntity> trainings, List<EducationEntity> educations, int candidateId)
        {
            InsertEducationDetails(educations, candidateId);
            InsertTrainings(trainings, candidateId);
            return new EducationalDetailsEntity() { EducationEntities = educations, Trainings = trainings };
        }

        public int InsertEducation(EducationEntity educationEntity, int candidateId)
        {
            Logger.Info("CandidateService : InsertEducation method CandidateRepository.InsertEducationDetails");
            return CandidateRepository.InsertEducationDetails(ConvertToEducationalDetails(educationEntity, candidateId));
        }

        public void UpdateEducation(EducationEntity educationEntity, int candidateId)
        {
            Logger.Info("CandidateService : UpdateEducation method CandidateRepository.UpdateCandidateEducationDetails");
            CandidateRepository.UpdateCandidateEducationDetails(ConvertToEducationalDetails(educationEntity, candidateId));
        }

        public void InsertTraining(TrainingsEntity trainingsEntity, int candidateId)
        {
            Logger.Info("CandidateService : InsertTraining method CandidateRepository.InsertTrainings");
            CandidateRepository.InsertTrainings(ConvertToCandidateTrainings(trainingsEntity, candidateId));
        }

        public void UpdateTraining(TrainingsEntity trainingsEntity, int candidateId)
        {
            Logger.Info("CandidateService : UpdateTraining method CandidateRepository.UpdateCandidateTrainings");
            CandidateRepository.UpdateCandidateTrainings(ConvertToCandidateTrainings(trainingsEntity, candidateId));
        }

        public PreviousEmploymentDetails InsertPreviousEmployment(List<PreviousEmploymentEntity> previousEmployments, int candidateId)
        {
            DeletePreviousEmployment(candidateId);
            Logger.Info("CandidateService : InsertPreviousEmployment method CandidateRepository.InsertEmploymentDetails");
            foreach (var previousEmploymentEntity in previousEmployments)
            {
                CandidateRepository.InsertEmploymentDetails(ConvertToEmploymentDetailsEntity(previousEmploymentEntity, candidateId));
            }
            return new PreviousEmploymentDetails() { PreviousEmployments = previousEmployments };
        }

        public int InsertPreviousEmployment(PreviousEmploymentEntity previousEmployments, int candidateId)
        {
            return CandidateRepository.InsertEmploymentDetails(ConvertToEmploymentDetailsEntity(previousEmployments, candidateId));
        }

        public void UpdatePreviousEmployment(PreviousEmploymentEntity previousEmployments, int candidateId)
        {
            Logger.Info("CandidateService : UpdatePreviousEmployment method CandidateRepository.UpdateCandidateEmploymentDetails");
            CandidateRepository.UpdateCandidateEmploymentDetails(ConvertToEmploymentDetailsEntity(previousEmployments, candidateId));
        }

        private void DeletePreviousEmployment(int candidateId)
        {
            Logger.Info("CandidateService : DeletePreviousEmployment method CandidateRepository.DeletePreviousEmployment");
            CandidateRepository.DeletePreviousEmployment(candidateId);
        }

        public void DeletePreviousEmployment(int candidateId, int employmentId)
        {
            CandidateRepository.DeletePreviousEmployment(candidateId, employmentId);
        }

        public void DeleteProfessionalReferences(int candidateId, string referenceId)
        {
            CandidateRepository.DeleteProfessionalReferences(candidateId, referenceId);
        }

        public List<ReferenceDetails> GetCandidateReferenceDetails(int candidateId)
        {
            List<CandidateReferences> lstCandidateReferences = CandidateRepository.GetCandidateReferenceDetails(candidateId);
            IEnumerable<References> lstReferences = ConvertToReferencesEntity(lstCandidateReferences);
            return ConvertToEntityToReferenceDetails(lstReferences);
        }

        public ReferenceDetails GetCandidateReferenceDetails(int candidateId, string referenceId)
        {
            List<CandidateReferences> lstCandidateReferences = CandidateRepository.GetCandidateReferenceDetails(candidateId, referenceId);
            IEnumerable<References> lstReferences = ConvertToReferencesEntity(lstCandidateReferences);
            return ConvertToEntityToReferenceDetails(lstReferences).FirstOrDefault();
        }

        private static List<ReferenceDetails> ConvertToEntityToReferenceDetails(IEnumerable<References> lstReferences)
        {
            var references = new List<ReferenceDetails>();

            if (lstReferences.IsNotNull())
            {
                var guids = lstReferences.Select(s => s.Guid).Distinct().ToList();
                foreach (var referenceGuid in guids.Distinct())
                {
                    references.Add(new ReferenceDetails()
                    {
                        Reference1 = lstReferences.Where(r => r.ReferenceTypeId == 1 && r.Guid == referenceGuid).FirstOrDefault(),
                        Reference2 = lstReferences.Where(r => r.ReferenceTypeId == 2 && r.Guid == referenceGuid).FirstOrDefault(),
                        Reference3 = lstReferences.Where(r => r.ReferenceTypeId == 3 && r.Guid == referenceGuid).FirstOrDefault(),
                    });
                }
            }
            return references;
        }

        public ReferenceDetails InsertUpdateReferenceDetails(ReferenceDetails referenceDetails, int candidateId)
        {
            string guid = Guid.NewGuid().ToString();

            if (referenceDetails.Reference1.Guid.IsNull())
            {
                referenceDetails.Reference1.Guid = guid;
                referenceDetails.Reference1.ReferenceTypeId = Convert.ToInt32(Enums.ReferenceTye.References1);
                CandidateRepository.InsertReferences(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference1, candidateId));
            }
            else
            {
                CandidateRepository.UpdateCandidateReferenceses(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference1, candidateId));
            }

            if (referenceDetails.Reference2.Guid.IsNull())
            {
                referenceDetails.Reference2.Guid = guid;
                referenceDetails.Reference2.ReferenceTypeId = Convert.ToInt32(Enums.ReferenceTye.References2);
                referenceDetails.Reference2.Organization = referenceDetails.Reference1.Organization;
                
                CandidateRepository.InsertReferences(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference2, candidateId));
            }
            else
            {
                referenceDetails.Reference2.Organization = referenceDetails.Reference1.Organization;
                CandidateRepository.UpdateCandidateReferenceses(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference2, candidateId));
            }
            if(referenceDetails.Reference3.Guid.IsNull())
            {
                referenceDetails.Reference3.Guid = guid;
                referenceDetails.Reference3.ReferenceTypeId = Convert.ToInt32(Enums.ReferenceTye.References3);
                referenceDetails.Reference3.Organization = referenceDetails.Reference1.Organization;
                CandidateRepository.InsertReferences(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference3, candidateId));
            }
            else
            {
                referenceDetails.Reference3.Organization = referenceDetails.Reference1.Organization;
                CandidateRepository.UpdateCandidateReferenceses(candidateId, ConvertoToReferenceEntity(referenceDetails.Reference3, candidateId));

            }
            return referenceDetails;
        }

        //private CandidateDocuments ConvertToDocumentDetailsEntity(CandidateDocumentsEntity documentDetailsEntity, int candidateId)
        //{
        //    return new CandidateDocuments()
        //    {
        //        CandidateId = candidateId,
        //        Infonavit = documentDetailsEntity.Infonavit

        //    };
        //}

        //public CandidateDocuments InsertDocumentDetails(CandidateDocuments documentDetailsEntity, int candidateId)
        //{
        //    CandidateRepository.InsertDocumentDetails(ConvertToAdditionalDetailsEntity(documentDetailsEntity,
        //        candidateId));
        //    return documentDetailsEntity;
        //}
        public AdditionalDetailsEntity InsertAdditionalDetails(AdditionalDetailsEntity additionalDetailsEntity, int candidateId)
        {
            CandidateRepository.InsertAdditionalDetails(ConvertToAdditionalDetailsEntity(additionalDetailsEntity,
                candidateId));
            return additionalDetailsEntity;
        }

        public bool UpdateCandidate(Candidate candidate, int candidateId)
        {
            candidate.CandidateId = candidateId;
            return CandidateRepository.UpdateCandidate(candidate);
        }

        public bool UpdateCandidate(CandidateSPC candidate, int candidateId)
        {
            candidate.CandidateId = candidateId;
            return CandidateRepository.UpdateCandidate(candidate);
        }

        private void UpdateDependents(PersonalInformationEntity personalInformation, int candidateId)
        {
            CandidateRepository.UpdateCandidateDependents(ConvertToDependentsEntity(personalInformation, candidateId));
        }
        public void InsertWriteUpFormDetails(CandidateWriteupEntity CandidateWriteupDetails)
        {
            CandidateRepository.InsertWriteUpFormDetails(CandidateWriteupDetails);
        }
        public CandidateWriteupEntity GetWriteUpFormDetails(int candidateId)
        {
            return CandidateRepository.GetWriteUpFormDetails(candidateId);
        }
        public CandidateWriteupEntity UpdateWriteUpFormDetails(int candidateId, CandidateWriteupEntity writeUpForm)
        {
            return CandidateRepository.UpdateWriteUpFormDetails(candidateId, writeUpForm);
        }
        private Candidate ConvertToServiceEntity(PersonalInformationEntity candidate, int candidateAdminId)
        {
            return new Candidate()
            {
                Prefix = candidate.Prefix,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                LastName = candidate.LastName,
                BirthDate = candidate.BirthDate,
                BloodGroup = candidate.BloodGroup,
                Anniversary = candidate.MaritalStatus == "Married" ? candidate.AnniversaryDate : null,
                Gender = candidate.Gender,
                MaritalStatus = candidate.MaritalStatus,
                Qualification = candidate.Qualification != "Others" ? candidate.Qualification : candidate.OtherQualification,
                WorkExperience = candidate.WorkExperience,
                PanCardNumber = string.IsNullOrEmpty(candidate.PanCardNumber) ? null : candidate.PanCardNumber.ToUpper(),
                AadharCardNumber = candidate.AadharCardNumber,
                UanNumber = candidate.UanNumber,
                PassportNumber = candidate.PassportNumber,
                PassportExpiry = candidate.PassportExpiry,
                PassportIssuePlace = candidate.PassportIssuePlace,
                PlaceOfBirth = candidate.PlaceOfBirth,
                //VisaExpiry = candidate.VisaExpiry,
                //Visa = candidate.Visa,
                CandidateAdminId = candidateAdminId,
                National_identifier_Type = candidate.National_identifier_Type,
                Ethinicity = candidate.Ethinicity,
                NationalIdentifierNumber = candidate.NationalIdentifierNumber,
                PreferredName = candidate.PreferredName,
                HighestQualification = candidate.HighestQualification,
                Certifications = candidate.Certifications,
                PreviousExperience = candidate.PreviousExperience,
                Pronouns = candidate.Pronouns,
                StatusinCanada = candidate.StatusinCanada,
                WorkerPermit =  candidate.WorkerPermit,
                Citizenship = candidate.Citizenship,
                BankAccountName = candidate.BankAccountName,
                BankAccountNumber = candidate.BankAccountNumber,
                Nationality_Phi = candidate.Nationality_Phi,
                SSN_Phi = candidate.SSN_Phi,
                SocialSecuritySystem = candidate.SocialSecuritySystem,
                PhilhealthNumber = candidate.PhilhealthNumber,
                Pag_ibigNumber = candidate.Pag_ibigNumber,
                TaxIdentificationNumber = candidate.TaxIdentificationNumber
            };
        }

        private CandidateSPC ConvertToServiceEntity(SPCPersonalInformationEntity candidate, int candidateAdminId)
        {
            return new CandidateSPC()
            {
                Prefix = candidate.Prefix,
                FirstName = candidate.FirstName,
                MiddleName = candidate.MiddleName,
                LastName = candidate.LastName,
                BirthDate = candidate.BirthDate,
                BloodGroup = candidate.BloodGroup,
                Gender = candidate.Gender,
                Qualification = candidate.Qualification != "Others" ? candidate.Qualification : candidate.OtherQualification,
                WorkExperience = candidate.WorkExperience,
                PanCardNumber = string.IsNullOrEmpty(candidate.PanCardNumber) ? null : candidate.PanCardNumber.ToUpper(),
                AadharCardNumber = candidate.AadharCardNumber,
                PassportNumber = candidate.PassportNumber,
                CandidateAdminId = candidateAdminId,
                //Contact
                ContactInfo = new CandidateContact()
                {
                    EmailAddress = candidate.EmailAddress,
                    MobileNumberPrefix = candidate.MobileNumberPrefix,
                    MobileNumber = candidate.MobileNumber,
                    EmergencyContactNumber = candidate.EmergencyContact,
                    EmergencyNumberPrefix = candidate.EmergencyNumberPrefix,
                },
                //Address
                AddressInfo = candidate.CurrentAddress.IsNotNull() ? new CandidateAddress()
                {
                    Address = candidate.CurrentAddress.Address,
                    AddressType = Enums.AddressTypes.Current.ToString(),
                    Landmark = candidate.CurrentAddress.Landmark,
                    City = candidate.CurrentAddress.City,
                    PinCode = candidate.CurrentAddress.PinCode,
                    State = candidate.CurrentAddress.State,
                    Country = candidate.CurrentAddress.Country
                } : new CandidateAddress()
            };
        }

        private void InsertDependents(PersonalInformationEntity personalInformation, int candidateId)
        {
            CandidateRepository.InsertDependents(ConvertToDependentsEntity(personalInformation, candidateId));
        }

        private CandidateDependents ConvertToDependentsEntity(PersonalInformationEntity personalInformation, int candidateId)
        {
            var dependents = new CandidateDependents();
            dependents.CandidateId = candidateId;
            dependents.FatherBirthDate = personalInformation.FatherBirthDate;
            dependents.FatherName = personalInformation.FatherName;
            dependents.MotherName = personalInformation.MotherName;
            dependents.MotherBirthDate = personalInformation.MotherBirthDate;
            if (personalInformation.MaritalStatus == "Married")
            {
                dependents.SpouseName = personalInformation.SpouseName;
                dependents.SpouseGender = personalInformation.SpouseGender;
                dependents.SpouseBirthDate = personalInformation.SpouseBirthDate;
                dependents.FirstChildName = personalInformation.FirstChildName;
                dependents.FirstChildGender = personalInformation.FirstChildGender;
                dependents.FirstChildBirthDate = personalInformation.FirstChildBirthDate;
                dependents.SecondChildName = personalInformation.SecondChildName;
                dependents.SecondChildGender = personalInformation.SecondChildGender;
                dependents.SecondChildBirthDate = personalInformation.SecondChildBirthDate;
            }
            return dependents;
        }

        private void InsertVisaDetails(List<CandidateVisaEntity> candidateVisaDetails, int candidateId)
        {
            foreach (var candidateVisaDetail in candidateVisaDetails)
            {
                if (string.IsNullOrWhiteSpace(candidateVisaDetail.VisaType) || string.IsNullOrWhiteSpace(candidateVisaDetail.VisaIssuedToPlace) || candidateVisaDetail.VisaExpiry.IsNotNull())
                    CandidateRepository.InsertCandidateVisa(ConvertToVisaDetails(candidateVisaDetail, candidateId));
            }
        }

        private void DeleteCandidateVisa(int candidateId)
        {
            CandidateRepository.DeleteCandidateVisa(candidateId);
        }



        private CandidateVisa ConvertToVisaDetails(CandidateVisaEntity candidateVisa, int candidateId)
        {
            return new CandidateVisa()
            {
                CandidateId = candidateId,
                Expiry = candidateVisa.VisaExpiry,
                Place = candidateVisa.VisaIssuedToPlace,
                VisaType = candidateVisa.VisaType
            };
        }

        private void InsertContact(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            Logger.Info("CandidateService : InsertContact method CandidateRepository.InsertContact");
            CandidateRepository.InsertContact(ConvertToContactEntity(contactInfoEntity, candidateId));
        }

        private void UpdateContact(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            Logger.Info("CandidateService : UpdateContact method CandidateRepository.UpdateCandidateContact");
            CandidateRepository.UpdateCandidateContact(ConvertToContactEntity(contactInfoEntity, candidateId));
        }

        private CandidateContact ConvertToContactEntity(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            return new CandidateContact()
            {
                CandidateId = candidateId,
                CandidateContactId = contactInfoEntity.CandidateContactId,
                EmailAddress = contactInfoEntity.EmailAddress,
                MobileNumberPrefix = contactInfoEntity.MobileNumberPrefix,
                MobileNumber = contactInfoEntity.MobileNumber,
                EmergencyContactNumber = contactInfoEntity.EmergencyContact,
                LandlineContactNumber = contactInfoEntity.LandlineContact,
                Shipment = contactInfoEntity.Shipment,
                EmergencyName = contactInfoEntity.EmergencyName,
                Relationship = contactInfoEntity.Relationship,
                EmergencyNumberPrefix = contactInfoEntity.EmergencyNumberPrefix,
                Fiscalcode = contactInfoEntity.Fiscalcode,
                IsDisabled = contactInfoEntity.IsDisabled,
                EmergencyContactAddress = contactInfoEntity.EmergencyContactAddress
            };
        }

        private void InsertAddress(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.CurrentAddress, Enums.AddressTypes.Current.ToString()));
            //CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress, Enums.AddressTypes.Permanent.ToString()));
            Logger.Info("CandidateService : InsertAddress method CandidateRepository.InsertAddress");
            if (contactInfoEntity.ShipmentAddress != null)
            {
                CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.ShipmentAddress, Enums.AddressTypes.Shipment.ToString()));
            }
            else
            {
                CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.ShipmentAddress = contactInfoEntity.CurrentAddress, Enums.AddressTypes.Permanent.ToString()));
            }
            if (contactInfoEntity.PermanentAddress != null)
            {
                CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress, Enums.AddressTypes.Permanent.ToString()));
            }
            else
            {
                CandidateRepository.InsertAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress = contactInfoEntity.CurrentAddress, Enums.AddressTypes.Permanent.ToString()));
            }
            if (contactInfoEntity.OtherAddresses.IsNotNull())//Other Address null exception handaled
            {
                InsertOtherAddress(contactInfoEntity.OtherAddresses, candidateId);
            }
        }

        private void UpdateAddress(ContactInfoEntity contactInfoEntity, int candidateId)
        {
            CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.CurrentAddress, Enums.AddressTypes.Current.ToString()));
            //CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress, Enums.AddressTypes.Permanent.ToString()));
            Logger.Info("CandidateService : UpdateAddress method CandidateRepository.UpdateCandidateAddress");
            if (contactInfoEntity.ShipmentAddress != null)
            {
                CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.ShipmentAddress, Enums.AddressTypes.Shipment.ToString()));
            }
            else {
                CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.ShipmentAddress = contactInfoEntity.CurrentAddress, Enums.AddressTypes.Shipment.ToString()));
            }
            if (contactInfoEntity.PermanentAddress != null)
            {
                CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress, Enums.AddressTypes.Permanent.ToString()));
            }
            else
            {
                CandidateRepository.UpdateCandidateAddress(ConvertToAddressEntity(candidateId, contactInfoEntity.PermanentAddress = contactInfoEntity.PermanentAddress, Enums.AddressTypes.Permanent.ToString()));
            }
            DeleteOtherAddress(candidateId);
            if (contactInfoEntity.OtherAddresses.IsNotNull())//Other Address null exception handaled
            {
                InsertOtherAddress(contactInfoEntity.OtherAddresses, candidateId);
            }

        }

        private void InsertOtherAddress(List<CandidateOtherAddressEntity> otherAddress, int candidateId)
        {
            DeleteOtherAddress(candidateId);
            if (otherAddress.IsNotNull())
                foreach (var candidateAddressEntity in otherAddress)
                {
                    CandidateRepository.InsertAddress(ConvertToOtherAddressEntity(candidateId, candidateAddressEntity,
                        Enums.AddressTypes.Other.ToString()));
                }
        }

        private void DeleteOtherAddress(int candidateId)
        {
            CandidateRepository.DeleteAddress(candidateId, Enums.AddressTypes.Other.ToString());
        }

        private static CandidateAddress ConvertToAddressEntity(int candidateId, CandidateAddressEntity addressEntity, string addressType)
        {        
                return new CandidateAddress()
                {
                    CandidateId = candidateId,
                    CandidateAddressId = Convert.ToInt32(addressEntity.CandidateAddressId),
                    AddressType = addressType,
                    Address = addressEntity.Address,
                    State = addressEntity.State,
                    City = addressEntity.City,
                    PinCode = addressEntity.PinCode,
                    Country = addressEntity.Country,
                    Landmark = addressEntity.Landmark,
                    FromDate = addressEntity.FromDate,
                    ToDate = addressEntity.ToDate,
                    County = addressEntity.County
                };
        }
        private static CandidateAddress ConvertToOtherAddressEntity(int candidateId, CandidateOtherAddressEntity addressEntity, string addressType)
        {
            return new CandidateAddress()
            {
                CandidateId = candidateId,
                AddressType = addressType,
                Address = addressEntity.Address,
                State = addressEntity.State,
                City = addressEntity.City,
                PinCode = addressEntity.PinCode,
                Country = addressEntity.Country,
                Landmark = addressEntity.Landmark,
                FromDate = addressEntity.FromDate,
                ToDate = addressEntity.ToDate
            };
        }

        private void InsertEducationDetails(List<EducationEntity> educations, int candidateId)
        {
            Logger.Info("CandidateService : InsertEducationDetails method CandidateRepository.InsertEducationDetails");
            DeleteEducation(candidateId);
            foreach (var educationEntity in educations)
            {
                CandidateRepository.InsertEducationDetails(ConvertToEducationalDetails(educationEntity, candidateId));
            }
        }

        private void DeleteEducation(int candidateId)
        {
            Logger.Info("CandidateService : DeleteEducation method CandidateRepository.DeleteEducationDetails");
            CandidateRepository.DeleteEducationDetails(candidateId);
        }

        public void DeleteEducation(int candidateId, int educationId)
        {
            CandidateRepository.DeleteEducationDetails(candidateId, educationId);
        }

        private void InsertTrainings(List<TrainingsEntity> trainings, int candidateId)
        {
            DeleteTrainings(candidateId);
            foreach (var trainingsEntity in trainings)
            {
                CandidateRepository.InsertTrainings(ConvertToCandidateTrainings(trainingsEntity, candidateId));
            }
        }

        private void DeleteTrainings(int candidateId)
        {
            CandidateRepository.DeleteTrainings(candidateId);
        }

        public void DeleteTraining(int candidateId, int trainingId)
        {
            CandidateRepository.DeleteTrainings(candidateId, trainingId);
        }


        private CandidateReferences ConvertoToReferenceEntity(References references, int candidateId)
        {
            return new CandidateReferences()
            {
                CandidateId = candidateId,
                Name = references.Name,
                FromDate = references.FromDate,
                ToDate = references.ToDate,
                Designation = references.Designation,
                Organization = references.Organization,
                Email = references.Email,
                Mobile = references.Mobile,
                ReferenceTypeId = references.ReferenceTypeId,
                CandidateReferencesId = references.ReferenceId,
                AlternateNumber = references.AlternateNumber,
                Guid = references.Guid
            };
        }

        private CandidateEducationDetails ConvertToEducationalDetails(EducationEntity education, int candidateId)
        {
            return new CandidateEducationDetails()
            {
                CandidateId = candidateId,
                CandidateEducationDetailsId = education.CandidateEducationDetailsId,
                UniversityName = education.UniversityName,
                UniversityAddress = education.UniversityAddress,
                UniversityContactNumber = education.UniversityContactNumber,
                RegistrationNumber = education.RegistrationNumber,
                Course = education.Course != null && education.Course != "Others" ? education.Course : education.OtherCourse,
                OtherCourse = education.Course != null && education.Course == "Others" ? education.Course : "",
                Specialization = education.Specialization,
                CollegeName = education.CollegeName,
                CollegeAddress = education.CollegeAddress,
                CollegeContact = education.CollegeContact,
                CourseStartDate = education.CourseStartDate,
                CourseEndDate = education.CourseEndDate,
                FileNamePath = String.Empty
            };
        }

       
        private CandidateAdditionalDetails ConvertToAdditionalDetailsEntity(AdditionalDetailsEntity additionalDetailsEntity, int candidateId)
        {
            return new CandidateAdditionalDetails()
            {
                CandidateId = candidateId,
                VisaDenial = additionalDetailsEntity.VisaDenial,
                VisaDenialDetails = additionalDetailsEntity.VisaDenialDetails,
                OverseasAssignment = additionalDetailsEntity.OverseasAssignment,
                OverseasAssignmentDetails = additionalDetailsEntity.OverseasAssignmentDetails,
                EmidsFriendsRelatives = additionalDetailsEntity.EmidsFriendsRelatives,
                EmidsFriendsRelativesDetails = additionalDetailsEntity.EmidsFriendsRelativesDetails,
                Illness = additionalDetailsEntity.Illness,
                IllnessDetails = additionalDetailsEntity.IllnessDetails,
                OtherEmployerCommittment = additionalDetailsEntity.OtherEmployerCommittment,
                OtherEmployerCommittmentDetails = additionalDetailsEntity.OtherEmployerCommittmentDetails,
                Prosecution = additionalDetailsEntity.Prosecution,
                ProsecutionDetails = additionalDetailsEntity.ProsecutionDetails,
                TravelAbroad = additionalDetailsEntity.TravelAbroad,
                TravelAbroadDetails = additionalDetailsEntity.TravelAbroadDetails,
                TravelAbroadDuration = additionalDetailsEntity.TravelAbroadDuration
            };
        }

        private static List<CandidateVisaEntity> ConvertToCandidateVisaEntity(IEnumerable<CandidateVisa> candidateVisaDetails)
        {
            var visaDetails = candidateVisaDetails.Select(r => new CandidateVisaEntity
            {
                CandidateId = r.CandidateId,
                VisaType = r.VisaType,
                VisaExpiry = r.Expiry,
                VisaIssuedToPlace = r.Place

            }).ToList();
            return visaDetails;
        }

        #region Admin

        private CandidateEmploymentDetails ConvertToEmploymentDetailsEntity(PreviousEmploymentEntity previousEmploymentEntity, int candidateId)
        {
            return new CandidateEmploymentDetails()
            {
                CandidateId = candidateId,
                CandidateEmploymentDetailsId = previousEmploymentEntity.CandidateEmploymentDetailsId,
                OrganizationName = previousEmploymentEntity.OrganizationName,
                OrganizationLocation = previousEmploymentEntity.OrganizationLocation,
                Designation = previousEmploymentEntity.Designation,
                EmployeeCode = previousEmploymentEntity.EmployeeCode,
                HumanResourceName = previousEmploymentEntity.HumanResourceName,
                HumanResourceContact = previousEmploymentEntity.HumanResourceContact,
                HumanResourceMail = previousEmploymentEntity.HumanResourceMail,
                HumanResourceDesignation = previousEmploymentEntity.HumanResourceDesignation,
                EmploymentStartDate = previousEmploymentEntity.EmploymentStartDate,
                EmploymentEndDate = previousEmploymentEntity.EmploymentEndDate,
                AnnualCompensation = previousEmploymentEntity.AnnualCompensation,
                ReasonToLeave = previousEmploymentEntity.ReasonForLeaving,
                AgencyName = previousEmploymentEntity.AgencyName,
                SeparationType = previousEmploymentEntity.SeparationType,
                MobileNumberPrefix = previousEmploymentEntity.MobileNumberPrefix,
                MobileNumber = previousEmploymentEntity.MobileNumber,
                Manager = previousEmploymentEntity.Manager
            };
        }

        public string GetCandidatePIFormUrl(ref NewCandidate model)
        {
            int linkDuration = Int32.Parse(ConfigurationManager.AppSettings["PIFormLinkValidDays"].ToString());
            NewCandidate datamodel = CandidateRepository.CheckPIFormLinkExists(model.EmailAddress);
            if (datamodel != null && !string.IsNullOrWhiteSpace(datamodel.UniqueId))
            {
                //Existing 
                model.State = 1;
                model.UniqueId = datamodel.UniqueId;
                model.ExpiryDate = datamodel.ExpiryDate;
            }
            else
            {
                //Create new
                model.State = 2;
                model.UniqueId = Guid.NewGuid().ToString().ToUpper();
                model.Status = Enums.Statuses.Created.ToString();
                model.CreatedDate = DateTime.Now;
                model.ExpiryDate = DateTime.Now.AddDays(linkDuration);
                CandidateRepository.CreatePIFormLink(model);
            }

            string message = string.Empty;
            switch (model.State)
            {
                case 0:
                    message = "Error creating the PI Form Link. Please get in touch with Admin.";
                    break;
                case 1:
                    message = "Existing active PI Link is available and will expire by " + model.ExpiryDate.ToShortDateString();
                    break;
                case 2:
                    message = "Success! The above PI Link will be active till " + model.ExpiryDate.ToShortDateString();
                    break;
                default:
                    message = "Error creating the PI Form Link. Please get in touch with Admin.";
                    break;
            }
            return message;
        }

        public List<NewCandidateDetail> GetCandidateSearchList(CandidateFilterData filterData)
        {
            return CandidateRepository.GetCandidateSearchList(filterData);
        }

        #endregion

        public List<Account> GetAccountList()
        {
            return CandidateRepository.GetAccountList();
        }

        public AccountMenu GetMenuItems(int candidateAdminId)
        {
            return CandidateRepository.GetMenuItems(candidateAdminId);
        }
        //public CandidateDocumentsEntity GetCandidateDocumentEntity(int candidateId)
        //{
        //    if (candidateId == 0)
        //    {
        //        return new CandidateDocumentsEntity();
        //    }
        //    else
        //    {                
        //        Candidate candidate = CandidateRepository.GetCandidate(candidateId);

        //        CandidateDocumentsEntity candidateDocuments = new CandidateDocumentsEntity();
        //        candidateDocuments.FirstName = candidate.FirstName;
        //        candidateDocuments.LastName = candidate.LastName;
        //        return candidateDocuments;
        //    }
        //}

        public CandidateDocumentsEntity GetCandidateDocumentEntity(int candidateAdminId)
        {
            if (candidateAdminId == 0)
            {
                return new CandidateDocumentsEntity();
            }
            else
            {
                CandidateAdmin candidateAdmin = CandidateRepository.GetCandidateAdminByCandidateAdmin(candidateAdminId);
                //Candidate candidate = CandidateRepository.GetCandidate(candidateId);
                CandidateDocuments candidateDocument = CandidateRepository.GetDocumentInfonavit(candidateAdminId);

                CandidateDocumentsEntity candidateDocuments = new CandidateDocumentsEntity();
                candidateDocuments.Name = candidateAdmin.CandidateName;
                candidateDocuments.EmployeeTypeId = candidateAdmin.EmployeeTypeId;
                var isBGV = CandidateRepository.IsBGV(candidateAdminId);
                candidateDocuments.pifSectionsApproveRejectState = CandidateRepository.GetPifSectionsApproveRejectState(candidateAdminId, isBGV);
                candidateDocuments.Infonavit = candidateDocument.Infonavit;
                candidateDocuments.VisaForm = candidateDocument.Visa;
                candidateDocuments.StateTax = candidateDocument.StateTaxForm;
                candidateDocuments.W4 = candidateDocument.W_4;
                candidateDocuments.Directdeposit = candidateDocument.DirectDepositForm;
                candidateDocuments.I94 = candidateDocument.I_94;
                candidateDocuments.Voided = candidateDocument.VoidedCheque;
                candidateDocuments.ssn = candidateDocument.ssn;
                candidateDocuments.CandidateType = candidateDocument.CandidateType;
                //candidateDocuments.LastName = candidate.LastName;
                return candidateDocuments;
            }
        }

        public int InsertToEmpMaster(CandidateViewModel details, int candidateId, string location, string empType, string empPrefix)
        {
            candidateId = CandidateRepository.InsertCandidateDetailsToEmpMaster(details, location, empType, empPrefix);
            return candidateId;

        }

        public List<PIFValidationMessages> GetCandidatePIFTabValidations(int candidateAdminId)
        {
            var candidateTabs = CandidateRepository.GetCandidatePIFTabValidations(candidateAdminId);
            return candidateTabs;
        }
        public List<PIFValidationMessagesUSA> GetCandidatePIFTabValidationsUSA(int candidateAdminId)
        {
            var candidateTab = CandidateRepository.GetCandidatePIFTabValidationsUSA(candidateAdminId);
            return candidateTab;
        }
        //CandidateService.SaveDocumentInfo(candidateId,documentDetails.FirstName,documentDetails.LastName,dbList);
        public bool SaveDocumentInfo(int candidateId, string name, string[] item, int MidwayDocumentDetailsId)
        {
            return CandidateRepository.SaveDocumentInfo(candidateId, name, item, MidwayDocumentDetailsId);
        }

        public bool DeleteDocumentInfo(int candidateId, string filepath, string filename)
        {
            return CandidateRepository.DeleteDocumentInfo(candidateId, filepath, filename);
        }


        public List<CandidateDocuments> GetDocumentInfo(int candidateId)
        {
            return CandidateRepository.GetDocumentInfo(candidateId);
        }
        public List<CandidateDocuments> GetDocumentInfo(int candidateId,int MidwayDocumentDetailsId)
        {
            return CandidateRepository.GetDocumentInfo(candidateId, MidwayDocumentDetailsId);
        }
        public List<State> GetStateList()
        {
            return CandidateRepository.GetStateList();
        }
        public List<EducationMaster> GetEducationList()
        {
            return CandidateRepository.GetEducationList();
        }

        public int ValidateCanidateEmploymentDates(int candidateId, int previousEmployementId, DateTime startDate, DateTime? endDate)
        {
            return CandidateRepository.ValidateCanidateEmploymentDates(candidateId, previousEmployementId, startDate, endDate);
        }

        public bool IsBGV(int candidateAdminId)
        {
            return CandidateRepository.IsBGV(candidateAdminId);
        }

        public PifSectionsApproveRejectState GetPifSectionsApproveRejectState(int candidateAdminId,bool isBGV)
        {
            return CandidateRepository.GetPifSectionsApproveRejectState(candidateAdminId,isBGV);
        }
        public bool GetResignationLetterUploaded(int candidateId)
        {
            return CandidateRepository.GetResignationLetterUploaded(candidateId);
        }
        public CandidateAdmin GetCandidateLocation(int candidateAdminId)
        {
            Logger.Info("CandidateService : GetCandidateLocation method CandidateRepository.GetCandidateLocation");
            return CandidateRepository.GetCandidateLocation(candidateAdminId);
        }
        public List<Candidate> GetNationalIdentifierList(string country)
        {
            Logger.Info("CandidateService : GetNationalIdentifierList method CandidateRepository.GetNationalIdentifierList");
            return CandidateRepository.GetNationalIdentifierList(country);
        }
        public List<Candidate> GetEthinicityList()
        {
            Logger.Info("CandidateService : GetEthinicityList method CandidateRepository.GetEthinicityList");
            return CandidateRepository.GetEthinicityList();
        }
        public List<CandidateEducationDetails> GetHighestDegreeList()
        {
            Logger.Info("CandidateService : GetHighestDegreeList method CandidateRepository.GetHighestDegreeList");
            return CandidateRepository.GetHighestDegreeList();
        }
    }
}
