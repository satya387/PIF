using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ARC.PIForm.Model.Entities
{
    public class SPCCandidateViewModel
    {
        public SPCPersonalInformationEntity CandidateDetails { get; set; }
        public List<PIFValidationMessages> PIFCanidateValidations { get; set; }
        public CandidateDocumentsEntity Documents { get; set; }
    }

}
