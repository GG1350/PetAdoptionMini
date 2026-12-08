using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Data.Validation
{
    public class PetAgeAttribute:ValidationAttribute
    {
        public PetAgeAttribute()
        {
            ErrorMessage = "Възрастта трябва да бъде между 0 и 600 месеца.";
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is int age)
            {
                return age >= 0 &&
                       age <= PetAgeLimits.MaximumAgeInMonths;
            }

            return false;
        }
    }
}
