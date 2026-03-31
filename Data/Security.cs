using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace KickBlastJudo.Data
{
    public static class Security
    {
        public static string HashPassword(string password)
        {
            try
            {
                Debug.WriteLine($"[Security.HashPassword] Hashing password for length {password.Length}");
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    string hash = Convert.ToBase64String(hashBytes);
                    Debug.WriteLine("[Security.HashPassword] Hash completed");
                    return hash;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Security.HashPassword] Error: {ex.Message}");
                throw;
            }
        }
    }
}
