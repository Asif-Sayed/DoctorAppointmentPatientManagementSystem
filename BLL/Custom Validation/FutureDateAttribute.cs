using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.Validations
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is DateTime date)
            {
                return date.Date > DateTime.Today;
            }

            return false;
        }
    }
}