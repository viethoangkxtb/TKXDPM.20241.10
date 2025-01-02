using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Application.Validators.Order
{
    public class InfoValidator
    {
        public static bool BeValidAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            return address.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '/');
        }

        public static bool BeValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length != 10)
                return false;

            if (!phoneNumber.StartsWith("0"))
                return false;

            // Check for mixed separators
            bool hasDots = phoneNumber.Contains(".");
            bool hasHyphens = phoneNumber.Contains("-");
            bool hasSlashes = phoneNumber.Contains("/");
            if ((hasDots && hasHyphens) || (hasDots && hasSlashes) || (hasHyphens && hasSlashes))
                return false;

            // Remove valid separators
            phoneNumber = phoneNumber.Replace(".", "").Replace("-", "").Replace("/", "");

            // Check if remaining string contains only numbers
            return phoneNumber.All(char.IsDigit);
        }

        public static bool BeValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            return name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

    }
}
