using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARC.PIForm.Model.Entities;

namespace ARC.PIForm.Service.Interfaces
{
    public interface ICandidateService
    {
        CandidateAdmin IsUniqeIdentifierValid(string guid);
        PersonalInformationEntity InsertCandidate(PersonalInformationEntity personalInformation, int candidateAdminId, int candidateId);
        SPCPersonalInformationEntity InsertCandidate(SPCPersonalInformationEntity personalInformation, int candidateAdminId, int candidateId);
        bool UpdateCandidate(Candidate candidate, int candidateId);
        bool UpdateCandidate(CandidateSPC candidate, int candidateId);
        CandidateViewModel GetCandidateDetails(int candidateId);
        ContactInfoEntity InsertContactDetails(ContactInfoEntity contactInfoEntity, int candidateId);

        EducationalDetailsEntity InsertEducationalDetails(List<TrainingsEntity> trainings, List<EducationEntity> educations, int candidateId);

        PreviousEmploymentDetails InsertPreviousEmployment(List<PreviousEmploymentEntity> previousEmployments, int candidateId);

        ReferenceDetails InsertUpdateReferenceDetails(ReferenceDetails referenceDetails, int candidateId);
        AdditionalDetailsEntity InsertAdditionalDetails(AdditionalDetailsEntity additionalDetailsEntity, int candidateId);
        string GetCandidatePIFormUrl(ref NewCandidate model);
        List<NewCandidateDetail> GetCandidateSearchList(CandidateFilterData filterData);

        AdditionalDetailsEntity GetCandidateAdditionalDetails(int candidateId);

        bool UpdateCandidateAdditionalDetails(int candidateId, AdditionalDetailsEntity additionalDetailsEntity);

        List<Account> GetAccountList();

        AccountMenu GetMenuItems(int candidateAdminId);
        CandidateAdmin GetCandidateLocation(int candidateAdminId);

    }
}
