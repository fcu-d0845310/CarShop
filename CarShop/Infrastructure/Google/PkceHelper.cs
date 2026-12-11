using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace CarShop.Infrastructure.Google
{
    public static class PkceHelper
    {
        public static string CreateRandom()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            return Base64Url.EncodeToString(bytes);
        }

        public static string CreateCodeChallenge(string codeVerifier)
        {
            byte[] hash = SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier));
            return Base64Url.EncodeToString(hash);
        }
    }
}
