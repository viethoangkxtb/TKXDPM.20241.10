
using System.Security.Cryptography;


namespace Aims.Application.Jwt
{
    public class Encryptor : IEncryptor
    {
        private const int SALT_SIZE = 40; // Size of the salt in bytes
        private const int ITERATIONS_COUNT = 10000; // Number of iterations for key derivation

        // Generates a cryptographically secure salt as a Base64-encoded string
        public string GetSalt()
        {
            var saltBytes = new byte[SALT_SIZE]; // Allocate byte array for the salt
            var rng = RandomNumberGenerator.Create(); // Create a random number generator
            rng.GetBytes(saltBytes); // Fill the array with random bytes

            return Convert.ToBase64String(saltBytes); // Convert the salt to a Base64 string
        }

        // Derives a cryptographic hash from the input value and salt using PBKDF2
        public string GetHash(string value, string salt)
        {
            // Create PBKDF2 object with specified value, salt, iterations, and hash algorithm
            var pbkdf2 = new Rfc2898DeriveBytes(value, GetBytes(salt), ITERATIONS_COUNT, HashAlgorithmName.SHA256);

            return Convert.ToBase64String(pbkdf2.GetBytes(SALT_SIZE)); // Generate and return the hash as a Base64 string
        }

        // Converts a string into a byte array, appending a null terminator
        private static byte[] GetBytes(string value)
        {
            // Allocate a byte array to hold the string characters and null terminator
            var bytes = new byte[value.Length + sizeof(char)];
            // Copy the string's characters into the byte array
            Buffer.BlockCopy(value.ToCharArray(), 0, bytes, 0, bytes.Length);

            return bytes; // Return the resulting byte array
        }
    }
}
