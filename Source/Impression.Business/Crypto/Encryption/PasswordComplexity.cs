// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Crypto.Encryption
{
    public class PasswordComplexity
    {
        public const int MIN_LENGTH = 24;
        public const int MAX_LENGTH = 64;

        public List<PasswordValidationResult> CheckEncryptionPasswordComplexity(string password)
        {
            List<PasswordValidationResult> result = [];

            if (password.Length < MIN_LENGTH)
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordTooShort,
                    Message = $"The encryption password must contain at least {MIN_LENGTH} characters."
                });
            }

            if (password.Length > MAX_LENGTH)
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordTooLong,
                    Message = $"The encryption password must contain at most {MAX_LENGTH} characters."
                });
            }

            if (!password.Any(c => char.IsLetter(c) && char.IsUpper(c)))
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordNoUpperChar,
                    Message = "The encryption password must contain at least one upper case letter."
                });
            }

            if (!password.Any(c => char.IsLetter(c) && char.IsLower(c)))
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordNoLowerChar,
                    Message = "The encryption password must contain at least one lower case letter."
                });
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordNoSpecialChar,
                    Message = "The encryption password must contain at least one special character."
                });
            }

            if (!password.Any(c => char.IsDigit(c)))
            {
                result.Add(new PasswordValidationResult
                {
                    Code = Enums.Error.FileEncryptorPasswordNoDigit,
                    Message = "The encryption password must contain at least one digit."
                });
            }

            return result;
        }
    }
}
