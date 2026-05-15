using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;

namespace ARC.PIForm.Model
{
    public class Enums
    {
        public enum AddressTypes
        {
            Current,
            Permanent,
            Other,
            Shipment
        }

        public enum Statuses
        {
            Created,
            InProgress,
            Submitted,
            Approved,
            Rejected,
            EmployeeCreated

        }

        public enum ReferenceTye
        {
            References1 = 1,
            References2,
            References3,
        }

        public enum EmployeeType
        {
            Employee = 1,
            Contract
        }

        public enum LinkValidationMessage
        {
            [Description("The link is invalid for edit. Please contact the HR team.")]
            Invalid,
            [Description("The session has been expired for edit.")]
            SessionExpired,
            [Description("The link is locked for edit. Please contact the HR team to unlock.")]
            Locked,
            [Description("The link is deleted. Please contact the HR team.")]
            Deleted,
            [Description("The link has been expired for edit. Please contact the HR team to edit.")]
            Expired,
            [Description("The details have already been submitted. Please contact the HR team to edit.")]
            Submitted
        }

        public enum ResponseMessages
        {
            [Description("Saved successfully.")]
            Success,
            [Description("Deleted successfully.")]
            Delete
        }

        public enum PIFTabs
        {
            PersonalInformation = 1,
            ContactInformation,
            EducationalDetails,
            PreviousEmploymentDetails,
            References,
            AdditionalDetails,
            DocumentDetails,
            Review
        }

    }
}
