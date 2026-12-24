using System.Security.Cryptography;
namespace BloomCare.Helpers;
public static class PasswordHelper
{
    const int Iterations = 210000;
    public static string Hash(string password) {
        var salt=RandomNumberGenerator.GetBytes(16);
        var hash=Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,32);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
    public static bool Verify(string password,string stored) {
        try {
            var p=stored.Split('.');
            if(p.Length!=3 || !int.TryParse(p[0],out var i) || i<100000 || i>1000000) return false;
            var salt=Convert.FromBase64String(p[1]); var hash=Convert.FromBase64String(p[2]);
            if(salt.Length!=16 || hash.Length!=32) return false;
            return CryptographicOperations.FixedTimeEquals(hash,Rfc2898DeriveBytes.Pbkdf2(password,salt,i,HashAlgorithmName.SHA256,32));
        } catch(FormatException) { return false; }
    }
}
