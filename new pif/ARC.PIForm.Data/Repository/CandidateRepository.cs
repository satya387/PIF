using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARC.PIForm.Model.Entities;
using Dapper;
using log4net;

namespace ARC.PIForm.Data.Repository
{
    public class CandidateRepository
    {
        private SqlConnectionFactory _sqlConnectionFactory;
        private static readonly ILog Logger = LogManager.GetLogger(System.Environment.MachineName);
        private SqlConnectionFactory SqlConnectionFactory
        {
            get { return _sqlConnectionFactory ?? new SqlConnectionFactory(); }
            set { _sqlConnectionFactory = value; }
        }

        public CandidateAdmin GetCandidateAdmin(string guid)
        {
            Logger.Info("CandidateRepository : GetCandidateAdmin");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {

                var sql = "SELECT TOP 1 CA.CandidateAdminId, CandidateName, FirstName, MiddleName, LastName, CandidateEmail, EmployeeTypeId, AccountId, UniqueKey, IsLocked, Status, CreatedDate, ExpiryDate, IsFinalized, "
                        + " SubmittedDate, SubmittedLocation, IsDeleted, IsBGV, BGVStatus, CAH.Comments, CAH.CandidateStatus CommentType "
                        + " FROM CandidateAdmin CA LEFT JOIN CandidateApprovalHistory CAH ON CA.CandidateAdminId = CAH.CandidateAdminId WHERE UniqueKey = @UniqueKey order by CAH.ID desc";

                var candidateAdmin = conn.Query<CandidateAdmin>(sql, new { UniqueKey = guid });
                return candidateAdmin.FirstOrDefault();
            }
        }

        public CandidateAdmin GetCandidateAdminByAdminId(int candidateAdminId)
        {
            Logger.Info("CandidateRepository : GetCandidateAdminByAdminId");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateAdminId, CandidateName, FirstName, MiddleName, LastName, CandidateEmail,EmployeeTypeId, AccountId, UniqueKey, IsLocked, Status, CreatedDate, ExpiryDate, IsFinalized, SubmittedDate, SubmittedLocation, RejectedReason,Location "
                          + " FROM CandidateAdmin WHERE CandidateAdminId = @candidateAdminId";

                var candidateAdmin = conn.Query<CandidateAdmin>(sql, new { candidateAdminId = candidateAdminId });
                return candidateAdmin.FirstOrDefault();
            }
        }

        public CandidateAdmin GetCandidateLocation(int candidateAdminId)
        {
            Logger.Info("CandidateRepository : GetCandidateLocation");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateAdminId, CandidateName, FirstName, MiddleName, LastName, CandidateEmail, EmployeeTypeId, AccountId, UniqueKey, IsLocked, Status, CreatedDate, ExpiryDate, IsFinalized, SubmittedDate, SubmittedLocation, RejectedReason, Location "
                          + " FROM CandidateAdmin WHERE CandidateAdminId = @candidateAdminId";

                var candidateAdmin = conn.Query<CandidateAdmin>(sql, new { candidateAdminId = candidateAdminId });
                return candidateAdmin.FirstOrDefault();
            }
        }

        public bool UpdateCandidateAdminStatus(int candidateAdminId, string status, string submittedLocation, DateTime? submittedDateTime)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateAdmin SET " +
                          " Status = @Status, " +
                          " SubmittedLocation = @SubmittedLocation, " +
                          " SubmittedDate = @SubmittedDate " +
                          " WHERE CandidateAdminId = @CandidateAdminId";

                return conn.Execute(sql, new { @CandidateAdminId = candidateAdminId, @Status = status, @SubmittedLocation = submittedLocation, @SubmittedDate = submittedDateTime }) > 0;
            }
        }

        public bool UpdateCandiadateEmail(int candidateAdminId, ContactInfoEntity contactInfoEntity)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateAdmin SET " +
                          " CandidateEmail = @CandidateEmail " +
                          " WHERE CandidateAdminId = @CandidateAdminId";

                return conn.Execute(sql, new { @CandidateAdminId = candidateAdminId, @CandidateEmail = contactInfoEntity .EmailAddress}) > 0;
            }
        }
        public void CandidatePIFStatusUpdateAlert(string candidateName)
        {
            var pifFormValidations = new List<PIFValidationMessages>();
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                //var procName = "Usp_CandidatePIFStatusUpdate @candidateName";
                //conn.Query<PIFValidationMessages>(procName, new { candidateName }).ToList();
            }
        }

        public bool UpdateCandidateAdminEmpCreatedStatus(int candidateAdminId, string status)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateAdmin SET " +
                          " Status = @Status " +
                          " WHERE CandidateAdminId = @CandidateAdminId";

                return conn.Execute(sql, new { @CandidateAdminId = candidateAdminId, @Status = status }) > 0;
            }
        }

        public bool IsBGV(int candidateAdminId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "select IsBGV from CandidateAdmin WHERE CandidateAdminId = @CandidateAdminId";
                return (bool)conn.ExecuteScalar(sql, new { @CandidateAdminId = candidateAdminId});
            }
        }

        public Candidate GetCandidate(int candidateId)
        {
            Logger.Info("CandidateRepository : GetCandidate");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId, Prefix, FirstName, MiddleName, LastName, Gender, MaritalStatus, BirthDate, BloodGroup, Anniversary,  Qualification, WorkExperience, PanCardNumber, AadharCardNumber, UanNumber, PassportNumber, PassportExpiry, PassportIssuePlace, PlaceOfBirth, National_identifier_Type, Ethinicity, NationalIdentifierNumber, PreferredName, HighestQualification, Certifications, PreviousExperience, WorkerPermit, Citizenship, BankAccountName, BankAccountNumber, Infonavit, Pronouns, StatusinCanada, Nationality_Phi, SN_Phi, SocialSecuritySystem, PhilhealthNumber, Pag_ibigNumber, TaxIdentificationNumber"
                          + " FROM Candidate WHERE CandidateId = @CandidateId ";
                var result = conn.Query<Candidate>(sql, new { CandidateId = candidateId }).FirstOrDefault();
                return result;
            }
        }

        public Candidate GetCandidateByCandidateAdmin(int candidateAdminId)
        {
            Logger.Info("CandidateRepository : GetCandidateByCandidateAdmin");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId, Prefix, FirstName, MiddleName, LastName, Gender, MaritalStatus, BirthDate, BloodGroup, Anniversary,  Qualification, WorkExperience, PanCardNumber, AadharCardNumber, UanNumber, PassportNumber, PassportExpiry, PassportIssuePlace,PlaceOfBirth,IsDisabled, National_identifier_Type, Ethinicity, NationalIdentifierNumber, PreferredName, HighestQualification, Certifications, PreviousExperience, WorkerPermit, Citizenship, BankAccountName, BankAccountNumber, Infonavit, Pronouns, StatusinCanada, Nationality_Phi, SN_Phi, SocialSecuritySystem, PhilhealthNumber, Pag_ibigNumber, TaxIdentificationNumber"
                          + " FROM Candidate WHERE CandidateAdminId = @CandidateAdminId ";
                var result = conn.Query<Candidate>(sql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();
                return result;
            }
        }
        //public string  GetCandidateLocation(int candidateAdminId)
        //{
        //    using (var conn = SqlConnectionFactory.CreateConnection())
        //    {
        //        var sql = "SELECT Location "
        //                  + " FROM CandidateAdmin WHERE CandidateAdminId = @CandidateAdminId ";
        //        var result = conn.Query<String>(sql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();
        //        return result;
        //    }
        //}

        public PifSectionsApproveRejectState GetPifSectionsApproveRejectState(int candidateAdminId, bool isBGV)
        {
            
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql    = "  SELECT PersonalInformation, FamilyDetails, PassportDetails, VisaDetails, ContactInformation,CurrentAddress,            "+
                             "  PermanentAddress, OtherAddress, Referencess, AdditionalDetails, OtherDocuments, IsBGV                                  "+
                             "  FROM PifSectionsApproveRejectState WHERE CandidateAdminId = @CandidateAdminId and IsBGV = @IsBGV                       ";
                var result = conn.Query<PifSectionsApproveRejectState>(sql, new { CandidateAdminId = candidateAdminId, IsBGV = isBGV}).FirstOrDefault();

                return result==null?new PifSectionsApproveRejectState() : result;
            }
        }



        public CandidateAdmin GetCandidateAdminByCandidateAdmin(int candidateAdminId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateName, CandidateEmail,EmployeeTypeId,Location"
                          + " FROM CandidateAdmin WHERE CandidateAdminId = @CandidateAdminId ";
                var result = conn.Query<CandidateAdmin>(sql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();
                return result;
            }
        }

        public CandidateDocuments GetDocumentInfonavit(int candidateAdminId)
        {
            Logger.Info("CandidateRepository : GetDocumentInfonavit");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT Infonavit, Visa, StateTaxForm, W_4, DirectDepositForm, I_94, VoidedCheque, CandidateType, ssn"
                          + " FROM Candidate WHERE CandidateAdminId = @CandidateAdminId ";
                var result = conn.Query<CandidateDocuments>(sql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();
                return result;
            }
        }

        public int InsertCandidate(Candidate candidate)
        {
            Logger.Info("CandidateRepository : InsertCandidate");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Candidate "
                          + " (Prefix, FirstName, MiddleName, LastName, Gender,Location, MaritalStatus, BirthDate, BloodGroup, Anniversary,  Qualification, WorkExperience, PanCardNumber, AadharCardNumber, UanNumber, PassportNumber, PassportExpiry, PassportIssuePlace, PlaceOfBirth, CandidateAdminId,  National_identifier_Type, Ethinicity, NationalIdentifierNumber, PreferredName, HighestQualification, Certifications, PreviousExperience, Citizenship, WorkerPermit, BankAccountName, BankAccountNumber, Pronouns, StatusinCanada, Nationality_Phi, SN_Phi, SocialSecuritySystem, PhilhealthNumber, Pag_ibigNumber, TaxIdentificationNumber) "
                          + " VALUES (@Prefix, @FirstName, @MiddleName, @LastName, @Gender, @MaritalStatus, @BirthDate, @BloodGroup, @Anniversary, "
                          + "  @Qualification, @WorkExperience, @PanCardNumber,@Location, @AadharCardNumber, @UanNumber, @PassportNumber, @PassportExpiry, @PassportIssuePlace, @PlaceOfBirth, @CandidateAdminId, @National_identifier_Type, @Ethinicity, @NationalIdentifierNumber, @PreferredName, @HighestQualification, @Certifications, @PreviousExperience, @Citizenship, @WorkerPermit, @BankAccountName, @BankAccountNumber, @Pronouns, @StatusinCanada, @Nationality_Phi, @SN_Phi, @SocialSecuritySystem, @PhilhealthNumber, @Pag_ibigNumber, @TaxIdentificationNumber)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new
                {
                    candidate.Prefix,
                    candidate.FirstName,
                    candidate.MiddleName,
                    candidate.LastName,
                    candidate.Gender,
                    candidate.MaritalStatus,
                    candidate.BirthDate,
                    candidate.BloodGroup,
                    candidate.Anniversary,
                    candidate.Qualification,
                    candidate.WorkExperience,
                    candidate.PanCardNumber,
                    candidate.AadharCardNumber,
                    candidate.UanNumber,
                    candidate.PassportNumber,
                    candidate.PassportExpiry,
                    candidate.PassportIssuePlace,
                    candidate.PlaceOfBirth,
                    candidate.CandidateAdminId,
                    candidate.Location,
                    candidate.National_identifier_Type,
                    candidate.Ethinicity,
                    candidate.NationalIdentifierNumber,
                    candidate.PreferredName,
                    candidate.HighestQualification,
                    candidate.Certifications,
                    candidate.PreviousExperience,
                    candidate.Citizenship,
                    candidate.WorkerPermit,
                    candidate.BankAccountName,
                    candidate.BankAccountNumber,
                    candidate.Pronouns,
                    candidate.StatusinCanada,
                    candidate.Nationality_Phi,
                    candidate.SSN_Phi,
                    candidate.SocialSecuritySystem,
                    candidate.PhilhealthNumber,
                    candidate.Pag_ibigNumber,
                    candidate.TaxIdentificationNumber

                }).FirstOrDefault();
                return result;
            }
        }

        public bool UpdateCandidate(Candidate candidate)
        {
            Logger.Info("CandidateRepository : UpdateCandidate");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "UPDATE Candidate SET " +
                          " Prefix = @Prefix, " +
                          " FirstName= @FirstName, " +
                          " MiddleName = @MiddleName, " +
                          " LastName = @LastName, " +
                          " Gender = @Gender, " +
                          " MaritalStatus = @MaritalStatus, " +
                          " BirthDate = @BirthDate, " +
                          " BloodGroup = @BloodGroup, " +
                          " Anniversary= @Anniversary, " +
                          //" Qualification = @Qualification, " +
                          //" WorkExperience = @WorkExperience," +
                          " PanCardNumber = @PanCardNumber," +
                          " AadharCardNumber = @AadharCardNumber," +
                          " UanNumber=@UanNumber," +
                          " PassportNumber =@PassportNumber," +
                          " PassportExpiry = @PassportExpiry, " +
                          " PassportIssuePlace = @PassportIssuePlace," +
                          " PlaceOfBirth = @PlaceOfBirth," +
                          "National_identifier_Type = @National_identifier_Type,"+
                          "Ethinicity = @Ethinicity,"+
                          "NationalIdentifierNumber = @NationalIdentifierNumber,"+
                          "PreferredName = @PreferredName,"+
                          "HighestQualification = @HighestQualification,"+
                          "Certifications = @Certifications," +
                          "PreviousExperience = @PreviousExperience," +
                          "Citizenship = @Citizenship, " +
                          "WorkerPermit = @WorkerPermit, " +
                          "BankAccountName = @BankAccountName, " +
                          "BankAccountNumber = @BankAccountNumber, "+
                          "Pronouns = @Pronouns, "+
                          "StatusinCanada = @StatusinCanada, "+
                          "Nationality_Phi = @Nationality_Phi, " +
                          "SSN_Phi = @SSN_Phi, " +
                          "SocialSecuritySystem = @SocialSecuritySystem, " +
                          "PhilhealthNumber = @PhilhealthNumber, " +
                          "Pag_ibigNumber = @Pag_ibigNumber, " +
                          "TaxIdentificationNumber = @TaxIdentificationNumber "
                          + " WHERE CandidateId = @CandidateId ";
                return conn.Execute(sql, candidate) > 0;
            }
        }

        public int InsertCandidate(CandidateSPC candidate)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " DECLARE @CandidateId INT;"
                          + " INSERT INTO Candidate "
                          + " (Prefix, FirstName, MiddleName, LastName, BloodGroup,Gender, BirthDate, Qualification, WorkExperience, "
                          + "  PanCardNumber, AadharCardNumber, PassportNumber, CandidateAdminId) "
                          + " VALUES (@Prefix, @FirstName, @MiddleName, @LastName, @BloodGroup,@Gender, @BirthDate, @Qualification, @WorkExperience,"
                          + "  @PanCardNumber, @AadharCardNumber, @PassportNumber, @CandidateAdminId)"
                          + " SELECT @CandidateId = CAST(SCOPE_IDENTITY() as INT); "
                          + " INSERT INTO CandidateContact "
                          + " (CandidateId, EmailAddress,MobileNumberPrefix, MobileNumber, EmergencyContactNumber,EmergencyNumberPrefix) "
                          + " VALUES (@CandidateId, @EmailAddress,@MobileNumberPrefix, @MobileNumber, @EmergencyContactNumber,@EmergencyNumberPrefix); "
                          + " INSERT INTO CandidateAddress "
                          + " (CandidateId, AddressType, Address, City, PinCode, State, Country, Landmark,FromDate,ToDate) "
                          + " VALUES (@CandidateId, @AddressType, @Address, @City, @PinCode, @State, @Country, @Landmark,@FromDate,@ToDate)"
                          + " SELECT @CandidateId ";
                var result = conn.Query<int>(sql, new
                {
                    candidate.Prefix,
                    candidate.FirstName,
                    candidate.MiddleName,
                    candidate.LastName,
                    candidate.BloodGroup,
                    candidate.Gender,
                    candidate.BirthDate,
                    candidate.Qualification,
                    candidate.WorkExperience,
                    candidate.PanCardNumber,
                    candidate.AadharCardNumber,
                    candidate.PassportNumber,
                    candidate.CandidateAdminId,
                    candidate.ContactInfo.EmailAddress,
                    candidate.ContactInfo.MobileNumberPrefix,
                    candidate.ContactInfo.MobileNumber,
                    candidate.ContactInfo.EmergencyContactNumber,
                    candidate.ContactInfo.EmergencyNumberPrefix,
                    candidate.AddressInfo.AddressType,
                    candidate.AddressInfo.Address,
                    candidate.AddressInfo.City,
                    candidate.AddressInfo.PinCode,
                    candidate.AddressInfo.State,
                    candidate.AddressInfo.Country,
                    candidate.AddressInfo.Landmark,
                    candidate.AddressInfo.FromDate,
                    candidate.AddressInfo.ToDate
                }).FirstOrDefault();
                return result;
            }
        }

        public bool UpdateCandidate(CandidateSPC candidate)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var candidateSql = "UPDATE Candidate SET " +
                          " Prefix = @Prefix, " +
                          " FirstName= @FirstName, " +
                          " MiddleName = @MiddleName, " +
                          " LastName = @LastName, " +
                          " BloodGroup = @BloodGroup, " +
                          " Gender = @Gender, " +
                          " BirthDate = @BirthDate, " +
                          " Qualification = @Qualification, " +
                          " WorkExperience = @WorkExperience," +
                          " PanCardNumber = @PanCardNumber," +
                          " AadharCardNumber = @AadharCardNumber," +
                          " PassportNumber =@PassportNumber " +
                          " WHERE CandidateId = @CandidateId ";
                var candidateUpdate = conn.Execute(candidateSql, new
                {
                    candidate.Prefix,
                    candidate.FirstName,
                    candidate.MiddleName,
                    candidate.LastName,
                    candidate.BloodGroup,
                    candidate.Gender,
                    candidate.BirthDate,
                    candidate.Qualification,
                    candidate.WorkExperience,
                    candidate.PanCardNumber,
                    candidate.AadharCardNumber,
                    candidate.PassportNumber,
                    candidate.CandidateId
                }) > 0;

                var contactSql = " UPDATE CandidateContact SET "
                               + " EmailAddress = @EmailAddress,MobileNumberPrefix=@MobileNumberPrefix, MobileNumber = @MobileNumber, EmergencyContactNumber = @EmergencyContactNumber, EmergencyNumberPrefix = @EmergencyNumberPrefix"
                               + " WHERE CandidateId = @CandidateId ";
                var contactUpdate = conn.Execute(contactSql, new
                {
                    candidate.ContactInfo.EmailAddress,
                    candidate.ContactInfo.MobileNumberPrefix,
                    candidate.ContactInfo.MobileNumber,
                    candidate.ContactInfo.EmergencyContactNumber,
                    candidate.ContactInfo.EmergencyNumberPrefix,
                    candidate.CandidateId
                }) > 0;

                var addressSql = " UPDATE CandidateAddress SET Address = @Address, AddressType = @AddressType, LandMark = @LandMark,"
                               + " City = @City, PinCode = @PinCode, State = @State, Country = @Country, FromDate = @FromDate, ToDate = @ToDate"
                               + " WHERE CandidateId = @CandidateId ";
                var addressUpdate = conn.Execute(addressSql, new
                {
                    candidate.AddressInfo.Address,
                    candidate.AddressInfo.Landmark,
                    candidate.AddressInfo.City,
                    candidate.AddressInfo.PinCode,
                    candidate.AddressInfo.State,
                    candidate.AddressInfo.Country,
                    candidate.AddressInfo.AddressType,
                    candidate.AddressInfo.FromDate,
                    candidate.AddressInfo.ToDate,
                    candidate.CandidateId
                }) > 0;
                return (candidateUpdate || contactUpdate || addressUpdate);
            }
        }

        public int SavePrevExpinMonths(string expInMonths,int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "update Candidate set WorkExperience =" + expInMonths + "where CandidateId = @CandidateId";
                var result = conn.Execute(sql, new
                {
                    candidateId              
                });
                return result;
            }
            
            //" DECLARE @WorkExp INT = 0 SELECT @WorkExp =  SUM(DATEDIFF(MONTH,EmploymentStartDate,ISNULL(EmploymentEndDate,GETDATE()))) FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId" +
            //" UPDATE Candidate SET WorkExperience = @WorkExp where CandidateId = @CandidateId"
        }

        public int InsertCandidateVisa(CandidateVisa candidateVisaDetails)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateVisaDetails "
                          + " (CandidateId, Place, VisaType, Expiry) "
                          + " VALUES (@CandidateId, @Place, @VisaType, @Expiry)";

                var result = conn.Execute(sql, new
                {
                    candidateVisaDetails.CandidateId,
                    candidateVisaDetails.VisaType,
                    candidateVisaDetails.Place,
                    candidateVisaDetails.Expiry
                });
                return result;
            }
        }

        public int DeleteCandidateVisa(int CandidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateVisaDetails "
                          + " WHERE  CandidateId = @CandidateId";

                var result = conn.Execute(sql, new
                {
                    CandidateId = CandidateId
                });
                return result;
            }
        }

        public CandidateSPC GetSPCCandidateByCandidateAdmin(int candidateAdminId)
        {
            CandidateSPC candidate = null;

            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var candidatepiSql = " SELECT C.CandidateId, Prefix, FirstName, MiddleName, LastName, BloodGroup,Gender, BirthDate, Qualification, "
                        + " WorkExperience, PanCardNumber, AadharCardNumber, PassportNumber "
                        + " FROM dbo.Candidate C "
                        + " WHERE C.CandidateAdminId = @CandidateAdminId ";
                var canidatePI = conn.Query<CandidateBase>(candidatepiSql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();

                if (canidatePI != null)
                {
                    var contactsql = " SELECT CC.EmailAddress,CC.MobileNumberPrefix, CC.MobileNumber, CC.EmergencyContactNumber, CC.EmergencyNumberPrefix "
                                    + " FROM dbo.CandidateContact CC "
                                    + " WHERE CC.CandidateId = @CandidateId ";
                    var contact = conn.Query<CandidateContact>(contactsql, new { CandidateId = canidatePI.CandidateId }).FirstOrDefault();

                    var addresssql = " SELECT CA.AddressType, CA.[Address], CA.LandMark, CA.City, CA.PinCode, CA.[State], CA.Country, CA.FromDate,CA.ToDate"
                                   + " FROM dbo.CandidateAddress CA "
                                   + " WHERE CA.CandidateId = @CandidateId ";
                    var address = conn.Query<CandidateAddress>(addresssql, new { CandidateId = canidatePI.CandidateId }).FirstOrDefault();

                    candidate = new CandidateSPC
                    {
                        CandidateId = canidatePI.CandidateId,
                        Prefix = canidatePI.Prefix,
                        FirstName = canidatePI.FirstName,
                        MiddleName = canidatePI.MiddleName,
                        LastName = canidatePI.LastName,
                        BloodGroup = canidatePI.BloodGroup,
                        Gender = canidatePI.Gender,
                        BirthDate = canidatePI.BirthDate,
                        Qualification = canidatePI.Qualification,
                        WorkExperience = canidatePI.WorkExperience,
                        PanCardNumber = canidatePI.PanCardNumber,
                        AadharCardNumber = canidatePI.AadharCardNumber,
                        PassportNumber = canidatePI.PassportNumber,
                        ContactInfo = contact,
                        AddressInfo = address,
                        CandidateAdminId = candidateAdminId
                    };
                }

                return candidate;
            }
        }

        public int InsertAddress(CandidateAddress candidateAddress)
        {
            Logger.Info("CandidateRepository : InsertAddress");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateAddress "
                          + " (CandidateId, AddressType, Address, City, PinCode, State, Country, Landmark,FromDate,ToDate,County) "
                          + " VALUES (@CandidateId, @AddressType, @Address, @City, @PinCode, @State, @Country, @Landmark, @FromDate, @ToDate, @County)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new
                {
                    candidateAddress.CandidateId,
                    candidateAddress.AddressType,
                    candidateAddress.Address,
                    candidateAddress.City,
                    candidateAddress.PinCode,
                    candidateAddress.State,
                    candidateAddress.Country,
                    candidateAddress.Landmark,
                    candidateAddress.FromDate,
                    candidateAddress.ToDate,
                    candidateAddress.County
                }).FirstOrDefault();
                return result;
            }
        }

        public List<CandidateAddress> GetCandidateAddress(int candidateId)
        {
            Logger.Info("CandidateRepository : GetCandidateAddress");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateAddressId,CandidateId, AddressType, Address, City, PinCode, State, Country, Landmark,FromDate,ToDate,County "
                          + "FROM CandidateAddress WHERE CandidateId = @CandidateId ";
                var result = conn.Query<CandidateAddress>(sql, new { CandidateId = candidateId });
                return result.ToList();
            }
        }

        public bool UpdateCandidateAddress(CandidateAddress candidateAddress)
        {
            Logger.Info("CandidateRepository : UpdateCandidateAddress");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateAddress SET " +
                          " CandidateId = @CandidateId," +
                          " AddressType = @AddressType," +
                          " Address = @Address," +
                          " City = @City," +
                          " PinCode = @PinCode," +
                          " State = @State," +
                          " Country = @Country," +
                          " County = @County," +
                          " Landmark = @Landmark, FromDate = @FromDate, ToDate = @ToDate  "
                          + " WHERE CandidateId = @CandidateId AND AddressType = @AddressType";
                return conn.Execute(sql, candidateAddress) > 0;
            }
        }

        public void DeleteAddress(int candidateId, string addressType)
        {
            Logger.Info("CandidateRepository : DeleteAddress");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateAddress WHERE CandidateId = @CandidateId AND AddressType = @AddressType";
                var result = conn.Execute(sql, new
                {
                    CandidateId = candidateId,
                    AddressType = addressType
                });
            }
        }

        public int InsertContact(CandidateContact candidateContact)
        {
            Logger.Info("CandidateRepository : InsertContact");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateContact "
                          + " (CandidateId, EmailAddress,MobileNumberPrefix ,MobileNumber, LandlineContactNumber, Shipment, EmergencyName, Relationship, EmergencyContactNumber, EmergencyNumberPrefix, Fiscalcode, EmergencyContactAddress) "
                          + " VALUES (@CandidateId, @EmailAddress,@MobileNumberPrefix, @MobileNumber, @LandlineContactNumber, @Shipment, @EmergencyName, @Relationship, @EmergencyContactNumber, @EmergencyNumberPrefix, @Fiscalcode, @EmergencyContactAddress)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new { candidateContact.CandidateId, candidateContact.EmailAddress, candidateContact.MobileNumberPrefix, candidateContact.MobileNumber, candidateContact.LandlineContactNumber, candidateContact.Shipment, candidateContact.EmergencyName, candidateContact.Relationship,candidateContact.EmergencyContactNumber, candidateContact.EmergencyNumberPrefix, candidateContact.Fiscalcode }).FirstOrDefault();
                return result;
            }
        }

        public CandidateContact GetCandidateContact(int candidateId)
        {
            Logger.Info("CandidateRepository : GetCandidateContact");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateContactId,CandidateId, EmailAddress,MobileNumberPrefix ,MobileNumber, LandlineContactNumber, EmergencyContactNumber,EmergencyNumberPrefix,IsDisabled,Fiscalcode,Shipment,EmergencyName,Relationship, EmergencyContactAddress"
                          + " FROM CandidateContact WHERE CandidateId = @CandidateId";
                var result = conn.Query<CandidateContact>(sql, new { @CandidateId = candidateId }).FirstOrDefault();
                return result;
            }
        }

        public bool UpdateCandidateContact(CandidateContact candidateContact)
        {
            Logger.Info("CandidateRepository : UpdateCandidateContact");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateContact SET" +
                          " CandidateId = @CandidateId," +
                          " EmailAddress = @EmailAddress," +
                          " MobileNumberPrefix=@MobileNumberPrefix," +
                          " MobileNumber = @MobileNumber," +
                          " LandlineContactNumber = @LandlineContactNumber," +
                          " Shipment = @Shipment, "+
                          " EmergencyName = @EmergencyName, " +
                          " Relationship = @Relationship, " +
                          "Fiscalcode = @Fiscalcode," +
                          "EmergencyContactAddress = @EmergencyContactAddress," +
                          " EmergencyContactNumber = @EmergencyContactNumber, EmergencyNumberPrefix = @EmergencyNumberPrefix "
                          + " WHERE CandidateId = @CandidateId and CandidateContactId = @CandidateContactId";
                return conn.Execute(sql, candidateContact) > 0;
            }
        }

        public int InsertDependents(CandidateDependents candidateDependents)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateDependents "
                          + " (CandidateId, FatherName, FatherBirthDate, MotherName, MotherBirthDate, SpouseName, SpouseBirthDate, FirstChildName, FirstChildBirthDate, SecondChildName, SecondChildBirthDate,[SpouseGender],[FirstChildGender],[SecondChildGender] ) "
                          + " VALUES (@CandidateId, @FatherName, @FatherBirthDate, @MotherName, @MotherBirthDate, @SpouseName, @SpouseBirthDate, @FirstChildName, @FirstChildBirthDate, @SecondChildName, @SecondChildBirthDate,@SpouseGender,@FirstChildGender,@SecondChildGender )"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new { candidateDependents.CandidateId, candidateDependents.FatherName, candidateDependents.FatherBirthDate, candidateDependents.MotherName, candidateDependents.MotherBirthDate, candidateDependents.SpouseName, candidateDependents.SpouseBirthDate, candidateDependents.FirstChildName, candidateDependents.FirstChildBirthDate, candidateDependents.SecondChildName, candidateDependents.SecondChildBirthDate, candidateDependents.SpouseGender, candidateDependents.FirstChildGender, candidateDependents.SecondChildGender }).FirstOrDefault();
                return result;
            }
        }

        public CandidateDependents GetCandidateDependents(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId, FatherName, FatherBirthDate, MotherName, MotherBirthDate, SpouseName, SpouseBirthDate, FirstChildName, FirstChildBirthDate, SecondChildName, SecondChildBirthDate,SpouseGender,FirstChildGender,SecondChildGender,SpouseGender,FirstChildGender,SecondChildGender "
                           + " FROM CandidateDependents WHERE CandidateId = @CandidateId ";
                var result = conn.Query<CandidateDependents>(sql, new { CandidateId = candidateId }).FirstOrDefault();
                return result;
            }
        }

        public List<CandidateVisa> GetCandidateVisaDetails(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId,Place,VisaType,Expiry FROM CandidateVisaDetails WHERE  CandidateId = @CandidateId ";
                var result = conn.Query<CandidateVisa>(sql, new { CandidateId = candidateId }).ToList();
                return result;
            }
        }

        public bool UpdateCandidateDependents(CandidateDependents candidateDependents)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateDependents SET" +
                          " CandidateId = @CandidateId," +
                          " FatherName = @FatherName," +
                          " FatherBirthDate = @FatherBirthDate," +
                          " MotherName = @MotherName," +
                          " MotherBirthDate = @MotherBirthDate," +
                          " SpouseName = @SpouseName," +
                          " SpouseGender=@SpouseGender," +
                          " SpouseBirthDate = @SpouseBirthDate," +
                          " FirstChildName = @FirstChildName," +
                          " FirstChildGender=@FirstChildGender," +
                          " FirstChildBirthDate = @FirstChildBirthDate," +
                          " SecondChildName = @SecondChildName," +
                          " SecondChildGender=@SecondChildGender," +
                          " SecondChildBirthDate = @SecondChildBirthDate "
                           + " WHERE CandidateId = @CandidateId ";
                return conn.Execute(sql, candidateDependents) > 0;
            }
        }

        public int InsertEducationDetails(CandidateEducationDetails candidateEducationDetails)
        {
            Logger.Info("CandidateRepository : InsertEducationDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateEducationDetails "
                          + " (CandidateId, UniversityName, UniversityAddress, UniversityContactNumber, RegistrationNumber, "
                          + " Course, Specialization, CollegeName, CollegeAddress, CollegeContact, CourseStartDate, CourseEndDate, FileNamePath, IsOther) "
                          + " VALUES (@CandidateId, @UniversityName, @UniversityAddress, @UniversityContactNumber, @RegistrationNumber, "
                          + " @Course, @Specialization, @CollegeName, @CollegeAddress, @CollegeContact, @CourseStartDate, @CourseEndDate, @FileNamePath, @OtherCourse) "
                          + " SELECT CAST(SCOPE_IDENTITY() as int)"+
                          " DECLARE @Qualification VARCHAR(50)= '' SELECT TOP(1) @Qualification = CE.Course from CandidateEducationDetails CE left JOIN CandidatePifEducationList CP" +
                          " ON CP.Education=CE.Course where CandidateId = @CandidateId ORDER BY CP.EducationPriority DESC" +
                          " UPDATE Candidate SET Qualification = @Qualification WHERE CandidateId = @CandidateId";
                var result = conn.Query<int>(sql, new
                {
                    candidateEducationDetails.CandidateId,
                    candidateEducationDetails.UniversityName,
                    candidateEducationDetails.UniversityAddress,
                    candidateEducationDetails.UniversityContactNumber,
                    candidateEducationDetails.RegistrationNumber,
                    candidateEducationDetails.Course,
                    candidateEducationDetails.Specialization,
                    candidateEducationDetails.CollegeName,
                    candidateEducationDetails.CollegeAddress,
                    candidateEducationDetails.CollegeContact,
                    candidateEducationDetails.CourseStartDate,
                    candidateEducationDetails.CourseEndDate,
                    candidateEducationDetails.FileNamePath,
                    candidateEducationDetails.OtherCourse
                }).FirstOrDefault();
                return result;
            }
        }

        public int DeleteEducationDetails(int CandidateId)
        {
            Logger.Info("CandidateRepository : DeleteEducationDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateEducationDetails "
                          + " WHERE  CandidateId = @CandidateId";

                var result = conn.Execute(sql, new
                {
                    CandidateId = CandidateId
                });
                return result;
            }
        }

        public int DeleteEducationDetails(int CandidateId, int CandidateEducationDetailsId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateEducationDetails "
                          + " WHERE  CandidateId = @CandidateId AND CandidateEducationDetailsId = @CandidateEducationDetailsId"+
                          " DECLARE @Qualification VARCHAR(50)= '' SELECT TOP(1) @Qualification = CE.Course from CandidateEducationDetails CE left JOIN CandidatePifEducationList CP"+
                          " ON CP.Education=CE.Course where CandidateId = @CandidateId ORDER BY CP.EducationPriority DESC"+
                          " UPDATE Candidate SET Qualification = @Qualification WHERE CandidateId = @CandidateId";

                var result = conn.Execute(sql, new
                {
                    CandidateId = CandidateId,
                    CandidateEducationDetailsId = CandidateEducationDetailsId
                });
                return result;
            }
        }

        public List<CandidateEducationDetails> GetCandidateEducationDetails(int candidateId)
        {
            Logger.Info("CandidateRepository : GetCandidateEducationDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateEducationDetailsId,CandidateId, UniversityName, UniversityAddress, UniversityContactNumber, RegistrationNumber, "
                          + " Course, Specialization, CollegeName, CollegeAddress, CollegeContact, CourseStartDate, CourseEndDate, FileNamePath, EducationCategory, IsDisabled"
                          + " FROM CandidateEducationDetails CD INNER JOIN CandidatePifEducationList CL ON (CD.Course = CL.Education OR CD.IsOther = CL.Education) WHERE CandidateId = @CandidateId ORDER BY CL.EducationPriority DESC";
                return conn.Query<CandidateEducationDetails>(sql, new { @CandidateId = candidateId }).ToList();
            }
        }
        public List<CandidateEducationDetails> GetCandidateEducationDetail(int candidateId)
        {
            Logger.Info("CandidateRepository : GetCandidateEducationDetail");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateEducationDetailsId,CandidateId, UniversityName, UniversityAddress, UniversityContactNumber, RegistrationNumber, "
                          + " Course, Specialization, CollegeName, CollegeAddress, CollegeContact, CourseStartDate, CourseEndDate, FileNamePath, IsDisabled"
                          + " FROM CandidateEducationDetails where CandidateId = @CandidateId ";
                return conn.Query<CandidateEducationDetails>(sql, new { @CandidateId = candidateId }).ToList();
            }
        }
        public CandidateEducationDetails GetCandidateEducationDetails(int candidateId, int candidateEductionId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateEducationDetailsId,CandidateId, UniversityName, UniversityAddress, UniversityContactNumber, RegistrationNumber, "
                          + " Course, Specialization, CollegeName, CollegeAddress, CollegeContact, CourseStartDate, CourseEndDate, FileNamePath "
                          + " FROM CandidateEducationDetails WHERE CandidateId = @CandidateId and CandidateEducationDetailsId = @candidateEductionId";
                return conn.Query<CandidateEducationDetails>(sql, new { @CandidateId = candidateId, @candidateEductionId = candidateEductionId }).FirstOrDefault();
            }
        }

        public bool UpdateCandidateEducationDetails(CandidateEducationDetails candidateEducationDetails)
        {
            Logger.Info("CandidateRepository : UpdateCandidateEducationDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "UPDATE CandidateEducationDetails SET " +
                          " CandidateId = @CandidateId," +
                          " UniversityName = @UniversityName," +
                          " UniversityAddress= @UniversityAddress," +
                          " UniversityContactNumber = @UniversityContactNumber," +
                          " RegistrationNumber =@RegistrationNumber, " +
                          " Course = @Course," +
                          " IsOther = @OtherCourse," +
                          " Specialization = @Specialization," +
                          " CollegeName = @CollegeName," +
                          " CollegeAddress =@CollegeAddress," +
                          " CollegeContact = @CollegeContact," +
                          " CourseStartDate = @CourseStartDate," +
                          " CourseEndDate = @CourseEndDate," +
                          " FileNamePath = @FileNamePath "
                          + " WHERE CandidateEducationDetailsId = @CandidateEducationDetailsId AND CandidateId = @CandidateId "+
                          " DECLARE @Qualification VARCHAR(50)= '' SELECT TOP(1) @Qualification = CE.Course from CandidateEducationDetails CE left JOIN CandidatePifEducationList CP"+
                          " ON CP.Education=CE.Course where CandidateId = @CandidateId ORDER BY CP.EducationPriority DESC"+
                          " UPDATE Candidate SET Qualification = @Qualification WHERE CandidateId = @CandidateId";
                return conn.Execute(sql, candidateEducationDetails) > 0;
            }
        }

        public int InsertTrainings(CandidateTrainings candidateTrainings)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateTrainings "
                          + " (CandidateId,InstituteName, Trainings, Institute, TrainingStartDate, TrainingEndDate, Certifications) "
                          + " VALUES (@CandidateId,@InstituteName ,@Trainings, @Institute, @TrainingStartDate, @TrainingEndDate, @Certifications)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new { candidateTrainings.CandidateId, candidateTrainings.InstituteName, candidateTrainings.Trainings, candidateTrainings.Institute, candidateTrainings.TrainingStartDate, candidateTrainings.TrainingEndDate, candidateTrainings.Certifications }).FirstOrDefault();
                return result;
            }
        }

        public int DeleteTrainings(int CandidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateTrainings "
                          + " WHERE  CandidateId = @CandidateId";

                var result = conn.Execute(sql, new
                {
                    CandidateId = CandidateId
                });
                return result;
            }
        }

        public int DeleteTrainings(int CandidateId, int CandidateTrainingsId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateTrainings "
                          + " WHERE  CandidateId = @CandidateId and CandidateTrainingsId = @CandidateTrainingsId";

                var result = conn.Execute(sql, new
                {
                    CandidateId = CandidateId,
                    CandidateTrainingsId = CandidateTrainingsId
                });
                return result;
            }
        }

        public CandidateTrainings GetCandidateTrainings(int candidateId, int CandidateTrainingsId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateTrainingsId, CandidateId,InstituteName, Trainings, Institute, TrainingStartDate, TrainingEndDate, Certifications "
                          + " FROM CandidateTrainings WHERE CandidateId = @CandidateId and CandidateTrainingsId = @CandidateTrainingsId";
                var result = conn.Query<CandidateTrainings>(sql, new { CandidateId = @candidateId, CandidateTrainingsId = @CandidateTrainingsId });
                return result.FirstOrDefault();
            }
        }

        public List<CandidateTrainings> GetCandidateTrainings(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateTrainingsId, CandidateId,InstituteName ,Trainings, Institute, TrainingStartDate, TrainingEndDate, Certifications, IsDisabled "
                          + " FROM CandidateTrainings WHERE CandidateId = @CandidateId";
                var result = conn.Query<CandidateTrainings>(sql, new { CandidateId = @candidateId });
                return result.ToList();
            }
        }

        public bool UpdateCandidateTrainings(CandidateTrainings candidateTrainings)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateTrainings SET " +
                          " CandidateId = @CandidateId," +
                          " InstituteName=@InstituteName," +
                          " Trainings = @Trainings," +
                          " Institute = @Institute," +
                          " TrainingStartDate = @TrainingStartDate," +
                          " TrainingEndDate = @TrainingEndDate," +
                          " Certifications = @Certifications "
                          + " WHERE CandidateId = @CandidateId AND CandidateTrainingsId = @CandidateTrainingsId";
                return conn.Execute(sql, candidateTrainings) > 0;
            }
        }

        public int InsertEmploymentDetails(CandidateEmploymentDetails candidateEmploymentDetails)
        {
            Logger.Info("CandidateRepository : InsertEmploymentDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateEmploymentDetails "
                          + " (CandidateId, OrganizationName, OrganizationLocation, Designation, EmployeeCode, HumanResourceName, HumanResourceDesignation, HumanResourceContact,HumanResourceMail ,EmploymentStartDate, EmploymentEndDate, AnnualCompensation, ReasonToLeave, AgencyName, SeparationType, MobileNumberPrefix, MobileNumber, Manager) "
                          + " VALUES (@CandidateId, @OrganizationName, @OrganizationLocation, @Designation, @EmployeeCode, @HumanResourceName, @HumanResourceDesignation, @HumanResourceContact,@HumanResourceMail ,@EmploymentStartDate, @EmploymentEndDate, @AnnualCompensation, @ReasonToLeave, @AgencyName, @SeparationType, @MobileNumberPrefix, @MobileNumber, @Manager)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                          //" DECLARE @WorkExp INT = 0 SELECT @WorkExp =  SUM(DATEDIFF(MONTH,EmploymentStartDate,ISNULL(EmploymentEndDate,GETDATE()))) FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId" +
                          //" UPDATE Candidate SET WorkExperience = @WorkExp where CandidateId = @CandidateId";
                var result = conn.Query<int>(sql, new
                {
                    candidateEmploymentDetails.CandidateId,
                    candidateEmploymentDetails.OrganizationName,
                    candidateEmploymentDetails.OrganizationLocation,
                    candidateEmploymentDetails.Designation,
                    candidateEmploymentDetails.EmployeeCode,
                    candidateEmploymentDetails.HumanResourceName,
                    candidateEmploymentDetails.HumanResourceDesignation,
                    candidateEmploymentDetails.HumanResourceContact,
                    candidateEmploymentDetails.HumanResourceMail,
                    candidateEmploymentDetails.EmploymentStartDate,
                    candidateEmploymentDetails.EmploymentEndDate,
                    candidateEmploymentDetails.AnnualCompensation,
                    candidateEmploymentDetails.ReasonToLeave,
                    candidateEmploymentDetails.AgencyName,
                    candidateEmploymentDetails.SeparationType,
                    candidateEmploymentDetails.MobileNumberPrefix,
                    candidateEmploymentDetails.MobileNumber,
                    candidateEmploymentDetails.Manager,
                }).FirstOrDefault();
                return result;
            }
        }

        public void DeletePreviousEmployment(int candidateId)
        {
            Logger.Info("CandidateRepository : DeletePreviousEmployment");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId";
                var result = conn.Execute(sql, new
                {
                    CandidateId = candidateId
                });
            }
        }

        public void DeletePreviousEmployment(int candidateId, int employementId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                //var sql = "DELETE FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId AND CandidateEmploymentDetailsId = @CandidateEmploymentDetailsId"+
                //    " DECLARE @WorkExp INT = 0 SELECT @WorkExp =  SUM(DATEDIFF(MONTH,EmploymentStartDate,ISNULL(EmploymentEndDate,GETDATE()))) FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId" +
                //    " UPDATE Candidate SET WorkExperience = @WorkExp where CandidateId = @CandidateId";
                var sql =
                  "DECLARE @WorkExp INT = 0,																												 " +
                  "	       @Organization nvarchar(600) 																										 " +
                  "SELECT @Organization = OrganizationName											                                                         " +
                  "FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId	and CandidateEmploymentDetailsId = @CandidateEmploymentDetailsId		 " +
                  "Delete from CandidateReferences where CandidateId = @CandidateId AND Organization = @Organization										 " +
                  "DELETE FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId AND CandidateEmploymentDetailsId = @CandidateEmploymentDetailsId	 " +
                  "SELECT @WorkExp = SUM(DATEDIFF(MONTH,EmploymentStartDate,ISNULL(EmploymentEndDate,GETDATE())))											 " +
                  "FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId																			 " +
                  "UPDATE Candidate SET WorkExperience = @WorkExp where CandidateId = @CandidateId       													 ";

                var result = conn.Execute(sql, new
                {
                    CandidateId = candidateId,
                    CandidateEmploymentDetailsId = employementId
                });
            }
        }

        public void DeleteProfessionalReferences(int candidateId, string referenceId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM CandidateReferences WHERE CandidateId = @CandidateId AND Guid = @Guid";
                var result = conn.Execute(sql, new
                {
                    CandidateId = candidateId,
                    Guid = referenceId
                });
            }
        }

        public List<CandidateEmploymentDetails> GetCandidateEmploymentDetails(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateEmploymentDetailsId, CE.CandidateId, OrganizationName, OrganizationLocation, Designation, EmployeeCode, HumanResourceName, HumanResourceDesignation, HumanResourceContact,HumanResourceMail ,EmploymentStartDate, EmploymentEndDate, AnnualCompensation, ReasonToLeave,CE.IsDisabled,C.WorkExperience, AgencyName, SeparationType, MobileNumberPrefix, MobileNumber, Manager "
                          + " FROM CandidateEmploymentDetails CE INNER JOIN Candidate C ON C.CandidateId = CE.CandidateId WHERE CE.CandidateId = @CandidateId ";
                var result = conn.Query<CandidateEmploymentDetails>(sql, new { @CandidateId = candidateId }).ToList();
                return result;
            }
        }

        public CandidateEmploymentDetails GetCandidateEmploymentDetails(int candidateId, int previousEmployementId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId, CandidateEmploymentDetailsId, OrganizationName, OrganizationLocation, Designation, EmployeeCode, HumanResourceName, HumanResourceDesignation, HumanResourceContact,HumanResourceMail ,EmploymentStartDate, EmploymentEndDate, AnnualCompensation, ReasonToLeave, AgencyName, SeparationType, MobileNumberPrefix, MobileNumber, Manager"
                          + " FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId and CandidateEmploymentDetailsId = @CandidateEmploymentDetailsId ";
                return conn.Query<CandidateEmploymentDetails>(sql, new { @CandidateId = candidateId, @CandidateEmploymentDetailsId = previousEmployementId }).FirstOrDefault();
            }
        }

        public bool UpdateCandidateEmploymentDetails(CandidateEmploymentDetails candidateEmploymentDetails)
        {
            Logger.Info("CandidateRepository : UpdateCandidateEmploymentDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateEmploymentDetails SET " +
                          " CandidateId = @CandidateId," +
                          " OrganizationName = @OrganizationName," +
                          " OrganizationLocation = @OrganizationLocation," +
                          " Designation = @Designation," +
                          " EmployeeCode = @EmployeeCode," +
                          " HumanResourceName = @HumanResourceName," +
                          " HumanResourceDesignation = @HumanResourceDesignation," +
                          " HumanResourceContact = @HumanResourceContact, " +
                          " HumanResourceMail=@HumanResourceMail," +
                          " EmploymentStartDate = @EmploymentStartDate," +
                          " EmploymentEndDate = @EmploymentEndDate," +
                          " AnnualCompensation = @AnnualCompensation," +
                          " ReasonToLeave = @ReasonToLeave, " +
                          " AgencyName = @AgencyName, " +
                          " SeparationType = @SeparationType, " +
                          " MobileNumberPrefix = @MobileNumberPrefix, " +
                          " MobileNumber = @MobileNumber, " +
                          " Manager = @Manager " +
                          " WHERE CandidateEmploymentDetailsId = @CandidateEmploymentDetailsId AND  CandidateId = @CandidateId "+
                          " DECLARE @WorkExp INT = 0 SELECT @WorkExp =  SUM(DATEDIFF(MONTH,EmploymentStartDate,ISNULL(EmploymentEndDate,GETDATE()))) FROM CandidateEmploymentDetails WHERE CandidateId = @CandidateId"+
                          " UPDATE Candidate SET WorkExperience = @WorkExp where CandidateId = @CandidateId";
                return conn.Execute(sql, candidateEmploymentDetails) > 0;
            }
        }

        public int InsertReferences(int candidateId, CandidateReferences candidateReferences)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                if (!string.IsNullOrWhiteSpace(candidateReferences.Name))
                {
                    var sql = "INSERT INTO CandidateReferences "
                              + " (CandidateId, ReferenceTypeId, Name, FromDate,ToDate, Designation, Organization, Email, Mobile, AlternateNumber, Guid) "
                              + " VALUES (@CandidateId, @ReferenceTypeId, @Name, @FromDate,@ToDate ,@Designation, @Organization, @Email, @Mobile, @AlternateNumber,@Guid)"
                              + " SELECT CAST(SCOPE_IDENTITY() as int)";
                    var result = conn.Query<int>(sql, new
                    {
                        candidateId,
                        candidateReferences.ReferenceTypeId,
                        candidateReferences.Name,
                        candidateReferences.FromDate,
                        candidateReferences.ToDate,
                        candidateReferences.Designation,
                        candidateReferences.Organization,
                        candidateReferences.Email,
                        candidateReferences.Mobile,
                        candidateReferences.AlternateNumber,
                        candidateReferences.Guid
                    }).FirstOrDefault();
                    return result;
                }
                else
                {
                    return 0;
                }
            }
        }

        public List<CandidateReferences> GetCandidateReferenceses(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateId, Name, FromDate,ToDate, Designation, Organization, Email, Mobile, AlternateNumber, Guid, ReferenceTypeId "
                          + " FROM CandidateReferences WHERE CandidateId = @CandidateId";
                var result = conn.Query<CandidateReferences>(sql, new { @CandidateId = candidateId }).ToList();
                return result;
            }
        }

        public List<CandidateReferences> GetCandidateReferenceDetails(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateReferencesId, CandidateId, ReferenceTypeId, Name, FromDate,ToDate, Designation, Organization, Email, Mobile, AlternateNumber, Guid "
                          + " FROM CandidateReferences WHERE CandidateId = @CandidateId";
                var result = conn.Query<CandidateReferences>(sql, new { @CandidateId = candidateId }).ToList();
                return result;
            }
        }

        public List<CandidateReferences> GetCandidateReferenceDetails(int candidateId, string referenceId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateReferencesId, CandidateId, ReferenceTypeId, Name, FromDate,ToDate, Designation, Organization, Email, Mobile, AlternateNumber, Guid"
                          + " FROM CandidateReferences WHERE CandidateId = @CandidateId and Guid = @Guid";
                var result = conn.Query<CandidateReferences>(sql, new { @CandidateId = candidateId, @Guid = referenceId }).ToList();
                return result;
            }
        }

        //Todo
        public void GetCandidateDocumentDetails(int candidateId)
        {
            //using (var conn = SqlConnectionFactory.CreateConnection())
            //{
            //    var sql = "SELECT CandidateReferencesId, CandidateId, ReferenceTypeId, Name, Duration, Designation, Organization, Email, Mobile, AlternateNumber "
            //              + " FROM CandidateReferences WHERE CandidateId = @CandidateId";
            //    var result = conn.Query<CandidateReferences>(sql, new { @CandidateId = candidateId }).ToList();
            //    return result;
            //}
        }


        public bool UpdateCandidateReferenceses(int candidateId, CandidateReferences candidateReferences)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "UPDATE CandidateReferences SET " +
                          " CandidateId = @CandidateId," +
                          " Name = @Name," +
                          " FromDate = @FromDate," +
                          " ToDate=@ToDate," +
                          " Designation = @Designation," +
                          " Organization = @Organization," +
                          " Email = @Email," +
                          " Mobile = @Mobile," +
                          " AlternateNumber = @AlternateNumber "
                          + " WHERE Guid = @Guid AND ReferenceTypeId = @ReferenceTypeId AND CandidateId = @CandidateId";
                return conn.Execute(sql, new
                {
                    CandidateId = candidateId,
                    Name = candidateReferences.Name,
                    FromDate = candidateReferences.FromDate,
                    ToDate = candidateReferences.ToDate,
                    Designation = candidateReferences.Designation,
                    Organization = candidateReferences.Organization,
                    Email = candidateReferences.Email,
                    Mobile = candidateReferences.Mobile,
                    AlternateNumber = candidateReferences.AlternateNumber,
                    Guid = candidateReferences.Guid,
                    ReferenceTypeId = candidateReferences.ReferenceTypeId
                }) > 0;
            }
        }
        
        //public int InsertDocumentDetails(CandidateDocuments candidateDocuments)
        //{

        //}
        public int InsertAdditionalDetails(CandidateAdditionalDetails candidateAdditionalDetails)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateAddtionalDetails "
                          + " (CandidateId, VisaDenial, VisaDenialDetails, OverseasAssignment,OverseasAssignmentDetails, EmidsFriendsRelatives, EmidsFriendsRelativesDetails, Illness, IllnessDetails, Prosecution,"
                          + "  ProsecutionDetails, OtherEmployerCommittment, OtherEmployerCommittmentDetails, TravelAbroad,TravelAbroadDetails, TravelAbroadDuration) "
                          + " VALUES (@CandidateId, @VisaDenial, @VisaDenialDetails, @OverseasAssignment, @OverseasAssignmentDetails, @EmidsFriendsRelatives, @EmidsFriendsRelativesDetails, @Illness, @IllnessDetails, @Prosecution,"
                          + "  @ProsecutionDetails, @OtherEmployerCommittment, @OtherEmployerCommittmentDetails, @TravelAbroad, @TravelAbroadDetails, @TravelAbroadDuration)"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new
                {
                    candidateAdditionalDetails.CandidateId,
                    candidateAdditionalDetails.VisaDenial,
                    candidateAdditionalDetails.VisaDenialDetails,
                    candidateAdditionalDetails.OverseasAssignment,
                    candidateAdditionalDetails.OverseasAssignmentDetails,
                    candidateAdditionalDetails.EmidsFriendsRelatives,
                    candidateAdditionalDetails.EmidsFriendsRelativesDetails,
                    candidateAdditionalDetails.Illness,
                    candidateAdditionalDetails.IllnessDetails,
                    candidateAdditionalDetails.Prosecution,
                    candidateAdditionalDetails.ProsecutionDetails,
                    candidateAdditionalDetails.OtherEmployerCommittment,
                    candidateAdditionalDetails.OtherEmployerCommittmentDetails,
                    candidateAdditionalDetails.TravelAbroad,
                    candidateAdditionalDetails.TravelAbroadDetails,
                    candidateAdditionalDetails.TravelAbroadDuration
                }).FirstOrDefault();
                return result;
            }

        }

        public CandidateAdditionalDetails GetCandidateAdditionalDetails(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " SELECT CandidateAddtionalDetailsId, CandidateId, VisaDenial, VisaDenialDetails, OverseasAssignment,OverseasAssignmentDetails, EmidsFriendsRelatives, EmidsFriendsRelativesDetails, Illness, IllnessDetails, Prosecution,"
                          + "  ProsecutionDetails, OtherEmployerCommittment, OtherEmployerCommittmentDetails, TravelAbroad,TravelAbroadDetails, TravelAbroadDuration "
                          + " FROM CandidateAddtionalDetails WHERE CandidateId = @CandidateId";
                var result = conn.Query<CandidateAdditionalDetails>(sql, new { @CandidateId = candidateId }).FirstOrDefault();
                return result;
            }
        }

        public bool UpdateCandidateDocumentDetails(CandidateDocuments candidateDocumentDetails, Candidate candidate)
        {
            Logger.Info("CandidateRepository : UpdateCandidateDocumentDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE Candidate SET " +

                          " Infonavit = @Infonavit," +

                            " Visa = @Visa," +

                          " StateTaxForm = @StateTaxForm," +

                          " W_4 = @W_4," +

                          " DirectDepositForm = @DirectDepositForm," +

                          " I_94 = @I_94," +

                          " VoidedCheque = @VoidedCheque," +

                          "CandidateType = @CandidateType," +

                          "ssn = @ssn" +

                          " WHERE CandidateAdminId= @CandidateAdminId";

                return conn.Execute(sql, candidate) > 0;
            }
        }
        public bool UpdateCandidateAdditionalDetails(CandidateAdditionalDetails candidateAdditionalDetails)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " UPDATE CandidateAddtionalDetails SET " +

                          " VisaDenial = @VisaDenial," +
                          " VisaDenialDetails = @VisaDenialDetails," +
                          " OverseasAssignment = @OverseasAssignment," +
                          " OverseasAssignmentDetails = @OverseasAssignmentDetails," +
                          " EmidsFriendsRelatives = @EmidsFriendsRelatives," +
                          " EmidsFriendsRelativesDetails = @EmidsFriendsRelativesDetails," +
                          " Illness = @Illness," +
                          " IllnessDetails = @IllnessDetails," +
                          " Prosecution = @Prosecution," +
                          " ProsecutionDetails = @ProsecutionDetails," +
                          " OtherEmployerCommittment = @OtherEmployerCommittment," +
                          " OtherEmployerCommittmentDetails = @OtherEmployerCommittmentDetails," +
                          " TravelAbroad = @TravelAbroad," +
                          " TravelAbroadDetails = @TravelAbroadDetails," +
                          " TravelAbroadDuration = @TravelAbroadDuration " +
                          " WHERE CandidateAddtionalDetailsId = @CandidateAddtionalDetailsId";
                return conn.Execute(sql, candidateAdditionalDetails) > 0;
            }
        }

        public NewCandidate CheckPIFormLinkExists(string emailAddress)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT TOP 1 CAST(UniqueKey AS VARCHAR(255)) As UniqueId, ExpiryDate FROM dbo.CandidateAdmin WHERE CandidateEmail = @emailAddress"
                          + " AND CONVERT(date, getdate()) <= ExpiryDate "
                          + " ORDER BY CandidateAdminId DESC";
                var result = conn.Query<NewCandidate>(sql, new { emailAddress }).FirstOrDefault();
                return result;
            }
        }

        public void CreatePIFormLink(NewCandidate model)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateAdmin ([CandidateName], [CandidateEmail], [UniqueKey], [EmployeeTypeId], [AccountId], [CreatedDate], [ExpiryDate], [IsLocked], [IsFinalized], [Status])"
                          + " VALUES (@Name, @EmailAddress, @UniqueId, @EmployeeTypeId, @AccountId, @CreatedDate, @ExpiryDate, @IsLocked, @IsFinalized, @Status) ";
                conn.Execute(sql, new { model.Name, model.EmailAddress, model.UniqueId, model.EmployeeTypeId, model.AccountId, model.CreatedDate, model.ExpiryDate, model.IsLocked, model.IsFinalized, model.Status });
            }
        }

        public List<PIFValidationMessages> GetCandidatePIFTabValidations(int CandidateAdminId)
        {
            Logger.Info("CandidateRepository : GetCandidatePIFTabValidations");
            var pifFormValidations = new List<PIFValidationMessages>();
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var procName = "Usp_CandidatePIFormValidations @CandidateAdminId";
                return conn.Query<PIFValidationMessages>(procName, new { CandidateAdminId }).ToList();
            }
        }
        public List<PIFValidationMessagesUSA> GetCandidatePIFTabValidationsUSA(int CandidateAdminId)
        {
            Logger.Info("CandidateRepository : GetCandidatePIFTabValidationsUSA");
            var pifFormValidations = new List<PIFValidationMessagesUSA>();
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var procName = "Usp_CandidatePIFormValidations_USA @CandidateAdminId";
                return conn.Query<PIFValidationMessagesUSA>(procName, new { CandidateAdminId }).ToList();
            }
        }

        public List<NewCandidateDetail> GetCandidateSearchList(CandidateFilterData filterData)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "DECLARE @Count int " +
                    "SELECT @Count=Count(*) "
                            + " FROM [dbo].[CandidateAdmin] CA LEFT JOIN [dbo].[Candidate] C ON CA.CandidateAdminId = C.CandidateAdminId "
                            + " WHERE "
                            + " (@Name IS NULL OR CA.CandidateName LIKE '%' + @Name + '%')	AND "
                            + " (@EmailAddress IS NULL OR CA.CandidateEmail LIKE '%' + @EmailAddress + '%')	AND "
                            + " (@FromDate IS NULL OR @ToDate IS NULL OR CA.CreatedDate BETWEEN @FromDate AND @ToDate) AND "
                            + " (@Status IS NULL OR CA.Status = @Status) "

                            + " Select a.*,@Count as TotalCount from (SELECT ROW_NUMBER() OVER (ORDER BY CA.CandidateAdminId desc) RowNumber,CA.CandidateAdminId AS CandidateId "
                            + ",CA.CandidateName, CA.CandidateEmail, CA.CreatedDate, CA.ExpiryDate, CA.Status "
                            + " FROM [dbo].[CandidateAdmin] CA LEFT JOIN [dbo].[Candidate] C ON CA.CandidateAdminId = C.CandidateAdminId "
                            + " WHERE "
                            + " (@Name IS NULL OR CA.CandidateName LIKE '%' + @Name + '%')	AND "
                            + " (@EmailAddress IS NULL OR CA.CandidateEmail LIKE '%' + @EmailAddress + '%')	AND "
                            + " (@FromDate IS NULL OR @ToDate IS NULL OR CA.CreatedDate BETWEEN @FromDate AND @ToDate) AND "
                            + " (@Status IS NULL OR CA.Status = @Status)) a where a.RowNumber>=(((@PageIndex - 1) * @PageSize) + 1) AND a.RowNumber<=(@PageIndex  * @PageSize)"
                            ;
                var result = conn.Query<NewCandidateDetail>(sql, new { filterData.Name, filterData.EmailAddress, filterData.FromDate, filterData.ToDate, filterData.Status, filterData.PageIndex, filterData.PageSize }).ToList();
                return result;
            }
        }

        public List<Account> GetAccountList()
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT Id, Name FROM [dbo].[CandidatePIFAccountMaster]";
                var result = conn.Query<Account>(sql);
                return result.ToList();
            }
        }

        public AccountMenu GetMenuItems(int candidateAdminId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT AMM.AccountId, AMM.DisplayEducationTab, AMM.DisplayEmploymentTab, AMM.NoOfEmployment, AMM.DisplayReferenceTab, AMM.NoOfReference, AMM.DisplayAddressButton, AMM.NumberOfAddresses "
                        + "FROM dbo.CandidateAdmin CA "
                        + " INNER JOIN dbo.CandidateAccountMenuMapping AMM ON AMM.AccountId = CA.AccountId "
                        + " WHERE CA.CandidateAdminId = @CandidateAdminId; ";
                var result = conn.Query<AccountMenu>(sql, new { CandidateAdminId = candidateAdminId }).FirstOrDefault();
                return result;
            }
        }

        public int GetMaxEmployeeID(string location, string empType, string empPrefix)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var templocation = location;
                var tempEmpType = empType;
                var tempPrefix = empPrefix;

                var sql = " select case when LEN(cast(ISNULL(MAX(cast(REPLACE(EmpeMidsID,@tempPrefix,'') as int)),0)+1 as varchar))=1"
                          + " then RIGHT('00'+cast(ISNULL(MAX(cast(REPLACE(EmpeMidsID,@tempPrefix,'') as int)),0)+1 as varchar),8) "
                          + " when LEN(cast(ISNULL(MAX(cast(REPLACE(EmpeMidsID,@tempPrefix,'') as int)),0)+1 as varchar))=2"
                          + " then RIGHT('0'+cast(ISNULL(MAX(cast(REPLACE(EmpeMidsID,@tempPrefix,'') as int)),0)+1 as varchar),8)"
                          + " else cast(ISNULL(MAX(cast(REPLACE(EmpeMidsID,@tempPrefix,'') as int)),0)+1 as varchar) end"
                          + " from EmployeeMaster where EmpType=@tempEmpType and EmpLocation=@templocation";

                var result = conn.Query<int>(sql, new
                {
                    tempPrefix,
                    tempEmpType,
                    templocation,

                });
                return result.FirstOrDefault();
            }
        }

        public int InsertCandidateDetailsToEmpMaster(CandidateViewModel candidate, string location, string empType, string empPrefix)
        {
            int maxEmpID = GetMaxEmployeeID(location, empType, empPrefix);
            string newEmpEmidsId = "";
            if (maxEmpID > 0)
            {
                newEmpEmidsId = empPrefix + Convert.ToString(maxEmpID);
            }

            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " INSERT INTO EmployeeMaster "
                          + " (EmpEmidsID,CommonName,EmpLocation,EmpType, EmpAnniversaryDate, EmpBloodGroup, EmpDateOfBirth, EmpGender, Emp_MaritalStatus, EmpQualification1, EmpTotalExperience, "
                          + "  EmpPAN, EmpPassportNo, EmpPassportExpiryDate, EmpVisa,EmpVisaExpDate,EmpPersonalEmailID,EmpPersonalCellNo,"
                          + "  EmpEmergencyPhone,Pcity,PPincode,PState,PCountry,EmpLandMark,EmpPermanentAddress,EmpDependant1,EmpDependant1DateOfBirth,"
                          + "  EmpDependant1Gender,EmpDependant1Relation,EmpDependant2,EmpDependant2DateOfBirth,EmpDependant2Gender,EmpDependant2Relation,"
                          + "  EmpDependant3,EmpDependant3DateOfBirth,EmpDependant4,EmpDependant4DateOfBirth,EmpDependant5,EmpDependant5DateOfBirth) "

                          + " VALUES (@newEmpEmidsId,@CommonName,@emplocation,@createEmpType, @AnniversaryDate, @BloodGroup, @BirthDate, @Gender, @MaritalStatus, @Qualification, @WorkExperience,"
                          + "  @PanCardNumber, @PassportNumber, @PassportExpiry,@VisaType,@VisaExpiry,@EmailAddress,@MobileNumberPrefix+@MobileNumber,"
                          + "  @EmergencyContact,@City,@PinCode,@State,@Country,@Landmark,@Address,@FatherName,@FatherBirthDate,"
                          + "  @fatherGender,@fatherrelation,@MotherName,@MotherBirthDate,@motherGender,@motherrelation,"
                          + "  @SpouseName,@SpouseBirthDate,@FirstChildName,@FirstChildBirthDate,@SecondChildName,@SecondChildBirthDate)";
                var CommonName = candidate.PersonalInformationEntity.FirstName + candidate.PersonalInformationEntity.MiddleName +
                               candidate.PersonalInformationEntity.LastName;
                var fatherGender = "M";
                var fatherrelation = "Father";
                var motherGender = "F";
                var motherrelation = "Mother";
                var emplocation = location;
                var createEmpType = empType;
                return conn.Execute(sql, new
                {
                    newEmpEmidsId,
                    CommonName,
                    emplocation,
                    createEmpType,
                    candidate.PersonalInformationEntity.AnniversaryDate,
                    candidate.PersonalInformationEntity.BloodGroup,
                    candidate.PersonalInformationEntity.BirthDate,
                    candidate.PersonalInformationEntity.Gender,
                    candidate.PersonalInformationEntity.MaritalStatus,
                    candidate.PersonalInformationEntity.Qualification,
                    candidate.PersonalInformationEntity.WorkExperience,
                    candidate.PersonalInformationEntity.PanCardNumber,
                    candidate.PersonalInformationEntity.PassportNumber,
                    candidate.PersonalInformationEntity.PassportExpiry,
                    candidate.PersonalInformationEntity.VisaDetails.FirstOrDefault().VisaType,
                    candidate.PersonalInformationEntity.VisaDetails.FirstOrDefault().VisaExpiry,
                    candidate.ContactInfoEntity.EmailAddress,
                    candidate.ContactInfoEntity.MobileNumberPrefix,
                    candidate.ContactInfoEntity.MobileNumber,
                    candidate.ContactInfoEntity.EmergencyContact,
                    candidate.ContactInfoEntity.PermanentAddress.City,
                    candidate.ContactInfoEntity.PermanentAddress.PinCode,
                    candidate.ContactInfoEntity.PermanentAddress.State,
                    candidate.ContactInfoEntity.PermanentAddress.Country,
                    candidate.ContactInfoEntity.PermanentAddress.Landmark,
                    candidate.ContactInfoEntity.PermanentAddress.Address,
                    candidate.PersonalInformationEntity.FatherName,
                    candidate.PersonalInformationEntity.FatherBirthDate,
                    fatherGender,
                    fatherrelation,
                    candidate.PersonalInformationEntity.MotherName,
                    candidate.PersonalInformationEntity.MotherBirthDate,
                    motherGender,
                    motherrelation,
                    candidate.PersonalInformationEntity.SpouseName,
                    candidate.PersonalInformationEntity.SpouseBirthDate,
                    candidate.PersonalInformationEntity.FirstChildName,
                    candidate.PersonalInformationEntity.FirstChildBirthDate,
                    candidate.PersonalInformationEntity.SecondChildName,
                    candidate.PersonalInformationEntity.SecondChildBirthDate,
                });
                // return result;
            }

        }

        public bool SaveDocumentInfo(int candidateId, string name, string[] item,int MidwayDocumentDetailsId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " INSERT INTO CandidateDocumentDetails "
                          + " (CandidateId, CandidateName,  FileType, FilePath, FileName,MidwayDocumentDetailsId) "
                          + " VALUES (@CandidateId, @Name, @FileType, @FilePath, @FileName,@MidwayDocumentDetailsId)";
                string filePath = item[0];
                string filetype = item[1];
                string fileName = item[2];
                int Id = item.Count() == 4 ? Convert.ToInt32(item[3]) : 0;
                MidwayDocumentDetailsId = Id > 0 ? Id : MidwayDocumentDetailsId;
                var result = conn.Execute(sql, new
                {
                    candidateId,
                    name,
                    filetype,
                    filePath,
                    fileName,
                    MidwayDocumentDetailsId,
                });
            }
            return true;
        }

        public bool DeleteDocumentInfo(int candidateId, string filepath, string filename)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = " DELETE FROM CandidateDocumentDetails "
                          + " WHERE candidateId = @candidateId and filename = @fileName";


                var result = conn.Execute(sql, new
                {
                    candidateId,
                    filename,
                });
            }
            return true;
        }
        public List<CandidateEducationDetails> GetHighestDegreeList()
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [CourseId],[Course] from [dbo].[Candidate_HighestDegree]";
                var result = conn.Query<CandidateEducationDetails>(sql);
                return result.ToList();
            }
        }


        public List<CandidateDocuments> GetDocumentInfo(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {

                var sql = "SELECT CandidateId,CandidateName,FileType, FilePath, FileName, MidwayDocumentDetailsId FROM [dbo].[CandidateDocumentDetails] WHERE CandidateId = @candidateId group by filetype,filepath,filename,CandidateId,CandidateName,MidwayDocumentDetailsId";
                var result = conn.Query<CandidateDocuments>(sql, new { candidateId });
                return result.ToList();


            }
        }
        public List<CandidateDocuments> GetDocumentInfo(int candidateId, int MidwayDocumentDetailsId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {

                var sql = "SELECT CandidateId,CandidateName,FileType, FilePath, FileName FROM [dbo].[CandidateDocumentDetails] WHERE CandidateId = @candidateId AND MidwayDocumentDetailsId = @MidwayDocumentDetailsId group by filetype,filepath,filename,CandidateId,CandidateName";
                var result = conn.Query<CandidateDocuments>(sql, new { @candidateId = candidateId, @MidwayDocumentDetailsId = MidwayDocumentDetailsId });
                return result.ToList();


            }
        }

        public IEnumerable<CandidatePifComment> GetComments(int candidateAdminId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [ID],[CandidateAdminId],[Comments],[CandidateStatus],[IsActive],[ApprovedDate],[EditedBy]"
                    + "From CandidateApprovalHistory where CandidateAdminId=@CandidateAdminId";
                var result = conn.Query<CandidatePifComment>(sql, new { @CandidateAdminId = candidateAdminId });
                return result;
            }
        }

        public List<State> GetStateList()
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [Id],[Name] from [dbo].[CandidatePIFStates]";
                var result = conn.Query<State>(sql);
                return result.ToList();
            }
        }

        public List<EducationMaster> GetEducationList()
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [Id],[Education],[EducationCategory] from [dbo].[CandidatePifEducationList]";
                var result = conn.Query<EducationMaster>(sql);
                return result.ToList();
            }
        }

        public int ValidateCanidateEmploymentDates(int candidateId, int previousEmployementId, DateTime startDate, DateTime? endDate)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "  select COUNT(*)  from CandidateEmploymentDetails where   CandidateId = @CandidateId"
                    + " and  (Convert(Date,EmploymentEndDate) >= Convert(Date,@NewEmploymentStartDate) OR EmploymentEndDate IS NULL)"
                    + " and Convert(Date,EmploymentStartDate) <= Convert(Date,ISNULL(@NewEmploymentEndDate,GETDATE())) and CandidateEmploymentDetailsId != @previousEmployementId ";
                var result = conn.ExecuteScalar<int>(sql, new { @CandidateId = candidateId, @previousEmployementId = previousEmployementId, @NewEmploymentStartDate = startDate, @NewEmploymentEndDate = endDate });
                return result;
            }
        }

        public int InsertWriteUpFormDetails(CandidateWriteupEntity CandidateWriteupFormDetails)
        {
            Logger.Info("CandidateRepository : InsertWriteUpFormDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateWriteUpFormDetails"
                          + " (CandidateId,CandidateName,DateOfBirth,Designation,WorkProfile,EducationalQualification,ProfessionalExperience,InspirationNames,ReasonForGetInspired,FreeTimePreferences,WildestThing,UltimateDreamInLife,AboutFamily,CreatedDate ) "
                          + " VALUES (@CandidateId, @CandidateName, @DateOfBirth, @Designation, @WorkProfile, @EducationalQualification, @ProfessionalExperience, @InspirationNames,@ReasonForGetInspired ,@FreeTimePreferences,@WildestThing, @UltimateDreamInLife, @AboutFamily, GETDATE() )"
                          + " SELECT CAST(SCOPE_IDENTITY() as int)";
                var result = conn.Query<int>(sql, new
                {
                    CandidateWriteupFormDetails.CandidateId,
                    CandidateWriteupFormDetails.CandidateName,
                    CandidateWriteupFormDetails.DateOfBirth,
                    CandidateWriteupFormDetails.Designation,
                    CandidateWriteupFormDetails.WorkProfile,
                    CandidateWriteupFormDetails.EducationalQualification,
                    CandidateWriteupFormDetails.ProfessionalExperience,
                    CandidateWriteupFormDetails.InspirationNames,
                    CandidateWriteupFormDetails.ReasonForGetInspired,
                    CandidateWriteupFormDetails.FreeTimePreferences,
                    CandidateWriteupFormDetails.WildestThing,
                    CandidateWriteupFormDetails.UltimateDreamInLife,
                    CandidateWriteupFormDetails.AboutFamily
                }).FirstOrDefault();
                return result;
            }
        }
        public CandidateWriteupEntity GetWriteUpFormDetails(int candidateId)
        {
            Logger.Info("CandidateRepository : GetWriteUpFormDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "SELECT CandidateWriteUpFormId,CandidateId,CandidateName,DateOfBirth,Designation,WorkProfile,EducationalQualification,ProfessionalExperience,InspirationNames,ReasonForGetInspired,FreeTimePreferences,WildestThing,UltimateDreamInLife,AboutFamily,CreatedDate"
                          + " FROM CandidateWriteUpFormDetails WHERE CandidateId = @CandidateId ";
                var result = conn.Query<CandidateWriteupEntity>(sql, new { CandidateId = candidateId });
                return result.FirstOrDefault();
            }
        }
        public CandidateWriteupEntity UpdateWriteUpFormDetails(int candidateId, CandidateWriteupEntity CandidateWriteupFormDetails)
        {
            Logger.Info("CandidateRepository : UpdateWriteUpFormDetails");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "UPDATE CandidateWriteUpFormDetails SET Designation = @Designation,WorkProfile = @WorkProfile,EducationalQualification = @EducationalQualification,ProfessionalExperience = @ProfessionalExperience,InspirationNames = @InspirationNames,ReasonForGetInspired = @ReasonForGetInspired,FreeTimePreferences = @FreeTimePreferences,WildestThing = @WildestThing,UltimateDreamInLife = @UltimateDreamInLife,AboutFamily = @AboutFamily"
                          + " WHERE CandidateWriteUpFormId = @CandidateWriteUpFormId ";
                var result = conn.Query<CandidateWriteupEntity>(sql, new { 
                                                                           @CandidateWriteUpFormId = CandidateWriteupFormDetails.CandidateWriteUpFormId,
                                                                           @Designation = CandidateWriteupFormDetails.Designation,
                                                                           @WorkProfile = CandidateWriteupFormDetails.WorkProfile,
                                                                           @EducationalQualification = CandidateWriteupFormDetails.EducationalQualification,
                                                                           @ProfessionalExperience = CandidateWriteupFormDetails.ProfessionalExperience,
                                                                           @InspirationNames = CandidateWriteupFormDetails.InspirationNames,
                                                                           @ReasonForGetInspired = CandidateWriteupFormDetails.ReasonForGetInspired,
                                                                           @FreeTimePreferences = CandidateWriteupFormDetails.FreeTimePreferences,
                                                                           @WildestThing = CandidateWriteupFormDetails.WildestThing,
                                                                           @UltimateDreamInLife = CandidateWriteupFormDetails.UltimateDreamInLife,
                                                                           @AboutFamily = CandidateWriteupFormDetails.AboutFamily
                });
                return result.FirstOrDefault();
            }
        }

        public void InsertCandidateSubmittedHistory(CandidateSubmittedHistory candidateSubmittedHistory)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO CandidateSubmittedHistory"
                + " VALUES (@CandidateAdminId,@SubmittedDate)";
                conn.Execute(sql, new { @CandidateAdminId = candidateSubmittedHistory.CandidateAdminId,
                                        @SubmittedDate = candidateSubmittedHistory.SubmittedDate
                });
            }
        }

        public bool GetResignationLetterUploaded(int candidateId)
        {
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "select count(1) from CandidateDocumentDetails where FileType like '%ResignationLetter%' AND CandidateId = @CandidateId ";
                var result = conn.ExecuteScalar<bool>(sql, new { @CandidateId = candidateId });
                return result;
            }
        }

        public List<Candidate> GetNationalIdentifierList(string country)
        {
            Logger.Info("CandidateRepository : GetNationalIdentifierList");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [NationalidentifierId],[National_identifier_Type] from [dbo].[Candidate_NatIdLookup] where Country =  '" + country + "'";
                var result = conn.Query<Candidate>(sql);
                return result.ToList();
            }
        }

        public List<Candidate> GetEthinicityList()
        {
            Logger.Info("CandidateRepository : GetEthinicityList");
            using (var conn = SqlConnectionFactory.CreateConnection())
            {
                var sql = "Select [EthinicityId],[Ethinicity] from [dbo].[Candidate_Ethnicity]";
                var result = conn.Query<Candidate>(sql);
                return result.ToList();
            }
        }
    }
}
