using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace InventoryOfThings.Shared.Helper
{
    public class CustomValidatorForAmountRent : ValidationAttribute
    {
        private readonly string _OtherProperty;

        public CustomValidatorForAmountRent(string otherProperty) : base("Invalid value")
        {
            _OtherProperty = otherProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Get the dependent property 
            var amountAvailable = validationContext.ObjectInstance.GetType().GetProperty(_OtherProperty);

            // Get the value of the dependent property 
            var amountAvailableValue = amountAvailable.GetValue(validationContext.ObjectInstance, null);

            if ((int) amountAvailableValue < (int) value)
            {
                var errorMessage = FormatErrorMessage(validationContext.DisplayName);
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
