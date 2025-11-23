using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Utilities
{
    public static class PhoneNumberValidator
    {
        public static bool IsValidSaudiPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            return phoneNumber.Length == 10 &&
                   phoneNumber.StartsWith("05") &&
                   phoneNumber.All(char.IsDigit);
        }
    }

}
