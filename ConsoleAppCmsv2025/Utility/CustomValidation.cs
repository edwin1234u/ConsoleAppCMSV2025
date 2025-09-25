using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleAppCmsv2025.Utility
{
    public class CustomValidation
    {
        #region 1. Validate Username
        public static bool IsValidUserName(string userName)
        {
            return !string.IsNullOrWhiteSpace(userName) &&
                   userName.Length >= 3 &&
                   userName.Length <= 10 &&
                   Regex.IsMatch(userName, @"^[a-zA-Z0-9_\.]+$");
        }

        public static string ValidateUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return "Username cannot be empty.";

            if (userName.Length < 3 || userName.Length > 10)
                return "Username must be between 3 and 10 characters.";

            if (!Regex.IsMatch(userName, @"^[a-zA-Z0-9_\.]+$"))
                return "Username can only contain letters, numbers, underscore, and dot.";

            return null; // No error
        }
        #endregion

        #region 2. Validate Password
        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) &&
                   Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
        }

        public static string ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password cannot be empty.";

            if (password.Length < 8)
                return "Password must be at least 8 characters long.";

            if (!Regex.IsMatch(password, @"^(?=.*[a-z])"))
                return "Password must contain at least one lowercase letter.";

            if (!Regex.IsMatch(password, @"^(?=.*[A-Z])"))
                return "Password must contain at least one uppercase letter.";

            if (!Regex.IsMatch(password, @"^(?=.*\d)"))
                return "Password must contain at least one digit.";

            if (!Regex.IsMatch(password, @"^(?=.*[@$!%*?&])"))
                return "Password must contain at least one special character (@, $, !, %, *, ?, &).";

            return null; // No error
        }
        #endregion

        #region 3. Validate Patient Name
        public static string ValidatePatientName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Patient name cannot be empty.";

            if (name.Length < 2 || name.Length > 50)
                return "Patient name must be between 2 and 50 characters.";

            if (!Regex.IsMatch(name, @"^[a-zA-Z\s\.\-']+$"))
                return "Patient name can only contain letters, spaces, dots, hyphens, and apostrophes.";

            return null;
        }
        #endregion

        #region 4. Validate Date of Birth
        public static string ValidateDateOfBirth(DateTime? dob)
        {
            if (!dob.HasValue)
                return "Date of birth is required.";

            if (dob.Value > DateTime.Today)
                return "Date of birth cannot be in the future.";

            if (dob.Value < DateTime.Today.AddYears(-120))
                return "Date of birth appears to be invalid.";

            return null;
        }

        public static bool IsValidDate(string dateString, out DateTime result)
        {
            return DateTime.TryParseExact(dateString, "yyyy-MM-dd",
                   CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }
        #endregion

        #region 5. Validate Gender
        public static string ValidateGender(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender))
                return "Gender is required.";

            var validGenders = new[] { "Male", "Female", "Other" };
            if (!validGenders.Contains(gender, StringComparer.OrdinalIgnoreCase))
                return "Gender must be Male, Female, or Other.";

            return null;
        }
        #endregion

        #region 6. Validate Mobile Number
        public static string ValidateMobileNumber(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
                return "Mobile number cannot be empty.";

            if (!Regex.IsMatch(mobile, @"^[0-9]{10}$"))
                return "Mobile number must be exactly 10 digits.";

            return null;
        }
        #endregion

        #region 7. Validate Email
        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "Email cannot be empty.";

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                    return "Invalid email format.";
            }
            catch
            {
                return "Invalid email format.";
            }

            return null;
        }
        #endregion

        #region 8. Validate Address
        public static string ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return "Address cannot be empty.";

            if (address.Length < 5)
                return "Address must be at least 5 characters long.";

            if (address.Length > 200)
                return "Address cannot exceed 200 characters.";

            // Check for invalid characters
            if (Regex.IsMatch(address, @"[<>{}[\]|\\^~`]"))
                return "Address contains invalid characters.";

            // Check for minimum letters (street name validation)
            if (!Regex.IsMatch(address, @"[a-zA-Z]{3,}"))
                return "Address should contain a valid street name (at least 3 letters).";

            return null;
        }
        #endregion

        #region 9. Validate Blood Group
        public static string ValidateBloodGroup(string bloodGroup)
        {
            if (string.IsNullOrWhiteSpace(bloodGroup))
                return "Blood group is required.";

            var validGroups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            if (!validGroups.Contains(bloodGroup))
                return "Invalid blood group selection.";

            return null;
        }
        #endregion

        #region 10. Validate Numeric Input
        public static string ValidateNumericInput(string input, string fieldName, int min = int.MinValue, int max = int.MaxValue)
        {
            if (string.IsNullOrWhiteSpace(input))
                return $"{fieldName} cannot be empty.";

            if (!int.TryParse(input, out int result))
                return $"{fieldName} must be a valid number.";

            if (result < min)
                return $"{fieldName} must be at least {min}.";

            if (result > max)
                return $"{fieldName} cannot exceed {max}.";

            return null;
        }
        #endregion

        #region 11. Validate Medicine Information
        public static string ValidateMedicineName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Medicine name cannot be empty.";

            if (name.Length < 2 || name.Length > 100)
                return "Medicine name must be between 2 and 100 characters.";

            return null;
        }

        public static string ValidateDosage(string dosage)
        {
            if (string.IsNullOrWhiteSpace(dosage))
                return "Dosage cannot be empty.";

            if (dosage.Length > 50)
                return "Dosage cannot exceed 50 characters.";

            return null;
        }

        public static string ValidateInstructions(string instructions)
        {
            if (string.IsNullOrWhiteSpace(instructions))
                return "Instructions cannot be empty.";

            if (instructions.Length > 200)
                return "Instructions cannot exceed 200 characters.";

            return null;
        }
        #endregion

        #region 12. Validate Lab Test Information
        public static string ValidateLabTestName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Lab test name cannot be empty.";

            if (name.Length < 2 || name.Length > 100)
                return "Lab test name must be between 2 and 100 characters.";

            return null;
        }
        #endregion

        #region * Password Input with Asterisks
        public static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[0..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
        #endregion

        #region 13. Display Error Messages
        public static void DisplayError(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {errorMessage}");
            Console.ResetColor();
        }

        public static void DisplaySuccess(string successMessage)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(successMessage);
            Console.ResetColor();
        }

        public static void DisplayWarning(string warningMessage)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(warningMessage);
            Console.ResetColor();
        }
        #endregion

        #region 14. Get Validated Input
        public static string GetValidatedInput(string prompt, Func<string, string> validator, bool isPassword = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = isPassword ? ReadPassword() : Console.ReadLine();

                string error = validator(input);
                if (error == null)
                    return input;

                DisplayError(error);
            }
        }
        #endregion

        #region 15. Validate Address Components (Optional - for more detailed validation)
        public static (bool isValid, string error) ValidateDetailedAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return (false, "Address cannot be empty.");

            if (address.Length < 10)
                return (false, "Address seems too short. Please provide a complete address.");

            if (address.Length > 200)
                return (false, "Address cannot exceed 200 characters.");

            // Check for invalid characters
            if (Regex.IsMatch(address, @"[<>{}[\]|\\^~`]"))
                return (false, "Address contains invalid characters.");

            // Check for minimum letters (street name validation)
            if (!Regex.IsMatch(address, @"[a-zA-Z]{3,}"))
                return (false, "Address should contain a valid street name (at least 3 letters).");

            return (true, null);
        }
        #endregion
    }
}