using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
//using System.Web.Mvc;



namespace ARC.PIForm.Model.Helpers
{
    public class NotEqualAttribute : ValidationAttribute
    {
        public string OtherProperty { get; private set; }

        public NotEqualAttribute(string otherProperty)
        {
            OtherProperty = otherProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(OtherProperty);
            if (property == null)
            {
                return new ValidationResult(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        "{0} is unknown property",
                        OtherProperty
                    )
                );
            }
            var otherValue = property.GetValue(validationContext.ObjectInstance, null);
            if (object.Equals(value, otherValue))
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            return null;

        }
    }

    public class ConditionalRequiredAttribute : ValidationAttribute
    {
        public string OtherProperty { get; private set; }

        public int Check { get; private set; }

        public ConditionalRequiredAttribute(string otherProperty, int check)
        {
            OtherProperty = otherProperty;
            Check = check;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(OtherProperty);
            if (property == null)
            {
                return new ValidationResult(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        "{0} is unknown property",
                        OtherProperty
                    )
                );
            }
            var otherValue = Convert.ToInt32(property.GetValue(validationContext.ObjectInstance, null));

            if (otherValue == Check && String.IsNullOrWhiteSpace(Convert.ToString(value)))
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            return null;
        }
    }
}
