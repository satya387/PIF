using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ARC.PIForm.Model.Entities
{

    public class CandidateAdmin
    {
        public int CandidateAdminId { get; set; }
        public string CandidateName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CandidateEmail { get; set; }
        public Guid UniqueKey { get; set; }
        public string EmployeeType { get; set; }
        public bool IsLocked { get; set; }
        public bool IsFinalized { get; set; }
        public int EmployeeTypeId { get; set; }
        public int AccountId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string SubmittedLocation { get; set; }
        public string RejectedReason { get; set; }
        public string Comments { get; set; }
        public string CommentType { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsBGV { get; set; }
        public string BGVStatus { get; set; }
        public string Location { get; set; }

    }

    public class CanidateTabs
    {
        public int CandidateAdminId { get; set; }
        public int TabId { get; set; }
        public string Tab { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string Url { get; set; }
        public string ImageUrl { get; set; }
        public bool IsSaved { get; set; }
    }

    public class CandidateBase
    {
        public int CandidateId { get; set; }
        public int CandidateAdminId { get; set; }
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string PlaceOfBirth { get; set; }
        public string Qualification { get; set; }
        public string WorkExperience { get; set; }
        public string PanCardNumber { get; set; }
        public string AadharCardNumber { get; set; }
        public string PassportNumber { get; set; }
        public string BloodGroup { get; set; }
       public bool IsDisabled { get; set; }
        public string Location { get; set; }
        public string PreferredName { get; set; }
        public string HighestQualification { get; set; }
        public string Citizenship { get; set; }
        public string WorkerPermit { get; set; }
        public string BankAccountName { get; set; }
        public string BankAccountNumber { get; set; }
        public string Certifications { get; set; }
        public string PreviousExperience { get; set; }
        public string Pronouns { get; set; }
        public string StatusinCanada { get; set; }
        public int Infonavit { get; set; }

        public int Visa { get; set; }

        public int I_94 { get; set; }

        public int W_4 { get; set; }

        public int StateTaxForm { get; set; }

        public int DirectDepositForm { get; set; }

        public int VoidedCheque { get; set; }

        public string CandidateType { get; set; }

        public int ssn { get; set; }

        public string Nationality_Phi { get; set; }
        public string SSN_Phi { get; set; }
        public string SocialSecuritySystem { get; set; }
        public string PhilhealthNumber { get; set; }
        public string Pag_ibigNumber { get; set; }
        public string TaxIdentificationNumber { get; set; }
    }

    public class Candidate : CandidateBase
    {
        public string MaritalStatus { get; set; }
        public string BloodGroup { get; set; }
        public DateTime? Anniversary { get; set; }
        public string UanNumber { get; set; }
        public DateTime? PassportExpiry { get; set; }
        public string PassportIssuePlace { get; set; }
        public string Ethinicity { get; set; }
        public string National_identifier_Type { get; set; }
        public string NationalIdentifierNumber { get; set; }
 
    }

    public class CandidateSPC : CandidateBase
    {
        public CandidateSPC()
        {
            ContactInfo = new CandidateContact();
            AddressInfo = new CandidateAddress();
        }
        public CandidateContact ContactInfo { get; set; }
        public CandidateAddress AddressInfo { get; set; }
    }

    public class CandidateContact
    {
        public int CandidateContactId { get; set; }
        public int CandidateId { get; set; }
        public string EmailAddress { get; set; }
        public string MobileNumberPrefix { get; set; }
        public string MobileNumber { get; set; }
        public string LandlineContactNumber { get; set; }
        public string EmergencyContactNumber { get; set; }
        public string EmergencyNumberPrefix { get; set; }
        public bool IsDisabled { get; set; }
        public string Fiscalcode { get; set; }

        public int Shipment { get; set; }

        public string EmergencyName { get; set; }

        public string Relationship { get; set; }
        public string EmergencyContactAddress { get; set; }
    }

    public class CandidateAddress
    {
        public int CandidateAddressId { get; set; }
        public int CandidateId { get; set; }
        public string AddressType { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public string Country { get; set; }
        public string Landmark { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public bool IsDisabled { get; set; }
        public string County { get; set; }

    }

    public class CandidateDependents
    {
        public int CandidateDependentId { get; set; }
        public int CandidateId { get; set; }
        public string FatherName { get; set; }
        public DateTime? FatherBirthDate { get; set; }
        public string MotherName { get; set; }
        public DateTime? MotherBirthDate { get; set; }
        public string SpouseName { get; set; }
        public string SpouseGender { get; set; }
        public DateTime? SpouseBirthDate { get; set; }
        public string FirstChildName { get; set; }
        public string FirstChildGender { get; set; }
        public DateTime? FirstChildBirthDate { get; set; }
        public string SecondChildName { get; set; }
        public string SecondChildGender { get; set; }
        public DateTime? SecondChildBirthDate { get; set; }

    }

    public class CandidateVisa
    {
        public int CandidateId { get; set; }
        public string VisaType { get; set; }
        public string Place { get; set; }
        public DateTime? Expiry { get; set; }
    }

    public class CandidateEducationDetails
    {
        public int CandidateEducationDetailsId { get; set; }
        public int CandidateId { get; set; }
        public string UniversityName { get; set; }
        public string UniversityAddress { get; set; }
        public string UniversityContactNumber { get; set; }
        public string RegistrationNumber { get; set; }
        public string Course { get; set; }
        public string OtherCourse { get; set; }
        public string Specialization { get; set; }
        public string CollegeName { get; set; }
        public string CollegeAddress { get; set; }
        public string CollegeContact { get; set; }
        public string CourseStartDate { get; set; }
        public string CourseEndDate { get; set; }
        public string FileNamePath { get; set; }
        public string EducationCategory { get; set; }
        public bool IsDisabled { get; set; }
    }

    public class CandidateTrainings
    {
        public int CandidateTrainingsId { get; set; }
        public int CandidateId { get; set; }
        public string InstituteName { get; set; }
        public string Trainings { get; set; }
        public string Institute { get; set; }
        public string TrainingStartDate { get; set; }
        public string TrainingEndDate { get; set; }
        public string Certifications { get; set; }
        public bool IsDisabled { get; set; }

    }

    public class CandidateEmploymentDetails
    {
        public int CandidateEmploymentDetailsId { get; set; }
        public int CandidateId { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationLocation { get; set; }
        public string Designation { get; set; }
        public string EmployeeCode { get; set; }
        public string HumanResourceName { get; set; }
        public string HumanResourceDesignation { get; set; }
        public string HumanResourceContact { get; set; }
        public string HumanResourceMail { get; set; }
        public string EmploymentStartDate { get; set; }
        public string EmploymentEndDate { get; set; }
        public decimal? AnnualCompensation { get; set; }
        public string ReasonToLeave { get; set; }
        public int WorkExperience { get; set; }
        public bool IsDisabled { get; set; }
        public string AgencyName { get; set; }

        public string SeparationType { get; set; }

        public string MobileNumberPrefix { get; set; }
        public string MobileNumber { get; set; }
        public string Manager { get; set; }
    }

    public class CandidateEmoluments
    {
        public int CandidateEmolumentsId { get; set; }
        public int CandidateId { get; set; }
        public decimal Basic { get; set; }
        public decimal HRA { get; set; }
        public decimal Allowances { get; set; }
        public decimal FixedOthers { get; set; }
        public decimal Medical { get; set; }
        public decimal Food { get; set; }
        public decimal LTA { get; set; }
        public decimal VariableOthers { get; set; }
        public decimal PF { get; set; }
        public decimal MonthlyGross { get; set; }
        public decimal AnnualGross { get; set; }
    }

    public class CandidateReferences
    {
        public int? CandidateReferencesId { get; set; }
        public int CandidateId { get; set; }
        public int ReferenceTypeId { get; set; }
        public string Name { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Designation { get; set; }
        public string Organization { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string AlternateNumber { get; set; }
        public string Guid { get; set; }
        public List<string> PreviousOrganization { get; set; }

    }

    public class CandidateDocuments
    {
        //public int? CandidateDocumentsId { get; set; }
        public int CandidateAdminId { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public int Infonavit { get; set; }
        //public int FileTypeId { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public int MidwayDocumentDetailsId { get; set; }
        //public string DocumentTypeId { get; set; }

        public int Visa { get; set; }

        public int I_94 { get; set; }

        public int W_4 { get; set; }

        public int StateTaxForm { get; set; }

        public int DirectDepositForm { get; set; }

        public int VoidedCheque { get; set; }

        public string CandidateType { get; set; }

        public int ssn { get; set; }
    }

    public class CandidateAdditionalDetails
    {
        public int CandidateAddtionalDetailsId { get; set; }
        public int CandidateId { get; set; }
        public int VisaDenial { get; set; }
        public string VisaDenialDetails { get; set; }
        public int OverseasAssignment { get; set; }
        public string OverseasAssignmentDetails { get; set; }
        public int EmidsFriendsRelatives { get; set; }
        public string EmidsFriendsRelativesDetails { get; set; }
        public int Illness { get; set; }
        public string IllnessDetails { get; set; }
        public int Prosecution { get; set; }
        public string ProsecutionDetails { get; set; }
        public bool OtherEmployerCommittment { get; set; }
        public string OtherEmployerCommittmentDetails { get; set; }
        public int TravelAbroad { get; set; }
        public string TravelAbroadDetails { get; set; }
        public string TravelAbroadDuration { get; set; }
    }

    public class CandidateFilterData
    {
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Status { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class NewCandidateDetail
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateEmail { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; }
        public int TotalCount { get; set; }
    }

    public class Account
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class AccountMenu
    {
        public int AccountId { get; set; }
        public bool DisplayEducationTab { get; set; }
        public bool DisplayEmploymentTab { get; set; }
        public int NoOfEmployment { get; set; }
        public bool DisplayReferenceTab { get; set; }
        public int NoOfReference { get; set; }
        public bool DisplayAddressButton { get; set; }
        public int NumberOfAddresses { get; set; }
    }

    public class PIFValidationMessages
    {
        public int TabId { get; set; }
        public string Tab { get; set; }
        public string TabMessage { get; set; }
    }
    public class PIFValidationMessagesUSA
    {
        public int TabId { get; set; }
        public string Tab { get; set; }
        public string TabMessage { get; set; }
    }
    public class CandidatePifComment
    {
        public int ID { get; set; }
        public int CandidateAdminId { get; set; }
        public string Comments { get; set; }
        public string CandidateStatus { get; set; }
        public bool IsActive { get; set; }
        public string ApprovedDate { get; set; }
        public string EditedBy { get; set; }
    }
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class EducationMaster
    {
        public int Id { get; set; }
        public string Education { get; set; }
        public string EducationCategory { get; set; }
    }

    public class PifSectionsApproveRejectState
    {
        public bool PersonalInformation { get; set; }
        public bool FamilyDetails       { get; set; }
        public bool PassportDetails     { get; set; }
        public bool VisaDetails         { get; set; }
        public bool ContactInformation  { get; set; }
        public bool CurrentAddress      { get; set; }
        public bool PermanentAddress    { get; set; }
        public bool OtherAddress        { get; set; }
        public bool ShipmentAddress { get; set; }
        public bool Referencess         { get; set; }
        public bool AdditionalDetails   { get; set; }
        public bool OtherDocuments      { get; set; }
        public bool IsBGV               { get; set; }
        public int Shipment { get; set; }
    }
    public class FileRequest
    {
        public string SubFolderName { get; set; } // e.g. “MyFile”,"22"
        public string FileName { get; set; } // optional (for download single file)
        public string RootFolderName { get; set; } // e.g. "EscalationAlertQA" 
        public string SiteName { get; set; } // e.g. "EscalationAlertQA" 
    }
}
