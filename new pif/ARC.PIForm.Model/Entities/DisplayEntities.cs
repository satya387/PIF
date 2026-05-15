using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Linq;
using System.Xml.Linq;
//using System.Web.Mvc;
using ARC.PIForm.Model.Helpers;
namespace ARC.PIForm.Model.Entities
{

    public class PersonalInformationEntity
    {
        public int CandidateId { get; set; }
        [StringLength(50)]
        [Required(ErrorMessage = "Prefix is mandatory")]
        public string Prefix { get; set; }

        [Required(ErrorMessage = "First name is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression(@"^[a-zA-Z .]*$", ErrorMessage = "The first name must be alphabets or special character(.)")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Middle name is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression(@"^[a-zA-Z .]*$", ErrorMessage = "The middle name must be alphabets or special character(.)")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Last name is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression(@"^[a-zA-Z .]*$", ErrorMessage = "The last name must be alphabets or special character(.)")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of birth is mandatory")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:mm/dd/yyyy}", ApplyFormatInEditMode = true)]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? BirthDate { get; set; }

        //Mega Drive
        //[Required(ErrorMessage = "Place of Birth is mandatory")]
        [StringLength(200, ErrorMessage = "Must be less than or equal to 200 characters")]
        [RegularExpression("^[a-zA-Z ]*$", ErrorMessage = "Must be alphabets only")]
        public string PlaceOfBirth { get; set; }

        [Required(ErrorMessage = "Gender(Gender Identity) is mandatory")]
        public string Gender { get; set; }

        //Mega Drive
        [Required(ErrorMessage = "Marital status is mandatory")]
        public string MaritalStatus { get; set; }

        [Required(ErrorMessage = "Blood group is mandatory")]
        [StringLength(10, ErrorMessage = "Must be less than or equal to 10 characters")]
        public string BloodGroup { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? AnniversaryDate { get; set; }

        [Required(ErrorMessage = "Qualification is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        public string Qualification { get; set; }

        //[Required(ErrorMessage = "Previous work experience is mandatory")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Experience must be a number")]
        public string WorkExperience { get; set; }

        [StringLength(10, ErrorMessage = "Must be 10 characters long", MinimumLength = 10)]
        [Required(ErrorMessage = "Pan card number is required")]
        [RegularExpression("^([a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1})$", ErrorMessage = "Enter valid Pan Number")]
        public string PanCardNumber { get; set; }

        [StringLength(12, ErrorMessage = "Must be 12 characters long", MinimumLength = 12)]
        [Required(ErrorMessage = "Aadhaar card number is required")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Must be numerics only")]
        public string AadharCardNumber { get; set; }

        [StringLength(12, ErrorMessage = "Must be 12 characters long", MinimumLength = 12)]
        [Required(ErrorMessage = "UAN number is required")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Must be numerics only")]
        public string UanNumber { get; set; }

        [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "Must be alphanumerics only")]
        [StringLength(8, ErrorMessage = "Must be less than or equal to 8 characters")]
        public string PassportNumber { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{2,4}", ErrorMessage = "Enter valid date")]
        public DateTime? PassportExpiry { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string PassportIssuePlace { get; set; }

        //Mega Drive
        [Required(ErrorMessage = "Father's name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The father name must be alphabets or special character(.)")]
        public string FatherName { get; set; }

        //Mega Drive
        [Required(ErrorMessage = "Father's date of birth is mandatory")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? FatherBirthDate { get; set; }

        //Mega Drive
        [Required(ErrorMessage = "Mother's name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The mother name must be alphabets or special character(.)")]
        public string MotherName { get; set; }

        //Mega Drive
        [Required(ErrorMessage = "Mother's date of birth is mandatory")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? MotherBirthDate { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The Spouse name must be alphabets or special character(.)")]
        [Required(ErrorMessage = "mandatory")]
        public string SpouseName { get; set; }

        [Required(ErrorMessage = "mandatory")]
        public string SpouseGender { get; set; }
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        [Required(ErrorMessage = "mandatory")]
        public DateTime? SpouseBirthDate { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The first child name must be alphabets or special character(.)")]
        public string FirstChildName { get; set; }
        public string FirstChildGender { get; set; }
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? FirstChildBirthDate { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The second child name must be alphabets or special character(.)")]
        public string SecondChildName { get; set; }
        public string SecondChildGender { get; set; }
        [RegularExpression(@"\d{1,2}/\d{1,2}/\d{2,4}", ErrorMessage = "Enter valid date")]
        public DateTime? SecondChildBirthDate { get; set; }

        public List<CandidateVisaEntity> VisaDetails { get; set; }

        [Required(ErrorMessage = "Location is mandatory")]
        public string EmpCreateLocation { get; set; }
        [Required(ErrorMessage = "Employee Type is mandatory")]
        public string EmpCreateType { get; set; }

        public string OtherQualification { get; set; }

        public bool PersonalInformation { get; set; }
        public bool FamilyDetails { get; set; }
        public bool PassportDetails { get; set; }
        public bool VisaDetailss { get; set; }

        public bool IsBGV { get; set; }

        [Display(Name = "Upload photo id proof")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload photo id proof")]
        public HttpPostedFileBase[] PhotoIdFiles { get; set; }
        public List<CandidateDocuments> PhotoIdFileList { get; set; }

        public bool CurrentPhotoId { get; set; }

        public bool IsDisabled { get; set; }


        public HttpPostedFileBase[] Photo { get; set; }
        public List<CandidateDocuments> PhotoList { get; set; }
        
        public string PreferredName { get; set; }

        [Required(ErrorMessage = "National Identifier Type(Identification Document) is mandatory")]
        public string National_identifier_Type { get; set; }

        
        public string NationalIdentifierNumber { get; set; }

        [Required(ErrorMessage = "Ethinicity/Race is mandatory")]
        public string Ethinicity { get; set; }
        [Required(ErrorMessage = "HighestQualification is mandatory")]
        public string HighestQualification { get; set; }
        [Required(ErrorMessage = "Citizenship is mandatory")]
        public string Citizenship { get; set; }

        [Required(ErrorMessage = "Work Permit is mandatory")]
        public string WorkerPermit { get; set; }
        public string BankAccountName { get; set; }
        public string BankAccountNumber { get; set; }

        [Required(ErrorMessage = "Certifications is mandatory")]
        public string Certifications { get; set; }

        [Required(ErrorMessage = "Previous Experience is mandatory")]
        public string PreviousExperience { get; set; }
        [Required(ErrorMessage = "Pronouns is mandatory")]
        public string Pronouns { get; set; }
        [Required(ErrorMessage = "Status in Canada is mandatory")]
        public string StatusinCanada { get; set; }
        public string Nationality_Phi { get; set; }
        public string SSN_Phi { get; set; }
        public string SocialSecuritySystem { get; set; }
        public string PhilhealthNumber { get; set; }
        public string Pag_ibigNumber { get; set; }
        public string TaxIdentificationNumber { get; set; }
    }

    public class SPCPersonalInformationEntity
    {
        public int CandidateId { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage = "Prefix is mandatory")]
        public string Prefix { get; set; }

        [Required(ErrorMessage = "First name is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The first name must be alphabets or special character(.)")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The middle name must be alphabets or special character(.)")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Last name is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression("^[a-zA-Z .]*$", ErrorMessage = "The last name must be alphabets or special character(.)")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of birth is mandatory")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Gender is mandatory")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Blood group is mandatory")]
        public string BloodGroup { get; set; }

        //mega drive
        [Required(ErrorMessage = "Qualification is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        public string Qualification { get; set; }

        //mega drive
        [Required(ErrorMessage = "Previous work experience is mandatory")]
        [StringLength(4, ErrorMessage = "Must be less than or equal to 4 characters")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Must be numerics only")]
        public string WorkExperience { get; set; }

        [StringLength(10, ErrorMessage = "Must be 10 characters long", MinimumLength = 10)]
        //[Required(ErrorMessage = "Pan card number is required")]
        [RegularExpression("^([a-zA-Z]{5}[0-9]{4}[a-zA-Z]{1})$", ErrorMessage = "Enter valid Pan Number")]
        public string PanCardNumber { get; set; }

        [StringLength(12, ErrorMessage = "Must be 12 characters long", MinimumLength = 12)]
        //[Required(ErrorMessage = "Aadhar card number is required")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Must be numerics only")]
        public string AadharCardNumber { get; set; }

        [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "Must be alphanumerics only")]
        [StringLength(8, ErrorMessage = "Must be less than or equal to 8 characters")]
        public string PassportNumber { get; set; }

        [Required(ErrorMessage = "Email address is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email address is not in correct format")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Email address is not in correct format")]
        public string EmailAddress { get; set; }

        public string MobileNumberPrefix { get; set; }
        public string EmergencyNumberPrefix { get; set; }

        [Required(ErrorMessage = "Mobile Number is mandatory")]
        [StringLength(10, ErrorMessage = "Must be 10 digits characters long", MinimumLength = 10)]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Mobile Number allows only numerics")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Emergency contact is mandatory")]
        [StringLength(10, ErrorMessage = "Must be 10 digits characters long", MinimumLength = 10)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Emergency contact allows only numerics and special characters: +-()")]
        [NotEqual("MobileNumber", ErrorMessage = "The Mobile & Emergency contact Number cannot be the same")]
        public string EmergencyContact { get; set; }

        [Required]
        public CandidateAddressEntity CurrentAddress { get; set; }

        public string OtherQualification { get; set; }

        public bool PersonalInformation { get; set; }
        public bool ContactInformation { get; set; }
        public bool CurrentAddresss { get; set; }
        public bool IsBGV { get; set; }
    }

    public class ContactInfoEntity
    {
        public int CandidateContactId { get; set; }

        [Required(ErrorMessage = "Email address is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email address is not in correct format")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Email address is not in correct format")]
        public string EmailAddress { get; set; }

        public string MobileNumberPrefix { get; set; }
        public string EmergencyNumberPrefix { get; set; }

        [Required(ErrorMessage = "Mobile Number is mandatory")]
        [StringLength(10, ErrorMessage = "Must be 10 digits long", MinimumLength = 10)]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Mobile Number allows only numerics")]
        public string MobileNumber { get; set; }

        [StringLength(15, ErrorMessage = "Must be between {2} and {1} characters long.", MinimumLength = 6)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Landline Number allows only numerics and special characters: +-()")]
        public string LandlineContact { get; set; }


        [Required(ErrorMessage = "Emergency contact is mandatory")]
        [StringLength(10, ErrorMessage = "Must be 10 digits characters long", MinimumLength = 10)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Emergency contact allows only numerics and special characters: +-()")]
        public string EmergencyContact { get; set; }

        [Required(ErrorMessage = "Name is mandatory")]
        public string EmergencyName { get; set; }

        [Required(ErrorMessage = "Relationship is mandatory")]
        public string Relationship { get; set; }

        [Display(Name = "Address proof (Rental agreement/ PG rent receipt/Telephone/Broadband/Gas bill)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] RAFiles { get; set; }
        public List<CandidateDocuments> RAFileList { get; set; }

        [Display(Name = "Electricity Bill")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] EBFiles { get; set; }
        public List<CandidateDocuments> EBFileList { get; set; }

        [Required(ErrorMessage = "Permanent Address Document is mandatory")]
        [Display(Name = "Permanent Address (Any govt. ID proof)")]
        //[FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] PermanentAddressFiles { get; set; }
        public List<CandidateDocuments> PermanentAddressFileList { get; set; }

        public CandidateAddressEntity CurrentAddress { get; set; }

        public CandidateAddressEntity PermanentAddress { get; set; }

        public CandidateAddressEntity ShipmentAddress { get; set; }

        public List<CandidateOtherAddressEntity> OtherAddresses { get; set; }

        public bool ContactInformation { get; set; }
        public bool CurrentAddresss { get; set; }
        public bool PermanentAddresss { get; set; }
        public bool OtherAddresss { get; set; }
        public bool ShipmentAddresss { get; set; }
        public bool IsBGV { get; set; }
        public bool IsDisabled { get; set; }
        public string Fiscalcode { get; set; }
        public int Shipment { get; set; }
        public string EmergencyContactAddress { get; set; }
    }
    public class CandidateAddressEntity
    {
        public Nullable<int> CandidateAddressId { get; set; }
        [Required(ErrorMessage = "Address is mandatory")]
        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; }

        [Required(ErrorMessage = "City/Town is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string State { get; set; }

        [Required(ErrorMessage = "Country is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Pincode(postal code or Zip code) is mandatory")]
        [StringLength(7, ErrorMessage = "Must be less than or equal to 10 characters")]
        public string PinCode { get; set; }

        [Required(ErrorMessage = "Landmark is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Landmark { get; set; }

        public string County { get; set; }


        [Required(ErrorMessage = "From date is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 30 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string FromDate { get; set; }


        [StringLength(50, ErrorMessage = "Must be less than or equal to 30 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string ToDate { get; set; }
        public bool IsDisabled { get; set; }

    }

    public class CandidateOtherAddressEntity
    {
        [Required(ErrorMessage = "Address is mandatory")]
        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City/Town is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string State { get; set; }

        [Required(ErrorMessage = "Country is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Pincode is mandatory")]
        [StringLength(10, ErrorMessage = "Must be less than or equal to 10 characters")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Must be numerics only")]
        public string PinCode { get; set; }

        //[Required(ErrorMessage = "Landmark is required")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Landmark { get; set; }


        [Required(ErrorMessage = "From date is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 30 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string FromDate { get; set; }

        [Required(ErrorMessage = "To date is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 30 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string ToDate { get; set; }
    }

    public class EducationalDetailsEntity
    {
        public List<EducationEntity> EducationEntities { get; set; }
        public List<TrainingsEntity> Trainings { get; set; }
    }
    public class PreviousEmploymentDetails
    {
        public List<PreviousEmploymentEntity> PreviousEmployments { get; set; }
        public List<ManagerReferenceDetails> ManagerReferences { get; set; }
    }

    public class ReferenceDetails
    {
        public References Reference1 { get; set; }
        public References Reference2 { get; set; }
        public References Reference3 { get; set; }
    }

    public class EducationEntity
    {
        public int CandidateEducationDetailsId { get; set; }
        [Required(ErrorMessage = "University/Board name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string UniversityName { get; set; }

        [Required(ErrorMessage = "Address of University/Board is mandatory")]
        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        public string UniversityAddress { get; set; }

        [Required(ErrorMessage = "Contact Number  is mandatory")]
        [StringLength(15, ErrorMessage = "Must be between {2} and {1} characters long.", MinimumLength = 6)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Contact Number allows only numerics and special characters: +-()")]
        public string UniversityContactNumber { get; set; }

        [Required(ErrorMessage = "Registration Number is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression("^[a-z|A-Z|0-9]*$", ErrorMessage = "Must be alpha numerics only")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Course/Degree/Diploma obtained is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Course { get; set; }

        public string OtherCourse { get; set; }

        [Required(ErrorMessage = "Specialization is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "College name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string CollegeName { get; set; }

        [Required(ErrorMessage = "College address is mandatory")]
        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        public string CollegeAddress { get; set; }

        [Required(ErrorMessage = "Contact Number is mandatory")]
        [StringLength(15, ErrorMessage = "Must be between {2} and {1} characters long.", MinimumLength = 6)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Contact Number allows only numerics and special characters: +-()")]
        public string CollegeContact { get; set; }

        [Required(ErrorMessage = "Course From date is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string CourseStartDate { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string CourseEndDate { get; set; }
        public string EducationCategory { get; set; }

        //[Display(Name = "10th Marks card and Certificate")]
        //[FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        //[Required(ErrorMessage = "Please upload marks cards")]
        public HttpPostedFileBase[] Tenth { get; set; }
        public List<CandidateDocuments> TenthFileList { get; set; }

        //[Display(Name = "Copy of Photo ID receipt")]
        //[FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        //[Required(ErrorMessage = "Please upload Certificate")]
        public HttpPostedFileBase[] CertificateEducationFiles { get; set; }
        public List<CandidateDocuments> CertificateEducationFileList { get; set; }
        public bool IsDisabled { get; set; }
    }

    public class TrainingsEntity
    {
        public int CandidateTrainingId { get; set; }

        [Required(ErrorMessage = "Institute/Organization Name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string InstituteName { get; set; }

        [Required(ErrorMessage = "Training name is mandatory")]
        [StringLength(150, ErrorMessage = "Must be less than or equal to 150 characters")]
        public string TrainingsAttended { get; set; }

        [Required(ErrorMessage = "Institute/Organization location is mandatory")]
        [StringLength(150, ErrorMessage = "Must be less than or equal to 150 characters")]
        public string Institute { get; set; }

        [Required(ErrorMessage = "Training from date is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string TrainingFromDate { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string TrainingToDate { get; set; }

        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        public string Certifications { get; set; }
        public bool IsDisabled { get; set; }

    }

    public class PreviousEmploymentEntity
    {
        public int CandidateEmploymentDetailsId { get; set; }
        public int EmployeeTypeId { get; set; }

        [Required(ErrorMessage = "Organization name  is mandatory")]
        [StringLength(150, ErrorMessage = "Must be less than or equal to 150 characters")]
        public string OrganizationName { get; set; }

        [Required(ErrorMessage = "Organization location  is mandatory")]
        [StringLength(150, ErrorMessage = "Must be less than or equal to 150 characters")]
        public string OrganizationLocation { get; set; }

        [Required(ErrorMessage = "Last Held Designation is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Employee code is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 50 characters")]
        public string EmployeeCode { get; set; }

        [Required(ErrorMessage = "HR name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string HumanResourceName { get; set; }

        [Required(ErrorMessage = "HR Designation is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string HumanResourceDesignation { get; set; }

        //[Required(ErrorMessage = "Company Board Line is mandatory")]
        //[StringLength(15, ErrorMessage = "Must be between {2} and {1} characters long", MinimumLength = 6)]
        //[RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Contact Number allows only numerics and special characters: +-()")]
        public string HumanResourceContact { get; set; }

        [Required(ErrorMessage = "HR Mail Id is mandatory")]
        [StringLength(50, ErrorMessage = "Must be less than or equal to 100 characters ")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Email address is not in correct format")]
        public string HumanResourceMail { get; set; }

        [Required(ErrorMessage = "Employment From date is mandatory")]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string EmploymentStartDate { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string EmploymentEndDate { get; set; }

        // [Required(ErrorMessage = "CTC is mandatory")]
        //[RegularExpression("^[0-9]*$", ErrorMessage = "CTC must be a number")]
        public decimal? AnnualCompensation { get; set; }

        //[Required(ErrorMessage = "Reason for leaving is mandatory")]
        [StringLength(1000, ErrorMessage = "Must be less than or equal to 1000 characters")]
        //[RegularExpression(@"[a-zA-Z .,'()]*$", ErrorMessage = "Only alphabets .,'() are allowed")]
        public string ReasonForLeaving { get; set; }

        [Display(Name = "Offer Letter")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] OfferLetter { get; set; }
        public List<CandidateDocuments> OfferLetterFileList { get; set; }

        [Display(Name = "Appointment Letter(By default last two Employer)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        //[Required(ErrorMessage = "Please upload Offer Letter/ Appointment letter")]
        public HttpPostedFileBase[] ApointmentLetter { get; set; }
        public List<CandidateDocuments> ApointmentLetterFileList { get; set; }

        [Display(Name = "Relieving Letter(All previous Organizations)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] RelievingLetter { get; set; }
        public List<CandidateDocuments> RelievingLetterFileList { get; set; }

        [Display(Name = "Resignation Acceptance Letter")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Resignation Acceptance Letter ")]
        public HttpPostedFileBase[] ResignationAcceptanceLetter { get; set; }
        public List<CandidateDocuments> ResignationAcceptanceFileList { get; set; }

        //[Display(Name = "Service / Experience Letter(All previous Organizations) ")]
        //[FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
       // [Required(ErrorMessage = "Please upload Service / Relieving Letter ")]
        public HttpPostedFileBase[] ServiceLetter { get; set; }
        public List<CandidateDocuments> ServiceLetterFileList { get; set; }

        [Display(Name = "Salary Slip (Last 3 months)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] SalarySlip { get; set; }
        public List<CandidateDocuments> SalarySlipFileList { get; set; }

        [Display(Name = "Contract Letter ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] ContractLetter { get; set; }
        public List<CandidateDocuments> ContractFileList { get; set; }

        [Display(Name = "Deputation Letter ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] DeputationLetter { get; set; }
        public List<CandidateDocuments> DeputationFileList { get; set; }

        [Display(Name = "Documents ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload documents")]
        public HttpPostedFileBase[] Documents { get; set; }
        public List<CandidateDocuments> DocumentsFileList { get; set; }

        //[Required(ErrorMessage = "Employment From date is mandatory")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Experience must be a number")]
        public string WorkExperience { get; set; }

        public bool IsDisabled { get; set; }

        public string AgencyName { get; set; }

        public string SeparationType { get; set; }

        public string MobileNumberPrefix { get; set; }
        public string MobileNumber { get; set; }
        public string Manager { get; set; }

    }
    public class PreviousOrganization
    {
        public string OrgName { get; set; }
    }

    public class References
    {
        public int? ReferenceId { get; set; }
        public int ReferenceTypeId { get; set; }
        public List<string> PreviousOrganization { get; set; }

        [Required(ErrorMessage = "Name is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Name { get; set; }

        //[Required(ErrorMessage = "From Date is mandatory")]
        //[RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string FromDate { get; set; }

        //[RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public string ToDate { get; set; }

        [Required(ErrorMessage = "Designation is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Organization is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string Organization { get; set; }

        [Required(ErrorMessage = "Email address is mandatory")]
        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email address is not in correct format")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Email address is not in correct format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile Number is mandatory")]
        [StringLength(12, ErrorMessage = "Must be 12 digits characters long (including Country Code ex:- 91)", MinimumLength = 12)]
        [RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Mobile Number allows only numerics and special characters: +-()")]
        public string Mobile { get; set; }


        //[Required(ErrorMessage = "Alternate Number is mandatory")]
        //[StringLength(12, ErrorMessage = "Must be between {2} and {1} characters long", MinimumLength = 6)]
        //[RegularExpression("^[0-9 \\+\\(\\)\\-]*$", ErrorMessage = "Alternate Number allows only numerics and special characters: +-()")]       
        public string AlternateNumber { get; set; }

        public string Guid { get; set; }
    }


    public class AdditionalDetailsEntity
    {
        public int AdditionalDetailsEntityId { get; set; }
        [Required]
        public int VisaDenial { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("VisaDenial", 1, ErrorMessage = "Visa denial details is mandatory")]
        public string VisaDenialDetails { get; set; }

        [Required]
        public int OverseasAssignment { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("OverseasAssignment", 1, ErrorMessage = "Details on countries visited and type of visas held is mandatory")]
        public string OverseasAssignmentDetails { get; set; }

        [Required]
        public int EmidsFriendsRelatives { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("EmidsFriendsRelatives", 1, ErrorMessage = "His/Her name along with division/location details is mandatory")]
        public string EmidsFriendsRelativesDetails { get; set; }

        [Required]
        public int Illness { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("Illness", 1, ErrorMessage = "Illness/surgery/accident details is mandatory")]
        public string IllnessDetails { get; set; }

        [Required]
        public int Prosecution { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("Prosecution", 1, ErrorMessage = "Furnish details(including type of offense and conviction) is mandatory")]
        public string ProsecutionDetails { get; set; }

        [Required]
        public bool OtherEmployerCommittment { get; set; }

        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("OtherEmployerCommittment", 1, ErrorMessage = "Other employer committment details is mandatory")]
        public string OtherEmployerCommittmentDetails { get; set; }

        [Required]
        public int TravelAbroad { get; set; }

        //mega drive
        [StringLength(250, ErrorMessage = "Must be less than or equal to 250 characters")]
        [ConditionalRequired("TravelAbroad", 0, ErrorMessage = "Reason is mandatory")]
        public string TravelAbroadDetails { get; set; }

        [ConditionalRequired("TravelAbroad", 1, ErrorMessage = "Duration is mandatory")]
        public string TravelAbroadDuration { get; set; }
    }

    public class MonthlyEmoluments
    {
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

    public class CandidateVisaEntity
    {
        public int CandidateId { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string VisaType { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        public string VisaIssuedToPlace { get; set; }

        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? VisaExpiry { get; set; }
    }

    public class NewCandidate
    {
        [StringLength(50)]
        [Required(ErrorMessage = "Name is mandatory")]
        public string Name { get; set; }
        [StringLength(200)]
        [Required(ErrorMessage = "Email address is needed")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email address is not in correct format")]
        public string EmailAddress { get; set; }
        public string PIFormLink { get; set; }
        public string UniqueId { get; set; }
        public string EmployeeTypeId { get; set; }
        public string AccountId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsFinalized { get; set; }
        public bool IsLocked { get; set; }
        public int State { get; set; }  //0 - error; 1 - warning; 2 - success
        public string Status { get; set; }
        public string Location { get; set; }
    }

    public class CandidateBVG
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string PlaceOfBirth { get; set; }
        public string HighestQualification { get; set; }
        public string FatherName { get; set; }
        public DateTime FatherDOB { get; set; }
        public string MotherName { get; set; }
        public DateTime MotherDOB { get; set; }
        public string EmailId { get; set; }
        public string PhoneNo { get; set; }
        public string EmergencyContactNo { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PinCode { get; set; }
        public string LandMark { get; set; }
        public string Duration_Since { get; set; }
        public string Duration_To { get; set; }
        public string PAN { get; set; }
        public string Nationality { get; set; }
        public string PassportNo { get; set; }
        public DateTime PassportExpiryDate { get; set; }
        public string PassportIssuedPlace { get; set; }


    }

    public class CandidateDocumentsEntity
    {
        //[Required(ErrorMessage = "Please select file")]

        public string Name { get; set; }

        public int EmployeeTypeId { get; set; }
        //public string MiddleName { get; set; }
        //public string LastName { get; set; }

        [Display(Name = "Passport ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Passport")]
        public HttpPostedFileBase[] PassportFiles { get; set; }

        public List<CandidateDocuments> PassportFileList { get; set; }

        //[Required(ErrorMessage = "Please select file")]
        [Display(Name = "Aadhaar")]
        [Required(ErrorMessage = "Please upload Aadhaar")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] AdharFiles { get; set; }
        public List<CandidateDocuments> AdharFilesList { get; set; }

        //[Required(ErrorMessage = "Please select file")]
        [Display(Name = "PAN Card")]
        [Required(ErrorMessage = "Please upload PAN Card")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] PanFiles { get; set; }

        public List<CandidateDocuments> PanFilesList { get; set; }
        //[Required(ErrorMessage = "Please select file")]
        [Display(Name = "National Identifer Document")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload photo id proof")]
        public HttpPostedFileBase[] NationalIndentifieFiles { get; set; }

        public List<CandidateDocuments> NationalIndentifiesList { get; set; }
        [Display(Name = "Visa")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Visa")]
        public HttpPostedFileBase[] Visa { get; set; }
        public List<CandidateDocuments> VisaList { get; set; }
        [Display(Name = "I-94")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload I-94")]
        public HttpPostedFileBase[] I_94 { get; set; }
        public List<CandidateDocuments> I_94List { get; set; }
        [Display(Name = "I-797")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] I_797 { get; set; }
        public List<CandidateDocuments> I_797List { get; set; }
        [Display(Name = "SSN or SSN Application From")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload SSN Card")]
        public HttpPostedFileBase[] SsnCard { get; set; }
        public List<CandidateDocuments> SsnCardList { get; set; }
        [Display(Name = "Signed Offer letter")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Signed Offer letter")]
        public HttpPostedFileBase[] SignedOfferletter { get; set; }
        public List<CandidateDocuments> SignedOfferletterList { get; set; }
        [Display(Name = "I-9 Supporting document")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] I_9Supportingdocument { get; set; }
        public List<CandidateDocuments> I_9SupportingdocumentList { get; set; }
        [Display(Name = "W-4")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload W-4")]
        public HttpPostedFileBase[] W_4 { get; set; }
        public List<CandidateDocuments> W_4List { get; set; }
        [Display(Name = "State tax form")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload State Tax Form")]
        public HttpPostedFileBase[] Statetaxform { get; set; }
        public List<CandidateDocuments> StatetaxformList { get; set; }
        [Display(Name = "Direct Deposit form")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Direct Deposit Form")]
        public HttpPostedFileBase[] DirectDepositform { get; set; }
        public List<CandidateDocuments> DirectDepositformList { get; set; }

        [Display(Name = "Voided cheque")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Voided cheque")]
        public HttpPostedFileBase[] Voidedcheque { get; set; }
        public List<CandidateDocuments> VoidedchequeList { get; set; }
        [Display(Name = "CV")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload CV")]
        public HttpPostedFileBase[] CVFiles { get; set; }
        public List<CandidateDocuments> CVFileList { get; set; }

        [Display(Name = "Copy of Rental agreement/PG Rent receipt")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] RAFiles { get; set; }
        public List<CandidateDocuments> RAFileList { get; set; }

        [Display(Name = "Electricity Bill")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] EBFiles { get; set; }
        public List<CandidateDocuments> EBFileList { get; set; }

        [Display(Name = "Permanent Address (Any govt. ID proof)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] PermanentAddressFiles { get; set; }
        public List<CandidateDocuments> PermanentAddressFileList { get; set; }

        [Display(Name = "Photo")]
        [FileExtensions("jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Photo")]
        public HttpPostedFileBase[] Photo { get; set; }
        public List<CandidateDocuments> PhotoList { get; set; }

        [Display(Name = "10th Marks card and Certificate")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Marks card")]
        public FileBase[] Tenth { get; set; }
        public List<CandidateDocuments> TenthFileList { get; set; }

        [Display(Name = "12th Marks card and Certificate")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public FileBase[] Twelth { get; set; }
        public List<CandidateDocuments> TwelthFileList { get; set; }

        //[Display(Name = "Upload 12th Doc")]
        //public HttpPostedFileBase[] Twelth { get; set; }
        //public List<CandidateDocuments> TwelthFileList { get; set; }

        [Display(Name = "Bachelors Marks card and degree")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public FileBase[] BE { get; set; }
        public List<CandidateDocuments> BEFileList { get; set; }

        [Display(Name = "Diploma Marks card")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public FileBase[] Diploma { get; set; }
        public List<CandidateDocuments> DiplomaFileList { get; set; }

        [Display(Name = "Masters Marks card and degree")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public FileBase[] Higher { get; set; }
        public List<CandidateDocuments> HigherFileList { get; set; }

        [Display(Name = "Other Education Marks card ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] OtherEducation { get; set; }
        public List<CandidateDocuments> OtherEducationFileList { get; set; }

        [Display(Name = "Appointment Letter(By default last two Employers)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Offer Letter/ Appointment letter")]
        public HttpPostedFileBase[] ApointmentLetter { get; set; }
        public List<CandidateDocuments> ApointmentLetterFileList { get; set; }

        [Display(Name = "Offer Letter")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] OfferLetter { get; set; }
        public List<CandidateDocuments> OfferLetterFileList { get; set; }

        [Display(Name = "Relieving Letter(All previous Organizations)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] RelievingLetter { get; set; }
        public List<CandidateDocuments> RelievingLetterFileList { get; set; }

        [Display(Name = "Resignation Acceptance Letter")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Resignation Acceptance Letter ")]
        public HttpPostedFileBase[] ResignationAcceptanceLetter { get; set; }
        public List<CandidateDocuments> ResignationAcceptanceFileList { get; set; }

        [Display(Name = "Service / Experience Letter(All previous Organizations) ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Service / Relieving Letter ")]
        public HttpPostedFileBase[] ServiceLetter { get; set; }
        public List<CandidateDocuments> ServiceLetterFileList { get; set; }

        [Display(Name = "Salary Slip (Last 3 months)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] SalarySlip { get; set; }
        public List<CandidateDocuments> SalarySlipFileList { get; set; }

        [Display(Name = "Contract Letter ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] ContractLetter { get; set; }
        public List<CandidateDocuments> ContractFileList { get; set; }

        [Display(Name = "Deputation Letter ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] DeputationLetter { get; set; }
        public List<CandidateDocuments> DeputationFileList { get; set; }

        [Display(Name = "WriteUp Form")]
        [FileExtensions("doc,docx,pdf", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] WriteUpLetter { get; set; }
        public List<CandidateDocuments> WriteUpFileList { get; set; }

        [Display(Name = "Letter of Authorization after duly filling up")]
        [Required(ErrorMessage = "Please upload Letter of Authorization")]
        [FileExtensions("doc,docx,pdf", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] LOA { get; set; }
        public List<CandidateDocuments> LOAFileList { get; set; }

        [Display(Name = "Documents ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] Documents { get; set; }
        public List<CandidateDocuments> DocumentsFileList { get; set; }

        //[Display(Name = "Upload Photo")]
        //public HttpPostedFileBase[] Photo { get; set; }
        //public List<CandidateDocuments> PhotoList { get; set; }
        public bool IsBGV { get; set; }
        public CandidateWriteupEntity CandidateWriteUpDetails { get; set; }
        public PreviousEmploymentDetails PreviousEmploymentDetails { get; set; }
        public EducationalDetailsEntity EducationalDetailsEntity { get; set; }
        public PifSectionsApproveRejectState pifSectionsApproveRejectState { get; set; }


        [Display(Name = "Copy of Photo ID receipt")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "mandatory")]
        public HttpPostedFileBase[] PhotoIdFiles { get; set; }
        public List<CandidateDocuments> PhotoIdFilesList { get; set; }


        [Display(Name = "Copy of Photo ID receipt")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "mandatory")]
        public HttpPostedFileBase[] CertificateEducationFiles { get; set; }
        public List<CandidateDocuments> CertificateEducationFileList { get; set; }

        [Display(Name = "Proof of Annual medical health checkup")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Health Checkup")]
        public HttpPostedFileBase[] HealthCheckupFiles { get; set; }

        public List<CandidateDocuments> HealthCheckupFilesList { get; set; }

        [Display(Name = "Retirement contributions document")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Retirement contributions document")]
        public HttpPostedFileBase[] RetirementFiles { get; set; }

        public List<CandidateDocuments> RetirementFilesList { get; set; }

        [Display(Name = "Bank account details document")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Bank Account Details")]
        public HttpPostedFileBase[] BankAccountFiles { get; set; }

        public List<CandidateDocuments> BankAccountFilesList { get; set; }

        [Display(Name = "Proof of Private Entrepreneur")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Proof of private Entrepreneur")]
        public HttpPostedFileBase[] privateEntrepreneurFiles { get; set; }

        public List<CandidateDocuments> privateEntrepreneurFilesList { get; set; }

        [Display(Name = "Confidentiality Employee Agreement")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Confidentiality Employee Agreement")]
        public HttpPostedFileBase[] EmployeeAgreementFiles { get; set; }

        public List<CandidateDocuments> EmployeeAgreementFilesList { get; set; }

        [Display(Name = "Fiscal Code ( supporting document )")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] FiscalcodeFiles { get; set; }

        public List<CandidateDocuments> FiscalcodeFilesList { get; set; }

        [Display(Name = "Contractor document (If applicable)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] ContractordocumentFiles { get; set; }

        public List<CandidateDocuments> ContractordocumentFilesList { get; set; }

        [Display(Name = "Resident card")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] ResidentcardFiles { get; set; }

        public List<CandidateDocuments> ResidentcardFilesList { get; set; }
        [Display(Name = "Social Insurance Number")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Social Insurance Number")]
        public HttpPostedFileBase[] SocialInsuranceFiles { get; set; }

        public List<CandidateDocuments> SocialInsuranceFilesList { get; set; }

        [Display(Name = "Local ID Proof")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Local Id Proof")]
        public HttpPostedFileBase[] LocalIdFiles { get; set; }
        public List<CandidateDocuments> LocalIdFilesList { get; set; }

        [Display(Name = "Non-Disclosure Agreement")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Non-Disclosure Agreement")]
        public HttpPostedFileBase[] DisclosureFiles { get; set; }
        public List<CandidateDocuments> DisclosueFilesList { get; set; }


        [Display(Name = "Social Security Number")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload social security number")]
        public HttpPostedFileBase[] SociaLSecurityFiles { get; set; }
        public List<CandidateDocuments> SocialSecurityFilesList { get; set; }

        [Display(Name = "TAX ID = RFC")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload TAX ID = RFC")]
        public HttpPostedFileBase[] TaxIdFiles { get; set; }
        public List<CandidateDocuments> TaxIdFilesList { get; set; }

        [Display(Name = "Alta Document")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Alta Document")]
        public HttpPostedFileBase[] AltaFiles { get; set; }
        public List<CandidateDocuments> AltaFilesList { get; set; }

        [Display(Name = "Insurance Document ")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Insurance Document ")]
        public HttpPostedFileBase[] InsuranceFiles { get; set; }
        public List<CandidateDocuments> InsuranceFilesList { get; set; }

        [Display(Name = "INFONAVIT")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Infonavit Document ")]
        public HttpPostedFileBase[] InfonavitFiles { get; set; }
        public List<CandidateDocuments> InfonavitFilesList { get; set; }

        [Display(Name = "CURP")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload CURP Document ")]
        public HttpPostedFileBase[] CURPFiles { get; set; }
        public List<CandidateDocuments> CURPFilesList { get; set; }

        [Display(Name = "Drivers License")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] DriverLicenseFiles { get; set; }
        public List<CandidateDocuments> DriverLicenseFilesList { get; set; }

        [Display(Name = "Voter Id")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        public HttpPostedFileBase[] VoterIdFiles { get; set; }
        public List<CandidateDocuments> VoterIdFilesList { get; set; }
        [Display(Name = "Independent Contractor Agreement")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Independent Contractor Agreement")]
        public HttpPostedFileBase[] IndependentContractor { get; set; }
        public List<CandidateDocuments> IndependentContractorFilesList { get; set; }

        [Display(Name = "Copy of SSS ID / E1 Form / SSS Employee Static Information Online")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload SSS ID / E1 Form / SSS Employee Static Information Online")]
        public HttpPostedFileBase[] SSSID_E1Form { get; set; }
        public List<CandidateDocuments> SSSID_E1FormFilesList { get; set; }

        [Display(Name = "Copy of TIN ID / BIR Verification Slip / any valid BIR document showing TIN")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload TIN ID / BIR Verification Slip / any valid BIR document showing TIN")]
        public HttpPostedFileBase[] TINID_BIR { get; set; }
        public List<CandidateDocuments> TINID_BIRFilesList { get; set; }

        [Display(Name = "Copy of Philhealth ID / any valid PhilHealth document showing PIN")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Philhealth ID / any valid PhilHealth document showing PIN")]
        public HttpPostedFileBase[] PhilhealthID { get; set; }
        public List<CandidateDocuments> PhilhealthIDFilesList { get; set; }

        [Display(Name = "Copy of Pag-IBIG ID / Registration Form / any valid Pag-IBIG document showing Pag-IBIG/HDMF number")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Pag-IBIG ID / Registration Form / any valid Pag-IBIG document showing Pag-IBIG/HDMF number")]
        public HttpPostedFileBase[] Pag_IBIGID { get; set; }
        public List<CandidateDocuments> Pag_IBIGIDFilesList { get; set; }

        [Display(Name = "PSA Birth Certificate")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload PSA Birth Certificate")]
        public HttpPostedFileBase[] PSA_Birth_Certificate { get; set; }
        public List<CandidateDocuments> PSA_Birth_CertificateFilesList { get; set; }

        [Display(Name = "PSA Marriage Certificate (for Married Hires)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload PSA Marriage Certificate")]
        public HttpPostedFileBase[] PSA_Marriage_Certificate { get; set; }
        public List<CandidateDocuments> PSA_Marriage_CertificateFilesList { get; set; }

        [Display(Name = "PSA Birth Certificate of Dependents")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload PSA Birth Certificate of Dependents")]
        public HttpPostedFileBase[] PSA_Birth_Certificate_Dependents { get; set; }
        public List<CandidateDocuments> PSA_Birth_Certificate_DependentsFilesList { get; set; }

        [Display(Name = "Updated Original Copy of NBI Clearance (valid at least 6 months prior expiration)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Updated Original Copy of NBI Clearance")]
        public HttpPostedFileBase[] NBI_Clearance  { get; set; }
        public List<CandidateDocuments> NBI_ClearanceFilesList { get; set; }

        [Display(Name = "Current Year’s Cedula")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Current Year’s Cedula")]
        public HttpPostedFileBase[] Cedula { get; set; }
        public List<CandidateDocuments> CedulaFilesList { get; set; }

        [Display(Name = "Validated BIR 1905 Form")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Validated BIR 1905 Form")]
        public HttpPostedFileBase[] BIR_1905_Form { get; set; }
        public List<CandidateDocuments> BIR_1905_FormFilesList { get; set; }

        [Display(Name = "RDO should be the jurisdiction over the employee’s place of residence")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload RDO should be the jurisdiction over the employee’s place of residence")]
        public HttpPostedFileBase[] RDO { get; set; }
        public List<CandidateDocuments> RDOFilesList { get; set; }

        [Display(Name = "Internet Plan Document (any official documents with plan coverage and address: Internet Plan Document, Statement of Account, Official Receipt")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Internet_Plan_Document")]
        public HttpPostedFileBase[] Internet_Plan_Document { get; set; }
        public List<CandidateDocuments> Internet_Plan_DocumentFilesList { get; set; }

        [Display(Name = "Accomplished Background Check Form with Signature")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Accomplished Background Check Form with Signature")]
        public HttpPostedFileBase[] AccomplishedBackgroundCheck { get; set; }
        public List<CandidateDocuments> AccomplishedBackgroundCheckFilesList { get; set; }

        [Display(Name = "Updated CV")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Updated CV")]
        public HttpPostedFileBase[] Updated_CV { get; set; }
        public List<CandidateDocuments> Updated_CVFilesList { get; set; }

        [Display(Name = "Transcript of Records (TOR)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Transcript of Records (TOR)")]
        public HttpPostedFileBase[] TOR { get; set; }
        public List<CandidateDocuments> TORFilesList { get; set; }

        [Display(Name = "Certificate of Graduation or Diploma")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Certificate of Graduation or Diploma")]
        public HttpPostedFileBase[] Graduation_Diploma { get; set; }
        public List<CandidateDocuments> Graduation_DiplomaFilesList { get; set; }

        [Display(Name = "Current Year’s BIR 2316 (For Hires with Previous Employers)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Current Year’s BIR 2316 (For Hires with Previous Employers)")]
        public HttpPostedFileBase[] BIR_2316 { get; set; }
        public List<CandidateDocuments> BIR_2316FilesList { get; set; }

        [Display(Name = "Certificate of Employment (Latest Employer)")]
        [FileExtensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = "Please upload valid format")]
        [Required(ErrorMessage = "Please upload Certificate of Employment (Latest Employer)")]
        public HttpPostedFileBase[] Certificate_Employment { get; set; }
        public List<CandidateDocuments> Certificate_EmploymentFilesList { get; set; }
        public int Infonavit { get; set; }

        public int VisaForm { get; set; }

        public int I94 { get; set; }

        public int W4 { get; set; }

        public int StateTax { get; set; }

        public int Directdeposit { get; set; }

        public int Voided { get; set; }

        public int ssn { get; set; }

        [Required(ErrorMessage = "Please Select Employee Type")]
        public string CandidateType { get; set; }
    }
    public class FileBase
    {
        public int ID { get; set; }
        public HttpPostedFileBase[] Files { get; set; }
    }
    public class CanidatePIFCommentsEntity
    {
        public int ID { get; set; }
        public int CandidateAdminId { get; set; }
        public string Comments { get; set; }
        public string CandidateStatus { get; set; }
        public bool IsActive { get; set; }
        public string ApprovedDate { get; set; }
        public string EditedBy { get; set; }
    }

    // Writeup Details

    public class CandidateWriteupEntity
    {
        public int CandidateWriteUpFormId { get; set; }
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Name is mandatory")]
        [StringLength(200, ErrorMessage = "Must be less than or equal to 200 characters")]
        [RegularExpression(@"^[a-zA-Z .]*$", ErrorMessage = "The Name must be alphabets or special character(.)")]
        public string CandidateName { get; set; }

        [Required(ErrorMessage = "Date of birth is mandatory")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [RegularExpression(@"\d{2,2}/\d{2,2}/\d{4,4}", ErrorMessage = "Enter valid date")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(200, ErrorMessage = "Must be less than or equal to 200 characters")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string WorkProfile { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string EducationalQualification { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string ProfessionalExperience { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string InspirationNames { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string ReasonForGetInspired { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string FreeTimePreferences { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string WildestThing { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string UltimateDreamInLife { get; set; }

        [Required(ErrorMessage = "This filed is mandatory")]
        [StringLength(2000, ErrorMessage = "Must be less than or equal to 2000 characters")]
        public string AboutFamily { get; set; }
    }

    public class CandidateSubmittedHistory
    {
        public int Id { get; set; }
        public int CandidateAdminId { get; set; }
        public DateTime SubmittedDate { get; set; }
    }

    public class ManagerReferenceDetails
    {
        [Required(ErrorMessage = "Reference Name is mandatory")]
        public string ReferenceName { get; set; }

        [Required(ErrorMessage = "Relationship is mandatory")]
        public string RelationshipAffiliation { get; set; }

        [StringLength(100, ErrorMessage = "Must be less than or equal to 100 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email address is not in correct format")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Email address is not in correct format")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "Phone Number is mandatory")]
        public string PhoneNumber { get; set; }
    }
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class FileExtensionsAttribute : ValidationAttribute
    {
        private List<string> AllowedExtensions { get; set; }

        public FileExtensionsAttribute(string fileExtensions)
        {
            AllowedExtensions = fileExtensions.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public override bool IsValid(object value)
        {
            HttpPostedFileBase[] file1 = value as HttpPostedFileBase[];
            if (file1 != null)
            {
                foreach (var file in file1)
                {
                    if (file != null)
                    {
                        var fileName = file.FileName;

                        return AllowedExtensions.Any(y => fileName.ToLower().EndsWith(y));
                    }
                }
            }
            return true;
        }
    }

}
