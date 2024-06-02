using System.ComponentModel.DataAnnotations;

namespace BHW.Client.Utility
{
    public class ValidateItemsAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        { 
          var items = value as ICollection<object>;
            if (items != null  && !items.Any()) 
            {
                return new ValidationResult("This field cannot be blank.");
            }
            return ValidationResult.Success;
        }
    }
}
